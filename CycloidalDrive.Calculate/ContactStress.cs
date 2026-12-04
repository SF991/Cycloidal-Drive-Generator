namespace CycloidalDrive.Calculate;

// Disc thickness from Hertz contact stress (ALGORITHMS.md section 4).
// Each pin and lobe contact is two cylinders pressed together along a line as long as the disc is thick,
// so a thicker disc spreads the same force over a longer line and the stress drops.
public static class ContactStress
{
    public const double ThicknessStep = 0.5;   // mm, the recommended thickness is rounded up to this
    private const int PhaseSteps = 120;        // positions checked while the drive turns through one pin pitch

    // The whole check for one disc: torque -> pin forces -> worst contact -> stress, thickness and safety factor.
    public static StrengthResults Check(DriveParameters p, LoadCase load)
    {
        // 1. Torque. Entered in N·m; the maths uses N·mm so forces come out in N and stresses in MPa.
        double outputTorque  = load.InputTorque * p.Ratio;
        double torquePerDisc = outputTorque / load.DiscCount;
        double torque        = torquePerDisc * 1000;

        // 2. Pin forces, and the contact that needs the thickest disc.
        double maxPinForce = MaxPinForce(p, torque);
        var worst          = WorstContact(p, torque);

        // 3. Materials. Both surfaces carry the same contact pressure, so the weaker one sets the limit.
        double eStar    = EffectiveModulus(load.PinMaterial, load.DiscMaterial);
        Material weaker = load.DiscMaterial.AllowableContactStress <= load.PinMaterial.AllowableContactStress
            ? load.DiscMaterial
            : load.PinMaterial;
        double allowable    = weaker.AllowableContactStress;
        double designStress = allowable / load.TargetSafetyFactor;   // the safety factor goes on the stress

        // 4. The thickness the target safety factor needs, and the safety factor your thickness gives.
        double required     = MinThickness(worst.Force, eStar, worst.EquivalentRadius, designStress);
        double recommended  = Math.Ceiling(required / ThicknessStep - 1e-9) * ThicknessStep;
        double peakStress   = PeakStress(worst.Force, eStar, load.DiscThickness, worst.EquivalentRadius);
        double safetyFactor = allowable / peakStress;

        var warnings = new List<string>();
        if (safetyFactor < 1)
        {
            warnings.Add($"At {load.DiscThickness} mm the contact stress ({peakStress:F0} MPa) is above the " +
                         $"{weaker.Name} allowable ({allowable:F0} MPa), so it will dent. " +
                         $"Make the disc {recommended:F1} mm thick or more.");
        }
        else if (safetyFactor < load.TargetSafetyFactor)
        {
            warnings.Add($"At {load.DiscThickness} mm the safety factor is {safetyFactor:F2}, below the target of " +
                         $"{load.TargetSafetyFactor}. Make the disc {recommended:F1} mm thick or more.");
        }

        return new StrengthResults(
            OutputTorque: outputTorque,
            TorquePerDisc: torquePerDisc,
            MaxPinForce: maxPinForce,
            EffectiveModulus: eStar,
            ContactAngle: worst.Angle * 180 / Math.PI,
            ContactForce: worst.Force,
            EquivalentRadius: worst.EquivalentRadius,
            AllowableStress: allowable,
            LimitingMaterial: weaker.Name,
            DesignStress: designStress,
            RequiredThickness: required,
            RecommendedThickness: recommended,
            PeakStress: peakStress,
            SafetyFactor: safetyFactor,
            Warnings: warnings);
    }

    // ---------- Pin forces ----------

    // Every pin is pushed along a line through the pitch point, which is E(N-1) from the disc centre.
    // For a pin at angle theta from the eccentric's direction, its lever arm about the disc centre,
    // as a share of the longest arm E(N-1), is sin(theta) / sqrt(1 + lambda^2 - 2 lambda cos(theta)).
    // It's 1 where cos(theta) = lambda. Pins between 0 and pi have a positive arm and push; the rest
    // would have to pull, which a contact can't do, so they carry nothing.
    public static double LeverArmShare(double theta, double lambda)
    {
        return Math.Sin(theta) / Math.Sqrt(1 + lambda * lambda - 2 * lambda * Math.Cos(theta));
    }

    // The force on every pushing pin with the drive turned by 'phase' (radians), for a torque in N·mm.
    // Each force is proportional to its pin's lever arm, and the moments add up to the torque:
    // F_i = T l_i / sum(l_j^2).
    public static List<(double Angle, double Force)> PinForces(DriveParameters p, double torque, double phase)
    {
        double lambda     = p.Eccentricity * p.PinCount / p.R;
        double longestArm = p.Eccentricity * p.Lobes;   // E(N-1)

        var arms = new List<(double Angle, double Arm)>();
        for (int i = 0; i < p.PinCount; i++)
        {
            double angle = phase + 2 * Math.PI * i / p.PinCount;
            double arm   = longestArm * LeverArmShare(angle, lambda);
            if (arm > 0)
            {
                arms.Add((angle, arm));
            }
        }

        double sumOfSquares = arms.Sum(a => a.Arm * a.Arm);
        return arms.Select(a => (Angle: a.Angle, Force: torque * a.Arm / sumOfSquares)).ToList();
    }

