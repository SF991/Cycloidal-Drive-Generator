namespace CycloidalDrive.Calculate;

// Everything the web page needs to draw and describe one disc.
public record DiscDesign(
    List<Point2D> Profile,
    Hole CentreHole,
    List<Hole> OutputHoles,
    DriveResults Results);
