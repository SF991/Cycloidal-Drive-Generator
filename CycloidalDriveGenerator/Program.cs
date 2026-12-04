using CycloidalDrive.Calculate;

var builder = WebApplication.CreateBuilder(args); //creates the web app builder
var app = builder.Build(); // create a web app object

app.UseDefaultFiles(); // when somone vists the root ("/") fund index.html
app.UseStaticFiles(); // pulls the files from the wwwroot folder

// endpoint: the whole disc (profile, holes, results) in one request
app.MapGet("/disc", (double pinCircleDiameter, double pinDiameter, double pinClearance,
        int lobes, double eccentricity,
        int outputPinCount, double outputPinDiameter, double outputPinCircleDiameter,
        double centreHoleDiameter) =>
    {
        var p = new DriveParameters(pinCircleDiameter, pinDiameter, pinClearance, lobes + 1, eccentricity);
        var h = new HoleParameters(outputPinCount, outputPinDiameter, outputPinCircleDiameter, centreHoleDiameter);
        return CalculateAll.Design(p, h, 20);
    });

app.Run(); // starts the app as asp.net (kestrel web server)