    // The largest force any one pin carries as the drive turns. The pattern repeats every pin pitch
    // (2 pi / N), so one pitch in small steps covers every position. With many pins this is close to
    // 4T / (E N (N-1)); with few pins and a high lambda it can be up to about 30% more.
    public static double MaxPinForce(DriveParameters p, double torque)
    {
        double largest = 0;
        for (int s = 0; s < PhaseSteps; s++)
        {
            double phase = 2 * Math.PI / p.PinCount * s / PhaseSteps;
            foreach (var pin in PinForces(p, torque, phase))
            {
                largest = Math.Max(largest, pin.Force);
            }
        }
        return largest;
    }

    // The contact that needs the thickest disc. Thickness needed = F E* / (pi R_eq sigma^2), so it's the
    // contact with the most force per mm of equivalent radius (F / R_eq). That isn't the most loaded pin:
    // a little further round, the disc is more convex, so R_eq is smaller and the contact sharper.
    public static (double Angle, double Force, double EquivalentRadius) WorstContact(DriveParameters p, double torque)
    {
        (double Angle, double Force, double EquivalentRadius) worst = (0, 0, 1);
        double worstLoad = 0;   // F / R_eq, N per mm

        for (int s = 0; s < PhaseSteps; s++)
        {
            double phase = 2 * Math.PI / p.PinCount * s / PhaseSteps;
            foreach (var pin in PinForces(p, torque, phase))
            {
                double equivalentRadius = EquivalentRadiusAt(p, pin.Angle);
                double load = pin.Force / equivalentRadius;
                if (load > worstLoad)
                {
                    worstLoad = load;
                    worst = (pin.Angle, pin.Force, equivalentRadius);
                }
            }
        }
        return worst;
    }

    // ---------- Contact geometry ----------

    // The disc profile is the pin-centre path moved inwards by Rr. That makes convex bends tighter and
    // concave ones wider: disc curvature = k / (1 - Rr k), for the path curvature k (positive = convex).
    public static double DiscCurvature(double pathCurvature, double rr)
    {
        return pathCurvature / (1 - rr * pathCurvature);
    }

    // Two cylinders in line contact: 1/R_eq = 1/r_pin + disc curvature. A convex disc (positive curvature)
    // makes the contact sharper; a concave one (negative) wraps round the pin and makes it flatter.
    public static double EquivalentRadius(double pinRadius, double discCurvature)
    {
        return 1 / (1 / pinRadius + discCurvature);
    }

    // R_eq where the pin at angle theta from the eccentric touches the disc. Seen from the disc, that pin
    // sits at t = theta / (N - 1) on the pin-centre path, because the disc turns N - 1 times slower than
    // the eccentric. The pin's real radius d/2 is used: the clearance in Rr is a gap, not steel.
    public static double EquivalentRadiusAt(DriveParameters p, double theta)
    {
        double t             = theta / p.Lobes;
        double pathCurvature = CycloidalDisc.PathCurvature(p.R, p.PinCount, p.Eccentricity, t);
        return EquivalentRadius(p.PinDiameter / 2, DiscCurvature(pathCurvature, p.Rr));
    }

    // ---------- Hertz line contact ----------

    // 1/E* = (1 - v1^2)/E1 + (1 - v2^2)/E2. Both surfaces squash, so how much each gives way
    // (its compliance) adds up. Not the same E as the eccentricity.
    public static double EffectiveModulus(Material a, Material b)
    {
        double complianceA = (1 - a.PoissonRatio * a.PoissonRatio) / a.YoungsModulus;
        double complianceB = (1 - b.PoissonRatio * b.PoissonRatio) / b.YoungsModulus;
        return 1 / (complianceA + complianceB);
    }

    // Peak contact pressure on a line contact of length b: sigma_max = sqrt(F E* / (pi b R_eq))
    public static double PeakStress(double force, double effectiveModulus, double thickness, double equivalentRadius)
    {
        return Math.Sqrt(force * effectiveModulus / (Math.PI * thickness * equivalentRadius));
    }

    // The same formula with sigma_max set to the design stress, solved for b: b = F E* / (pi R_eq sigma^2)
    public static double MinThickness(double force, double effectiveModulus, double equivalentRadius, double designStress)
    {
        return force * effectiveModulus / (Math.PI * equivalentRadius * designStress * designStress);
    }
}
