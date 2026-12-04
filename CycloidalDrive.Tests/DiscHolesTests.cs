using CycloidalDrive.Calculate;
using Xunit;

namespace CycloidalDrive.Tests;

// hole sizes, positions and design checks, using the 14:1 build
public class DiscHolesTests
{
    // 14:1 build: R = 29, 5 mm pins with 0.1 clearance, 15 pins, E = 1
    private static readonly DriveParameters Build14 = new(58, 5, 0.1, 15, 1);

    // 6 x 4 mm output pins on a 34 mm circle, 16 mm centre bore
    private static readonly HoleParameters Holes = new(6, 4, 34, 16);

    [Fact]
    public void OutputHoleDiameter_IsPinPlusTwoEccentricityPlusClearance()
    {
        // 4 + 2 x 1 + 0.1
        Assert.Equal(6.1, DiscHoles.OutputHoleDiameter(Build14, Holes), 6);
    }

    [Fact]
    public void OutputHoles_AreEvenlySpacedOnThePinCircle()
    {
        List<Hole> holes = DiscHoles.OutputHoles(Build14, Holes);

        Assert.Equal(6, holes.Count);

        // first hole on the +X axis, at the 17 mm radius
        Assert.Equal(17, holes[0].X, 6);
        Assert.Equal(0, holes[0].Y, 6);

        // second hole 60 degrees round: (17 cos 60, 17 sin 60)
        Assert.Equal(8.5, holes[1].X, 4);
        Assert.Equal(14.7224, holes[1].Y, 4);

        Assert.All(holes, hole => Assert.Equal(6.1, hole.Diameter, 6));
    }

    // the same build as the controls send it: Lambda 0.52 gives E = 0.52 x 29 / 15 = 1.005
    private static readonly DesignRequest Request14 = new(58, 5, 0.1, 15, 0.52, 6, 4, 34, 16);

    [Fact]
    public void Design_14To1Build_HasCorrectResultsAndNoWarnings()
    {
        DiscDesign design = CalculateAll.Design(Request14, 20);

        Assert.Equal(15, design.Results.HousingPins);
        Assert.Equal(14, design.Results.Ratio);
        Assert.Equal(16, design.CentreHole.Diameter);
        Assert.Equal(280, design.Profile.Count);
        Assert.Empty(design.Results.Warnings);
    }

    [Fact]
    public void DesignChecks_EccentricityTooLarge_Warns()
    {
        // E x N = 2 x 15 = 30, which is more than R = 29
        // Design() would reduce E before this check runs, so call the backstop check directly.
        var tooMuch = Build14 with { Eccentricity = 2 };
        List<Point2D> profile = CycloidalDisc.GenerateProfile(tooMuch, 20);

        List<string> warnings = CalculateAll.DesignChecks(tooMuch, Holes, profile);

        Assert.Contains(warnings, w => w.Contains("Eccentricity"));
    }

    [Fact]
    public void DesignChecks_HolesTooBig_WarnsAboutEdgeAndCentreAndOverlap()
    {
        // Design() would shrink these pins, so call the backstop check directly.
        var hugePins = Holes with { OutputPinDiameter = 16 }; // hole = 18.1 mm
        List<Point2D> profile = CycloidalDisc.GenerateProfile(Build14, 20);

        List<string> warnings = CalculateAll.DesignChecks(Build14, hugePins, profile);

        Assert.Contains(warnings, w => w.Contains("edge"));
        Assert.Contains(warnings, w => w.Contains("centre hole"));
        Assert.Contains(warnings, w => w.Contains("overlap"));
    }
}
