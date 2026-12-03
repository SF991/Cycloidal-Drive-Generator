namespace CycloidalDrive.Calculate;

public record DriveParameters(
    double PinCircleDiameter,
    double PinDiameter,
    double PinClearance,
    int PinCount,
    double Eccentricity)
{
    public double   R => PinCircleDiameter / 2;
    public double Rr => (PinDiameter / 2) + PinClearance;
    public int Lobes => PinCount - 1;
    public int Ratio => Lobes;
   
}