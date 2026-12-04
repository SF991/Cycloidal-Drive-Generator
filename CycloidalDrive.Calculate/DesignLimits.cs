namespace CycloidalDrive.Calculate;

// Keeps every disc smooth and buildable (ALGORITHMS.md section 6). Instead of warning
// about a bad design, each input is limited to the range that works with the others.
public static class DesignLimits
{
    public const double LambdaMin = 0.5;              // smallest E*N/R: below this the lobes are too shallow
    public const double LambdaMax = 0.85;             // largest E*N/R: above this the lobes get too pointed
    public const double MinTipRadius = 0.5;           // mm, the sharpest lobe tip allowed (no undercut)
    public const double MinPinGap = 0.2;              // mm, smallest gap between neighbouring housing pins
    public const double MinWall = 2.0;                // mm, least material between any two holes, or a hole and the edge
    public const double MinOutputPinDiameter = 1.0;   // mm, smallest output pin offered
    public const int MaxOutputPinCountOffered = 24;   // the number box's own upper limit

    // ---------- Housing pins and eccentricity ----------

    // Lambda = E*N/R, so E = Lambda*R/N
    public static double EccentricityFromLambda(double r, int n, double lambda) => lambda * r / n;

    // Neighbouring pin centres are 2R sin(pi/N) apart. Each pin plus its clearance (2Rr)
    // must fit in that, with MinPinGap to spare: d <= 2R sin(pi/N) - 2c - gap
    public static double MaxPinDiameter(double r, int n, double clearance)
    {
        double spacing = 2 * r * Math.Sin(Math.PI / n);
        return RoundDown(spacing - 2 * clearance - MinPinGap, 0.1);
    }

    // The largest Lambda that keeps Lambda <= LambdaMax AND leaves lobe tips of at least MinTipRadius.
    public static double MaxLambda(double r, int n, double rr)
    {
        if (TipRadius(r, n, EccentricityFromLambda(r, n, LambdaMax), rr) >= MinTipRadius)
        {
            return LambdaMax;
        }

        // Bisection: the tip radius shrinks as Lambda grows, so search for where it reaches MinTipRadius.
        // 'good' always passes, 'bad' always fails; halve the gap between them until it's tiny.
        double good = 0;
        double bad  = LambdaMax;
        for (int i = 0; i < 40; i++)
        {
            double middle = (good + bad) / 2;
            if (TipRadius(r, n, EccentricityFromLambda(r, n, middle), rr) >= MinTipRadius)
            {
                good = middle;
            }
            else
            {
                bad = middle;
            }
        }
        return RoundDown(good, 0.01);
    }

    // The disc profile is the pin-centre path moved inwards by Rr, so its sharpest
    // lobe tip has radius (tightest bend of the path) - Rr. Below 0 the profile folds over itself.
    public static double TipRadius(double r, int n, double e, double rr)
    {
        return MinPathRadiusOfCurvature(r, n, e) - rr;
    }

    // The smallest radius of curvature of the pin-centre path (CycloidalDisc.PathCurvature).
    // Only the parts that bend towards the disc centre matter (curvature > 0); the other parts
    // can't fold when moved inwards. The shape repeats every lobe, so one lobe's worth of t is enough.
    public static double MinPathRadiusOfCurvature(double r, int n, double e)
    {
        const int samples = 2000;
        double period = 2 * Math.PI / (n - 1);
        double smallest = double.MaxValue;

        for (int k = 0; k < samples; k++)
        {
            double t = period * k / samples;
            double curvature = CycloidalDisc.PathCurvature(r, n, e, t);
            if (curvature > 0)
            {
                smallest = Math.Min(smallest, 1 / curvature);
            }
        }
        return smallest;
    }

    // ---------- Holes ----------
    // rMin is the disc's narrowest radius (the bottom of the lobes), rc the centre hole radius,
    // rh an output hole radius, n the output pin count. Every gap must be at least MinWall.

    // The centre hole must leave room for a ring of the smallest output holes, with a wall either side:
    // rc + MinWall + 2 rhSmallest + MinWall <= rMin
    public static double MaxCentreHoleDiameter(double rMin, double rhSmallest)
    {
        return RoundDown(2 * (rMin - 2 * MinWall - 2 * rhSmallest), 0.5);
    }

    // Can n holes of radius rh sit side by side somewhere inside the edge? Hole centres on a circle of
    // radius ro are 2 ro sin(pi/n) apart, which must be at least 2 rh + MinWall, and ro can be at most
    // rMin - rh - MinWall. One hole has no neighbours.
    public static bool NeighboursFit(double rMin, double rh, int n)
    {
        if (n < 2) return true;
        double roMax = rMin - rh - MinWall;
        return 2 * roMax * Math.Sin(Math.PI / n) >= 2 * rh + MinWall;
    }

    // The most output holes that fit at the smallest pin size.
    public static int MaxOutputPinCount(double rMin, double rhSmallest)
    {
        for (int n = MaxOutputPinCountOffered; n >= 2; n--)
        {
            if (NeighboursFit(rMin, rhSmallest, n)) return n;
        }
        return 1;
    }

    // The biggest hole radius that still fits between the centre hole and the edge, and beside its neighbours.
    //   centre and edge:  rc + rh + wall <= ro <= rMin - rh - wall   =>  rh <= (rMin - rc - 2 wall) / 2
    //   neighbours:       2 rh + wall <= 2 s (rMin - rh - wall), s = sin(pi/n)
    //                     =>  rh <= (2 s (rMin - wall) - wall) / (2 + 2 s)
    public static double MaxHoleRadius(double rMin, double rc, int n)
    {
        double fromCentreAndEdge = (rMin - rc - 2 * MinWall) / 2;
        if (n < 2) return fromCentreAndEdge;

        double s = Math.Sin(Math.PI / n);
        double fromNeighbours = (2 * s * (rMin - MinWall) - MinWall) / (2 + 2 * s);
        return Math.Min(fromCentreAndEdge, fromNeighbours);
    }

    // The output hole is the pin + 2E + clearance, so the biggest pin is the biggest hole minus 2E + c.
    public static double MaxOutputPinDiameter(DriveParameters p, double rMin, double rc, int n)
    {
        return RoundDown(2 * MaxHoleRadius(rMin, rc, n) - 2 * p.Eccentricity - p.PinClearance, 0.1);
    }

    // Where the output pin circle may go for holes of radius rh (diameters, mm):
    //   smallest: clear of the centre hole, and wide enough for the holes to clear each other
    //   largest:  clear of the edge
    public static (double Min, double Max) OutputPinCircleRange(double rMin, double rc, double rh, int n)
    {
        double lowest = rc + rh + MinWall;
        if (n >= 2)
        {
            lowest = Math.Max(lowest, (2 * rh + MinWall) / (2 * Math.Sin(Math.PI / n)));
        }
        double highest = rMin - rh - MinWall;

        double min = RoundUp(2 * lowest, 0.1);
        double max = Math.Max(RoundDown(2 * highest, 0.1), min);
        return (min, max);
    }

    // Round to the control steps, always towards the safe side.
    private static double RoundDown(double value, double step) => Math.Round(Math.Floor(value / step + 1e-9) * step, 4);
    private static double RoundUp(double value, double step)   => Math.Round(Math.Ceiling(value / step - 1e-9) * step, 4);
}
