namespace CycloidalDrive.Calculate;

public class MaterialLibrary
{
    private static Dictionary<string, Material> _materials= new()
    {
        // PLA: typical FDM values. Allowable = 1.67 x yield (~50 MPa), the Hertz line-contact first-yield limit
        ["pla"] = new Material(
            Id: "pla",
            Name: "Pla",
            YoungsModulus: 3000,
            PoissonRatio: 0.35,
            AllowableContactStress: 83, // MPa
            Density: 1.24 // g/cm³
        ),

        // PETG: typical FDM values. Allowable = 1.67 x yield (~45 MPa)
        ["petg"] = new Material(
            Id: "petg",
            Name: "Petg",
            YoungsModulus: 2100,
            PoissonRatio: 0.37,
            AllowableContactStress: 75, // MPa
            Density: 1.27 // g/cm³
            ),

        // ABS: typical FDM values. Allowable = 1.67 x yield (~40 MPa), the Hertz line-contact first-yield limit
        ["abs"] = new Material(
            Id: "abs",
            Name: "ABS",
            YoungsModulus: 2200,            // MPa
            PoissonRatio: 0.35,
            AllowableContactStress: 67,     // MPa
            Density: 1.04                   // g/cm³
        ),

        // 304 stainless steel (annealed). Allowable = 1.67 x yield (215 MPa)
        ["ss304"] = new Material(
            Id: "ss304",
            Name: "304 Stainless Steel",
            YoungsModulus: 193000,          // MPa (193 GPa)
            PoissonRatio: 0.29,
            AllowableContactStress: 359,    // MPa
            Density: 8.00                   // g/cm³
        )
    };
}