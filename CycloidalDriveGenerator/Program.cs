using CycloidalDrive.Calculate;

var builder = WebApplication.CreateBuilder(args); //creates the web app builder
var app = builder.Build(); // create a web app object

app.UseDefaultFiles(); // when somone vists the root ("/") fund index.html
app.UseStaticFiles(); // pulls the files from the wwwroot folder

// endpoint: every material, so the page can fill its two material dropdowns from one list
app.MapGet("/materials", () => MaterialLibrary.All);

// endpoint: the whole disc (profile, holes, results) and its contact stress check, in one request
app.MapGet("/disc", (double pinCircleDiameter, double pinDiameter, double pinClearance,
        int lobes, double lambda,
        int outputPinCount, double outputPinDiameter, double outputPinCircleDiameter,
        double centreHoleDiameter,
        double inputTorque, int discCount, string discMaterial, string pinMaterial,
        double safetyFactor, double discThickness) =>
    {
        // Values no disc can be made from are refused (HTTP 400). Everything else that's too big
        // or too small is moved inside its limits by Design().
        if (lobes < 2 || pinCircleDiameter <= 0 || pinDiameter <= 0 || pinClearance < 0 ||
            outputPinCount < 1 || outputPinDiameter <= 0 || outputPinCircleDiameter <= 0 ||
            centreHoleDiameter <= 0)
        {
            return Results.BadRequest("Every size must be above 0, with at least 2 lobes and 1 output pin.");
        }

        // The load can't be checked without real materials and positive numbers.
        Material? disc = MaterialLibrary.Find(discMaterial);
        Material? pin  = MaterialLibrary.Find(pinMaterial);
        if (disc is null || pin is null)
        {
            return Results.BadRequest("Unknown material.");
        }
        if (inputTorque <= 0 || discCount < 1 || discCount > 2 || safetyFactor < 1 || discThickness <= 0)
        {
            return Results.BadRequest("Torque and thickness must be above 0, with 1 or 2 discs and a safety factor of at least 1.");
        }

        var request = new DesignRequest(pinCircleDiameter, pinDiameter, pinClearance, lobes + 1, lambda,
                                        outputPinCount, outputPinDiameter, outputPinCircleDiameter, centreHoleDiameter);
        DiscDesign design = CalculateAll.Design(request, 20);

        // The stress check uses the drive values Design() settled on, not the raw request.
        var load = new LoadCase(inputTorque, discCount, disc, pin, safetyFactor, discThickness);
        StrengthResults strength = ContactStress.Check(design.Drive, load);

        // An anonymous object: no record needed just to send two things back.
        // It becomes the JSON { "design": {...}, "strength": {...} }
        return Results.Ok(new { design, strength });
    });

app.Run(); // starts the app as asp.net (kestrel web server)
