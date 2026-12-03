using CycloidalDrive.Calculate;
using Xunit;

namespace CycloidalDrive.Tests;

// disc calcs checked against my hand calcs
public class CycloidalDriveDiscsTests
{
    [Fact]
    public void DerivedValues_AreCorrect()
    {
        var p = new DriveParameters(100, 9, 0.5, 10, 2);

        Assert.Equal(50, p.R);
        Assert.Equal(5, p.Rr);
        Assert.Equal(9, p.Lobes);
        Assert.Equal(9, p.Ratio); 
    }

    [Theory]
    [InlineData(100, 10.0, 10, 2, Math.PI / 4, -0.375665)]
    [InlineData(58,  5.2,  15, 1, Math.PI / 4,  0.477345)]
    public void Psi_MatchesHandCalcs(double pinCircleDiameter, double pinDiameter, int n, double e,
                                     double t, double expectedPsi)
    {
        var p = new DriveParameters(pinCircleDiameter, pinDiameter, 0, n, e);

        Assert.Equal(expectedPsi, CycloidalDisc.Psi(p, t), 6);
    }
    
    [Theory]
    [InlineData(100, 10.0, 10, 2, 0,           43.0,     0.0)]
    [InlineData(100, 10.0, 10, 2, Math.PI / 4, 30.7692, -31.3635)]
    [InlineData(58,  5.2,  15, 1, 0,           25.4,     0.0)]
    [InlineData(58,  5.2,  15, 1, Math.PI / 4, 19.0107, -18.7356)]
    public void ProfilePoint_MatchesHandCalcs(double pinCircleDiameter, double pinDiameter, int n, double e,
                                              double t, double expectedX, double expectedY)
    {
        var p = new DriveParameters(pinCircleDiameter, pinDiameter, 0, n, e);

        Point2D point = CycloidalDisc.ProfilePoint(p, t);

        Assert.Equal(expectedX, point.X, 4);
        Assert.Equal(expectedY, point.Y, 4);
    }
}