namespace CycloidalDrive.Calculate;

// What the user asked for, straight from the controls. Eccentricity is set as the ratio
// Lambda = E*N/R, so the same setting suits any size of disc. CalculateAll.Design moves
// any value that would make a bad disc to the nearest allowed value.
public record DesignRequest(
    double PinCircleDiameter,
    double PinDiameter,
    double PinClearance,
    int PinCount,
    double Lambda,
    int OutputPinCount,
    double OutputPinDiameter,
    double OutputPinCircleDiameter,
    double CentreHoleDiameter);
