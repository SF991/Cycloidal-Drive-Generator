using CycloidalDrive.Calculate;
using Xunit;

namespace CycloidalDrive.Tests;

// the limits that keep every disc smooth (no loops, no undercut) and every hole clear of the others
public class DesignLimitsTests
{
    // 14:1 build as the controls send it: Lambda 0.52, 6 x 4 mm output pins on 34 mm, 16 mm centre hole
    private static readonly DesignRequest Request14 = new(58, 5, 0.1, 15, 0.52, 6, 4, 34, 16);

    private static double Radius(Point2D pt) => Math.Sqrt(pt.X * pt.X + pt.Y * pt.Y);

    // ---------- curvature ----------

    [Fact]
    public void PathCurvature_WithNoEccentricity_IsThePinCircle()
    {
        // E = 0 makes the pin-centre path a plain circle of radius R
        Assert.Equal(29, DesignLimits.MinPathRadiusOfCurvature(29, 15, 0), 6);
    }

    [Fact]
    public void PathCurvature_GetsTighterAsEccentricityGrows()
    {
        // bisection only works if this is always true
        double previous = double.MaxValue;
        for (double e = 0.1; e <= 1.6; e += 0.1)
        {
            double rho = DesignLimits.MinPathRadiusOfCurvature(29, 15, e);
            Assert.True(rho < previous, $"radius of curvature went up at E = {e}");
            previous = rho;
        }
    }

    // ---------- Lambda and eccentricity ----------

    [Fact]
    public void Lambda_SetsEccentricityFromTheDiscSize()
    {
        // E = Lambda x R / N = 0.52 x 29 / 15
        Assert.Equal(1.005333, DesignLimits.EccentricityFromLambda(29, 15, 0.52), 5);

        // the same Lambda on a disc twice the size gives twice the eccentricity
        Assert.Equal(2.010667, DesignLimits.EccentricityFromLambda(58, 15, 0.52), 5);
    }

    [Fact]
    public void Design_14To1Build_KeepsItsSettings()
    {
        DiscDesign design = CalculateAll.Design(Request14, 20);

        Assert.Equal(0.52, design.Lambda, 6);
        Assert.Equal(1.005333, design.Drive.Eccentricity, 5);
        Assert.Equal(5, design.Drive.PinDiameter, 6);
        Assert.Equal(new HoleParameters(6, 4, 34, 16), design.Holes);
        Assert.Equal(0.85, design.Limits.MaxLambda, 6);   // no undercut at 14 lobes
        Assert.Empty(design.Results.Warnings);
    }

    [Fact]
    public void MaxLambda_MoreLobes_IsLower()
    {
        // 30 lobes with 5 mm pins undercut before Lambda reaches 0.85
        double max14 = CalculateAll.Design(Request14, 20).Limits.MaxLambda;
        double max30 = CalculateAll.Design(Request14 with { PinCount = 31 }, 20).Limits.MaxLambda;

        Assert.True(max30 < max14);
    }

    [Theory]
    [InlineData(0.2, 0.5)]    // too small: raised to the minimum
    [InlineData(0.99, 0.85)]  // too big: lowered to the maximum
    public void Design_LambdaOutsideTheRange_IsMovedInside(double requested, double expected)
    {
        DiscDesign design = CalculateAll.Design(Request14 with { Lambda = requested }, 20);

        Assert.Equal(expected, design.Lambda, 6);
    }

    [Fact]
    public void Design_PinsTooBigForTheSpacing_AreReduced()
    {
        // 31 pins on R = 29 are 5.87 mm apart, so 10 mm pins can't fit
        DiscDesign design = CalculateAll.Design(Request14 with { PinCount = 31, PinDiameter = 10 }, 20);

        Assert.Equal(design.Limits.MaxPinDiameter, design.Drive.PinDiameter, 6);
        Assert.True(design.Drive.PinDiameter < 10);
    }

    // ---------- every design, however extreme the request ----------

    public static IEnumerable<object[]> ExtremeRequests()
    {
        // pin circle, pin diameter, pin count, Lambda, output count, output pin, output circle, centre hole
        var cases = new (double, double, int, double, int, double, double, double)[]
        {
            (58,  5,   15, 0.52, 6,  4,  34,  16),   // the 14:1 build
            (58,  5,   31, 0.85, 6,  4,  34,  16),   // 30 lobes, Lambda flat out (screenshot 1)
            (58,  12,  21, 0.85, 6,  4,  34,  16),   // big pins (screenshot 2)
            (58,  5,   15, 0.85, 24, 20, 180, 80),   // every hole control at its maximum
            (58,  5,   15, 0.85, 2,  1,  5,   2),    // every hole control at its minimum
            (200, 12,  41, 0.85, 24, 20, 5,   80),   // biggest disc, holes crowded in
            (200, 1,   6,  0.5,  12, 20, 180, 2),    // big disc, few lobes, holes pushed to the edge
            (40,  3,   10, 0.85, 8,  6,  20,  12),   // small disc
            (20,  1,   6,  0.85, 6,  4,  10,  2),    // smallest pin circle the slider allows
        };
        foreach (var c in cases)
        {
            yield return new object[] { c.Item1, c.Item2, c.Item3, c.Item4, c.Item5, c.Item6, c.Item7, c.Item8 };
        }
    }

    [Theory]
    [MemberData(nameof(ExtremeRequests))]
    public void Design_AnyRequest_GivesASmoothDiscWithWallsRoundEveryHole(
        double pinCircle, double pinDiameter, int pinCount, double lambda,
        int outputCount, double outputPin, double outputCircle, double centre)
    {
        var request = new DesignRequest(pinCircle, pinDiameter, 0.1, pinCount, lambda,
                                        outputCount, outputPin, outputCircle, centre);

        DiscDesign design = CalculateAll.Design(request, 20);
        DriveParameters p = design.Drive;
        HoleParameters h  = design.Holes;
        const double tolerance = 1e-6;

        // smooth lobes: Lambda in range and no undercut
        Assert.InRange(design.Lambda, DesignLimits.LambdaMin - tolerance, DesignLimits.LambdaMax + tolerance);
        Assert.True(DesignLimits.TipRadius(p.R, p.PinCount, p.Eccentricity, p.Rr) >= DesignLimits.MinTipRadius - tolerance);

        // holes: at least MinWall between every hole, the centre hole and the edge
        double rMin = design.Profile.Min(Radius);
        double ro   = h.OutputPinCircleDiameter / 2;
        double rh   = design.Results.OutputHoleDiameter / 2;
        double rc   = h.CentreHoleDiameter / 2;
        double wall = DesignLimits.MinWall;

        Assert.True(ro - rh - rc >= wall - tolerance, "output holes too close to the centre hole");
        Assert.True(rMin - (ro + rh) >= wall - tolerance, "output holes too close to the edge");
        if (h.OutputPinCount >= 2)
        {
            double gap = 2 * ro * Math.Sin(Math.PI / h.OutputPinCount) - 2 * rh;
            Assert.True(gap >= wall - tolerance, "output holes too close to each other");
        }
        Assert.True(h.OutputPinDiameter >= DesignLimits.MinOutputPinDiameter - tolerance);

        Assert.Empty(design.Results.Warnings);
    }
}
