namespace CycloidalDrive.Calculate;

// The maths for the holes in the disc (ALGORITHMS.md section 1 and section 5).
public static class DiscHoles
{
    // The disc wobbles by E in every direction, so each hole is bigger than its pin
    // by E on each side, plus running clearance: d_hole = d_p + 2E + c
    public static double OutputHoleDiameter(DriveParameters p, HoleParameters h)
    {
        return HoleDiameterForPin(p, h.OutputPinDiameter);
    }

    // The same rule for any pin size, used when working out the hole limits.
    public static double HoleDiameterForPin(DriveParameters p, double outputPinDiameter)
    {
        return outputPinDiameter + 2 * p.Eccentricity + p.PinClearance;
    }

    // Output holes are spaced evenly round a circle centred on the disc centre.
    // The first hole sits on the +X axis (angle 0).
    public static List<Hole> OutputHoles(DriveParameters p, HoleParameters h)
    {
        double radius   = h.OutputPinCircleDiameter / 2;
        double diameter = OutputHoleDiameter(p, h);

        var holes = new List<Hole>(h.OutputPinCount);
        for (int k = 0; k < h.OutputPinCount; k++)
        {
            double angle = 2 * Math.PI * k / h.OutputPinCount;
            holes.Add(new Hole(radius * Math.Cos(angle), radius * Math.Sin(angle), diameter));
        }
        return holes;
    }

    // The bearing bore in the middle of the disc.
    public static Hole CentreHole(HoleParameters h)
    {
        return new Hole(0, 0, h.CentreHoleDiameter);
    }
}
