namespace CycloidalDrive.Calculate;

// The numbers shown in the Results panel, plus any design problems found.
public record DriveResults(
    int HousingPins,
    int Ratio,                    // written as Ratio:1
    double OutputHoleDiameter,
    List<string> Warnings);
