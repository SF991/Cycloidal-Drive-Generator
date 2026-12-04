using CycloidalDrive.Calculate;
using Xunit;

namespace CycloidalDrive.Tests;

// Hertz contact stress and disc thickness (ALGORITHMS.md section 4), using the 14:1 build
public class ContactStressTests
{
    // 14:1 build: R = 29, 5 mm pins with 0.1 clearance, 15 pins, E = 1 (so lambda = 15/29 = 0.517)
    private static readonly DriveParameters Build14 = new(58, 5, 0.1, 15, 1);

    private static readonly Material Petg  = MaterialLibrary.Find("petg")!;
    private static readonly Material Pla   = MaterialLibrary.Find("pla")!;
    private static readonly Material Abs   = MaterialLibrary.Find("abs")!;
    private static readonly Material Steel = MaterialLibrary.Find("ss304")!;

    // NEMA 17 at 0.4 N·m, two PETG discs on steel pins, target safety factor 1.25, discs 5 mm thick
    private static readonly LoadCase Load14 = new(0.4, 2, Petg, Steel, 1.25, 5);

    // ---------- torque and materials (hand calcs) ----------

    [Fact]
    public void Torque_IsInputTimesRatio_SharedBetweenTheDiscs()
    {
        StrengthResults s = ContactStress.Check(Build14, Load14);

        Assert.Equal(5.6, s.OutputTorque, 6);    // 0.4 x 14
        Assert.Equal(2.8, s.TorquePerDisc, 6);   // 5.6 / 2
    }

    [Fact]
    public void EffectiveModulus_PetgOnSteel_MatchesHandCalc()
    {
        // 1/E* = (1 - 0.29^2)/193000 + (1 - 0.37^2)/2100 = 4.7456e-6 + 4.1100e-4
        Assert.Equal(2405.317, ContactStress.EffectiveModulus(Steel, Petg), 2);
    }

    [Fact]
    public void Allowable_IsTheWeakerMaterial()
    {
        // ABS pins (67 MPa) are weaker than a PETG disc (75 MPa), so the pins set the limit
        StrengthResults s = ContactStress.Check(Build14, Load14 with { PinMaterial = Abs });

        Assert.Equal(67, s.AllowableStress, 6);
        Assert.Equal("ABS", s.LimitingMaterial);
        Assert.Equal(67 / 1.25, s.DesignStress, 6);
    }

    // ---------- pin forces ----------

