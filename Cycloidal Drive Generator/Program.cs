var builder = WebApplication.CreateBuilder(args);//creates the web app builder
var app = builder.Build();// create a web app object

app.UseDefaultFiles();// when somone vists the root ("/") fund index.html
app.UseStaticFiles();// pulls the files from the wwwroot folder

app.Run();// starts the app as a asp.net (kestrel web server)