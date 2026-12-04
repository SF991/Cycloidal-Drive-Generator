namespace CycloidalDrive.Calculate;

// Puts the whole disc together: profile, holes, results and design checks.
public static class CalculateAll
{
    public static DiscDesign Design(DriveParameters p, HoleParameters h, int stepsPerLobe)
    {
        List<Point2D> profile = CycloidalDisc.GenerateProfile(p, stepsPerLobe);
        Hole centreHole       = DiscHoles.CentreHole(h);
        List<Hole> outputHoles = DiscHoles.OutputHoles(p, h);
        double holeDiameter   = DiscHoles.OutputHoleDiameter(p, h);

        var results = new DriveResults(
            HousingPins: p.PinCount,
            Ratio: p.Ratio,
            OutputHoleDiameter: holeDiameter,
            Warnings: DesignChecks(p, h, profile));

        return new DiscDesign(profile, centreHole, outputHoles, results);
    }

    // The geometry conditions from ALGORITHMS.md sections 3 and 5.
    // Each failed check adds a plain-English warning.
    public static List<string> DesignChecks(DriveParameters p, HoleParameters h, List<Point2D> profile)
    {
        var warnings = new List<string>();

        // Smooth lobes need E*N < R, or the profile loops over itself.
        if (p.Eccentricity * p.PinCount >= p.R)
        {
            warnings.Add("Eccentricity is too large for this pin circle: the lobes loop over themselves (E x N must be less than R).");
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
