namespace CycloidalDrive.Calculate;

// What the disc has to carry and what it's made of: the inputs to the contact stress check
// (ALGORITHMS.md section 4). Kept apart from DesignRequest, because the shape of the disc
// doesn't depend on the load: only its thickness does.
public record LoadCase(
    double InputTorque,          // N·m, from the motor (the maths converts it to N·mm)
    int DiscCount,               // discs sharing the torque: 1, or 2 mounted 180 degrees apart
    Material DiscMaterial,
    Material PinMaterial,        // the housing pins the disc lobes press against
    double TargetSafetyFactor,   // on the stress: design stress = allowable / FoS
    double DiscThickness);       // mm, the thickness you plan to make, to work out its safety factor
