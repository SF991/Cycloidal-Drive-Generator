namespace CycloidalDrive.Calculate;

// The allowed range for every control that depends on the others.
// The web page uses these to set its slider and number box limits.
public record ControlLimits(
    double MaxPinDiameter,
    double MinLambda,
    double MaxLambda,
    double MaxCentreHoleDiameter,
    int MaxOutputPinCount,
    double MaxOutputPinDiameter,
    double MinOutputPinCircleDiameter,
    double MaxOutputPinCircleDiameter);
