namespace CycloidalDrive.Calculate;

// Puts the whole disc together: limits, profile, holes and results.
public static class CalculateAll
{
    // Each step limits one input using the ones already settled, in the order they depend
    // on each other: housing pins -> Lambda (so E) -> profile -> centre hole -> output pin count
    // -> output pin diameter -> output pin circle. A value outside its range is moved to the
    // nearest allowed value, so the design is always smooth and every hole has its walls.
    public static DiscDesign Design(DesignRequest request, int stepsPerLobe)
    {
        double r         = request.PinCircleDiameter / 2;
        int    n         = request.PinCount;
        double clearance = request.PinClearance;

        // 1. Housing pins: must not overlap their neighbours.
        double maxPinDiameter = DesignLimits.MaxPinDiameter(r, n, clearance);
        double pinDiameter    = Math.Min(request.PinDiameter, maxPinDiameter);
        double rr             = pinDiameter / 2 + clearance;

        // 2. Lambda = E*N/R: inside 0.5 to 0.85, and low enough that the lobe tips don't undercut.
        double maxLambda = DesignLimits.MaxLambda(r, n, rr);
        double minLambda = Math.Min(DesignLimits.LambdaMin, maxLambda);
        double lambda    = Math.Clamp(request.Lambda, minLambda, maxLambda);
        double e         = DesignLimits.EccentricityFromLambda(r, n, lambda);

        var p = new DriveParameters(request.PinCircleDiameter, pinDiameter, clearance, n, e);

        // 3. The profile, and how far its edge is from the centre at the narrowest and widest points.
        List<Point2D> profile = CycloidalDisc.GenerateProfile(p, stepsPerLobe);
        double rMin = profile.Min(Radius);
        double rMax = profile.Max(Radius);

        // 4. Centre hole: must leave room for a ring of the smallest output holes.
        double rhSmallest  = DiscHoles.HoleDiameterForPin(p, DesignLimits.MinOutputPinDiameter) / 2;
        double maxCentre   = DesignLimits.MaxCentreHoleDiameter(rMin, rhSmallest);
        double centre      = Math.Min(request.CentreHoleDiameter, maxCentre);
        double rc          = centre / 2;

        // 5. Output pin count: as many as fit side by side at the smallest pin size.
        int maxCount = DesignLimits.MaxOutputPinCount(rMin, rhSmallest);
        int count    = Math.Clamp(request.OutputPinCount, 1, maxCount);

        // 6. Output pin diameter: the biggest that fits between centre hole, edge and neighbours.
        double maxOutputPin = DesignLimits.MaxOutputPinDiameter(p, rMin, rc, count);
        double outputPin    = Math.Min(request.OutputPinDiameter, maxOutputPin);
        double rh           = DiscHoles.HoleDiameterForPin(p, outputPin) / 2;

        // 7. Output pin circle: between the centre hole and the edge, wide enough for the holes to clear each other.
        var (minCircle, maxCircle) = DesignLimits.OutputPinCircleRange(rMin, rc, rh, count);
        double circle = Math.Clamp(request.OutputPinCircleDiameter, minCircle, maxCircle);

        var h = new HoleParameters(count, outputPin, circle, centre);

        var limits = new ControlLimits(
            maxPinDiameter, minLambda, maxLambda, maxCentre, maxCount, maxOutputPin, minCircle, maxCircle);

        var results = new DriveResults(
            HousingPins: p.PinCount,
            Ratio: p.Ratio,
            Eccentricity: e,
            DiscOuterDiameter: 2 * rMax,
            OutputHoleDiameter: 2 * rh,
            Warnings: DesignChecks(p, h, profile));

        return new DiscDesign(p, h, lambda, limits, profile,
            DiscHoles.CentreHole(h), DiscHoles.OutputHoles(p, h), results);
    }

    private static double Radius(Point2D pt) => Math.Sqrt(pt.X * pt.X + pt.Y * pt.Y);

    // The geometry conditions from ALGORITHMS.md sections 3, 5 and 6.
    // Each failed check adds a plain-English warning. Design() stops all of these from
    // happening; they stay as a backstop in case a limit is ever wrong.
    public static List<string> DesignChecks(DriveParameters p, HoleParameters h, List<Point2D> profile)
    {
        var warnings = new List<string>();

        // Smooth lobes need E*N < R, or the profile loops over itself.
        if (p.Eccentricity * p.PinCount >= p.R)
        {
            warnings.Add("Eccentricity is too large for this pin circle: the lobes loop over themselves (E x N must be less than R).");
        }

        // Undercut: if the pin-centre path bends tighter than Rr, the profile folds into sharp points.
        else if (DesignLimits.TipRadius(p.R, p.PinCount, p.Eccentricity, p.Rr) <= 0)
        {
            warnings.Add("Lobe tips fold into sharp points (undercut): reduce the eccentricity or the pin diameter.");
        }

        // Housing pins must not overlap their neighbours: Rr < R sin(pi/N).
        if (p.Rr >= p.R * Math.Sin(Math.PI / p.PinCount))
        {
            warnings.Add("Housing pins are too big for this many pins: neighbouring pins overlap.");
        }

        double holeRadius   = DiscHoles.OutputHoleDiameter(p, h) / 2;
        double circleRadius = h.OutputPinCircleDiameter / 2;
        double centreRadius = h.CentreHoleDiameter / 2;

        // The smallest distance from the disc centre to its edge (the bottom of the lobes).
        double edgeRadius = profile.Min(pt => Math.Sqrt(pt.X * pt.X + pt.Y * pt.Y));

        if (circleRadius + holeRadius >= edgeRadius)
        {
            warnings.Add("Output holes break through the edge of the disc: make the output pin circle or the pins smaller.");
        }

        if (circleRadius - holeRadius <= centreRadius)
        {
            warnings.Add("Output holes break into the centre hole: make the output pin circle bigger or the centre hole smaller.");
        }

        // Neighbouring hole centres are 2 r sin(pi/n) apart.
        if (h.OutputPinCount > 1 &&
            2 * circleRadius * Math.Sin(Math.PI / h.OutputPinCount) <= 2 * holeRadius)
        {
            warnings.Add("Neighbouring output holes overlap: use fewer or smaller pins, or a bigger output pin circle.");
        }

        return warnings;
    }
}
