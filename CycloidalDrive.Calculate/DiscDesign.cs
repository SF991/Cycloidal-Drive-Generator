namespace CycloidalDrive.Calculate;

// Everything the web page needs to draw and describe one disc.
// Drive, Holes and Lambda are the values actually used, after the limits were applied.
public record DiscDesign(
    DriveParameters Drive,
    HoleParameters Holes,
    double Lambda,
    ControlLimits Limits,
    List<Point2D> Profile,
    Hole CentreHole,
    List<Hole> OutputHoles,
    DriveResults Results);