    [Fact]
    public void LeverArmShare_IsOneAtTheLongestArm_AndZeroOrLessOutsideTheLoadedHalf()
    {
        double lambda = 0.52;

        Assert.Equal(1, ContactStress.LeverArmShare(Math.Acos(lambda), lambda), 9);   // cos(theta) = lambda
        Assert.Equal(0, ContactStress.LeverArmShare(0, lambda), 9);
        Assert.True(ContactStress.LeverArmShare(1.5 * Math.PI, lambda) < 0);          // this pin would have to pull
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.1)]
    [InlineData(0.3)]
    public void PinForces_MomentsAddUpToTheTorque(double phase)
    {
        // whatever position the drive is in, sum(F x lever arm) about the disc centre is the torque
        const double torque = 2800;
        double lambda     = 15.0 / 29;
        double longestArm = 1 * 14;   // E(N-1)

        double moment = ContactStress.PinForces(Build14, torque, phase)
            .Sum(pin => pin.Force * longestArm * ContactStress.LeverArmShare(pin.Angle, lambda));

        Assert.Equal(torque, moment, 6);
    }

    [Fact]
    public void MaxPinForce_14To1_IsCloseToTheFormula()
    {
        // 4T / (E N (N-1)) = 4 x 2800 / (1 x 15 x 14) = 53.33 N; with 15 pins the pin-by-pin sum is within 1%
        double force = ContactStress.MaxPinForce(Build14, 2800);

        Assert.InRange(force, 53.333 * 0.99, 53.333 * 1.01);
    }

    [Fact]
    public void MaxPinForce_FewPins_IsMoreThanTheFormula()
    {
        // 5 lobes at lambda 0.85: at some positions only two pins push hard, so the smooth
        // N/4 formula underestimates the largest pin force
        var p = new DriveParameters(58, 3, 0.1, 6, 0.85 * 29 / 6);
        double formula = 4 * 1000 / (p.Eccentricity * 6 * 5);

        Assert.True(ContactStress.MaxPinForce(p, 1000) > 1.2 * formula);
    }

    // ---------- contact geometry (hand calcs) ----------

    [Fact]
    public void PathCurvature_OfACircle_IsOneOverItsRadius_AndPositive()
    {
        // E = 0: the pin-centre path is the pin circle, which bends towards the disc centre
        Assert.Equal(1.0 / 29, CycloidalDisc.PathCurvature(29, 15, 0, 0.7), 9);
    }

    [Theory]
    [InlineData(0.0,        2.5)]        // straight disc edge: R_eq is just the pin radius
    [InlineData(1 / 7.6,    1.666667)]   // convex: disc radius 7.6 - 2.6 = 5, so 1/R_eq = 1/2.5 + 1/5
    [InlineData(-1 / 7.4,   3.333333)]   // concave: disc radius 7.4 + 2.6 = 10, so 1/R_eq = 1/2.5 - 1/10
    public void EquivalentRadius_MatchesHandCalcs(double pathCurvature, double expected)
    {
        double discCurvature = ContactStress.DiscCurvature(pathCurvature, 2.6);

        Assert.Equal(expected, ContactStress.EquivalentRadius(2.5, discCurvature), 5);
    }

    [Fact]
    public void EquivalentRadius_ValleyIsFlatterThanTheTip()
    {
        // a pin deep in a valley (theta near 0) sits in a concave curve; near the tip (theta near pi) it's convex
        Assert.True(ContactStress.EquivalentRadiusAt(Build14, 0.1) > 2.5);
        Assert.True(ContactStress.EquivalentRadiusAt(Build14, 3.0) < 2.5);
    }

    // ---------- Hertz (hand calcs) ----------

    [Fact]
    public void PeakStress_MatchesHandCalc()
    {
        // sqrt(100 x 2000 / (pi x 10 x 2)) = sqrt(3183.10) = 56.419 MPa
        Assert.Equal(56.4190, ContactStress.PeakStress(100, 2000, 10, 2), 4);
    }

    [Fact]
    public void MinThickness_GivesExactlyTheDesignStress()
    {
        double b = ContactStress.MinThickness(100, 2000, 2, 56.4190);

        Assert.Equal(10, b, 3);
        Assert.Equal(56.4190, ContactStress.PeakStress(100, 2000, b, 2), 9);
    }

    // ---------- the whole check ----------

    [Fact]
    public void WorstContact_IsPastTheMostLoadedPin_WhereTheDiscIsMoreCurved()
    {
        var worst = ContactStress.WorstContact(Build14, 2800);
        double mostLoadedPin = Math.Acos(15.0 / 29);   // cos(theta) = lambda, 58.9 degrees

        Assert.True(worst.Angle > mostLoadedPin);
        Assert.True(worst.EquivalentRadius < 2.5);     // the disc is convex there
        Assert.True(worst.Force < ContactStress.MaxPinForce(Build14, 2800));
    }

    [Fact]
    public void Check_14To1Build_MatchesTheIndependentModel()
    {
        // From a separate smooth-load model (not this code): worst contact 81.5 degrees round, 49.96 N,
        // R_eq 1.798 mm (F/R_eq = 27.79 N/mm), so b = 5.91 mm for a safety factor of 1.25, and
        // 65.2 MPa (FoS 1.150) at 5 mm. This code adds up the pins one by one, so it should agree within 1%.
        // F/R_eq is almost flat near its peak, so the angle it lands on can move a degree or so, taking F
        // and R_eq with it (looser checks); their ratio, which sets the thickness, barely moves (tight checks).
        StrengthResults s = ContactStress.Check(Build14, Load14);

        Assert.InRange(s.ContactAngle, 79, 84);
        Assert.InRange(s.ContactForce, 49.96 * 0.98, 49.96 * 1.02);
        Assert.InRange(s.EquivalentRadius, 1.798 * 0.98, 1.798 * 1.02);
        Assert.InRange(s.ContactForce / s.EquivalentRadius, 27.79 * 0.99, 27.79 * 1.01);
        Assert.InRange(s.RequiredThickness, 5.91 * 0.99, 5.91 * 1.01);
        Assert.Equal(6.0, s.RecommendedThickness, 6);
        Assert.InRange(s.PeakStress, 65.2 * 0.99, 65.2 * 1.01);
        Assert.InRange(s.SafetyFactor, 1.150 * 0.99, 1.150 * 1.01);
    }

    [Fact]
    public void Check_AtTheRequiredThickness_GivesTheTargetSafetyFactor()
    {
        double required = ContactStress.Check(Build14, Load14).RequiredThickness;

        StrengthResults s = ContactStress.Check(Build14, Load14 with { DiscThickness = required });

        Assert.Equal(1.25, s.SafetyFactor, 9);
        Assert.Equal(60, s.PeakStress, 9);   // the design stress, 75 / 1.25
    }

    [Fact]
    public void RequiredThickness_ScalesWithTorque_AndWithSafetyFactorSquared()
    {
        double b = ContactStress.Check(Build14, Load14).RequiredThickness;

        // twice the torque, or one disc instead of two: twice the force, so twice the thickness
        Assert.Equal(2 * b, ContactStress.Check(Build14, Load14 with { InputTorque = 0.8 }).RequiredThickness, 6);
        Assert.Equal(2 * b, ContactStress.Check(Build14, Load14 with { DiscCount = 1 }).RequiredThickness, 6);

        // the safety factor is on the stress and b goes with 1/stress^2, so twice the FoS is four times as thick
        Assert.Equal(4 * b, ContactStress.Check(Build14, Load14 with { TargetSafetyFactor = 2.5 }).RequiredThickness, 6);
    }

    [Fact]
    public void StrongerDisc_SameStiffness_IsThinner()
    {
        // twice the allowable stress: b goes with 1/stress^2, so a quarter of the thickness
        double b       = ContactStress.Check(Build14, Load14).RequiredThickness;
        var strongPetg = Petg with { AllowableContactStress = 150 };

        Assert.Equal(b / 4, ContactStress.Check(Build14, Load14 with { DiscMaterial = strongPetg }).RequiredThickness, 6);
    }

    [Fact]
    public void PlaDisc_IsThickerThanPetg_BecauseItIsStiffer()
    {
        // PLA is stronger (83 vs 75 MPa) but stiffer (3000 vs 2100 MPa). A stiffer disc squashes less,
        // so the contact patch is narrower and the stress higher: b goes with E* / allowable^2
        double petg = ContactStress.Check(Build14, Load14).RequiredThickness;
        double pla  = ContactStress.Check(Build14, Load14 with { DiscMaterial = Pla }).RequiredThickness;

        Assert.True(pla > petg);
    }

    // ---------- warnings ----------

    [Fact]
    public void Warns_WhenBelowTheTargetSafetyFactor()
    {
        // two 5 mm PETG discs: FoS about 1.15, under the 1.25 target but above 1
        StrengthResults s = ContactStress.Check(Build14, Load14);

        Assert.Contains(s.Warnings, w => w.Contains("below the target"));
    }

    [Fact]
    public void Warns_WhenTheDiscWouldDent()
    {
        // one 5 mm PETG disc carrying all 5.6 N·m: FoS about 0.81
        StrengthResults s = ContactStress.Check(Build14, Load14 with { DiscCount = 1 });

        Assert.True(s.SafetyFactor < 1);
        Assert.Contains(s.Warnings, w => w.Contains("dent"));
    }

    [Fact]
    public void NoWarnings_WhenThickEnough()
    {
        StrengthResults s = ContactStress.Check(Build14, Load14 with { DiscThickness = 6 });

        Assert.Empty(s.Warnings);
    }

    // ---------- every design the limits allow ----------

    [Theory]
    [MemberData(nameof(DesignLimitsTests.ExtremeRequests), MemberType = typeof(DesignLimitsTests))]
    public void Check_AnyDesign_GivesFiniteResults(
        double pinCircle, double pinDiameter, int pinCount, double lambda,
        int outputCount, double outputPin, double outputCircle, double centre)
    {
        var request = new DesignRequest(pinCircle, pinDiameter, 0.1, pinCount, lambda,
                                        outputCount, outputPin, outputCircle, centre);
        DiscDesign design = CalculateAll.Design(request, 20);

        StrengthResults s = ContactStress.Check(design.Drive, Load14);

        Assert.True(double.IsFinite(s.RequiredThickness) && s.RequiredThickness > 0);
        Assert.True(double.IsFinite(s.SafetyFactor) && s.SafetyFactor > 0);
        Assert.True(s.EquivalentRadius > 0);
    }
}
