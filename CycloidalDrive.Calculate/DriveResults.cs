namespace CycloidalDrive.Calculate;

// The numbers shown in the Results panel, plus any design problems found.
public record DriveResults(
    int HousingPins,
    int Ratio,                    // written as Ratio:1
    double Eccentricity,          // mm, worked out from Lambda
    double DiscOuterDiameter,     // mm, across the lobe tips
    double OutputHoleDiameter,
    List<string> Warnings);
