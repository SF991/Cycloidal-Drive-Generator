namespace CycloidalDrive.Calculate;

// actual Maths gonna go here
public static class CycloidalDisc
{
    public static double Psi(DriveParameters p, double t)
    {
        int n = p.PinCount;
        double angle = (1 - n) * t;
        double helperTop = Math.Sin(angle);
        double helperBottom = p.R / (p.Eccentricity * n) - Math.Cos(angle);
        return Math.Atan2(helperTop, helperBottom); // need real angle so ATAN 2
    }

    public static Point2D ProfilePoint(DriveParameters p, double t)
    {
        int n = p.PinCount;
        double psi = Psi(p, t);
        double tPsi = t + psi;
        
        double x =  p.R * Math.Cos(t) - p.Rr * Math.Cos(tPsi) - p.Eccentricity * Math.Cos(n * t);
        double y = -p.R * Math.Sin(t) + p.Rr * Math.Sin(tPsi) + p.Eccentricity * Math.Sin(n * t);
        
        return new Point2D(x, y);

    }

    public static List<Point2D> GenerateProfile(DriveParameters p, int stepsPerLobe)
    {
        int count = stepsPerLobe * p.Lobes;
        var points = new List<Point2D>(count);

        for (int i = 0; i < count; i++)
        {
            double t = 2 * Math.PI * i / count;
            points.Add(ProfilePoint(p, t));
        }

        return points;
    }

    // How sharply the pin-centre path X = R cos t - E cos(Nt), Y = -R sin t + E sin(Nt) bends at t
    // (the profile before it's moved inwards by Rr). Curvature = -(X'Y'' - Y'X'') / speed^3.
    // Positive where the path bends towards the disc centre (the disc is convex there, like a lobe tip),
    // negative where it bends away (concave, the valleys the pins sit in). Radius of curvature = 1 / |curvature|.
    public static double PathCurvature(double r, int n, double e, double t)
    {
        double dx  = -r * Math.Sin(t) + n * e * Math.Sin(n * t);
        double dy  = -r * Math.Cos(t) + n * e * Math.Cos(n * t);
        double ddx = -r * Math.Cos(t) + n * n * e * Math.Cos(n * t);
        double ddy =  r * Math.Sin(t) - n * n * e * Math.Sin(n * t);

        double cross = dx * ddy - dy * ddx;
        double speed = Math.Sqrt(dx * dx + dy * dy);
        return -cross / (speed * speed * speed);
    }
}