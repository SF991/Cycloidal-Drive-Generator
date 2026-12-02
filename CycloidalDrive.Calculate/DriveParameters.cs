namespace CycloidalDrive.Calculate;

public record DriveParameters(
    double PinCircleDiameter,
    double PinDiameter,
    double PinClearance,
    int PinCount,
    double Eccentricity)
{
    // Rr, Lobes, 
    public double   R => PinCircleDiameter / 2;
}