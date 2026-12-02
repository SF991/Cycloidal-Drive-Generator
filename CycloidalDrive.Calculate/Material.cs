namespace CycloidalDrive.Calculate;

public record Material(
    
    string Id,
    string Name,
    double YoungsModulus,
    double PoissonRatio,
    double AllowableContactStress,
    double Density
    
    );