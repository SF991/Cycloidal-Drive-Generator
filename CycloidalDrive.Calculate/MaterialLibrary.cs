namespace CycloidalDrive.Calculate;

// Young's Modulas and Stresses in MPa. Denisty is in g/cm^3
// Static: there's only ever one library, so it's never made with 'new'.
public static class MaterialLibrary
{
    private static readonly Dictionary<string, Material> _materials = new()
    {
        // PLA: typical FDM values. Allowable = 1.67 x yield (~50 MPa), the Hertz line-contact first-yield limit
        ["pla"] = new Material(
            Id: "pla",
            Name: "PLA",
            YoungsModulus: 3000,
            PoissonRatio: 0.35,
            AllowableContactStress: 83,
            Density: 1.24
        ),

        // PETG: typical FDM values. Allowable = 1.67 x yield (~45 MPa)
        ["petg"] = new Material(
            Id: "petg",
            Name: "PETG",
            YoungsModulus: 2100,
            PoissonRatio: 0.37,
            AllowableContactStress: 75,
            Density: 1.27
            ),

        // ABS: typical FDM values. Allowable = 1.67 x yield (~40 MPa), the Hertz line-contact first-yield limit
        ["abs"] = new Material(
            Id: "abs",
            Name: "ABS",
            YoungsModulus: 2200,
            PoissonRatio: 0.35,
            AllowableContactStress: 67,
            Density: 1.04
        ),

        // 304 stainless steel (annealed). Allowable = 1.67 x yield (215 MPa)
        ["ss304"] = new Material(
            Id: "ss304",
            Name: "304 Stainless Steel",
            YoungsModulus: 193000,
            PoissonRatio: 0.29,
            AllowableContactStress: 359,
            Density: 8.00
        )
    };

    // Every material, in the order above: the web page lists these in its dropdowns.
    public static IReadOnlyCollection<Material> All => _materials.Values;

    // The material with this id, or null if there isn't one (so a bad id from a URL can be refused).
    public static Material? Find(string id) => _materials.GetValueOrDefault(id);
}
