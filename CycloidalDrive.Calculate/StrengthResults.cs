namespace CycloidalDrive.Calculate;

// The contact stress results for one disc (ALGORITHMS.md section 4), shown in the Results panel.
public record StrengthResults(
    double OutputTorque,          // N·m, input torque x ratio (losses ignored)
    double TorquePerDisc,         // N·m, output torque / discs
    double MaxPinForce,           // N, the largest force on any one pin as the drive turns
    double EffectiveModulus,      // MPa, E* (not the eccentricity E)
    double ContactAngle,          // degrees round from the eccentric's direction to the worst contact
    double ContactForce,          // N, the pin force at the worst contact
    double EquivalentRadius,      // mm, R_eq at the worst contact
    double AllowableStress,       // MPa, the weaker material's allowable contact stress
    string LimitingMaterial,      // the name of that weaker material
    double DesignStress,          // MPa, allowable / target safety factor
    double RequiredThickness,     // mm, the thinnest disc that meets the target safety factor
    double RecommendedThickness,  // mm, the required thickness rounded up to the next ThicknessStep
    double PeakStress,            // MPa, peak contact stress (sigma_max) at your thickness
    double SafetyFactor,          // allowable / peak stress, at your thickness
    List<string> Warnings);
