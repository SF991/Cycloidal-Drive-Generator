namespace CycloidalDrive.Calculate;

// The user's choices for the holes cut through the disc.
public record HoleParameters(
    int OutputPinCount,              // how many output pins (and so output holes)
    double OutputPinDiameter,        // diameter of each output pin (mm)
    double OutputPinCircleDiameter,  // diameter of the circle the output pin centres sit on (mm)
    double CentreHoleDiameter);      // bore for the eccentric bearing (mm)
