using ColourCore;

// Colour Identifier - proof of concept.
// Serves the web page in wwwroot and exposes the ColourCore classifiers through a small API.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DeltaE2000Classifier>();
builder.Services.AddSingleton<SimulatedMlClassifier>();

var app = builder.Build();

app.UseDefaultFiles();   // serves wwwroot/index.html at "/"
app.UseStaticFiles();

// Lets the page check whether the C# back end is running.
app.MapGet("/api/health", () => Results.Ok(new { status = "ok", engine = "C# ColourCore" }));

// Classifies one sampled colour. The browser samples the tapped area of the photo
// and sends the representative colour plus the light-colour features.
app.MapPost("/api/identify", (IdentifyRequest request, DeltaE2000Classifier deltaE, SimulatedMlClassifier ml) =>
{
    if (request.R is < 0 or > 255 || request.G is < 0 or > 255 || request.B is < 0 or > 255)
        return Results.BadRequest(new { error = "RGB values must be between 0 and 255." });

    if (request.Method is not ("ml" or "de"))
        return Results.BadRequest(new { error = "Method must be \"ml\" (machine learning) or \"de\" (CIEDE2000)." });

    var sample = new ColourSample(request.R, request.G, request.B,
        request.LightR, request.LightG, request.LightB, request.CorrectionApplied);

    IColourClassifier classifier = request.Method == "de" ? deltaE : ml;  // only "ml" or "de" reach this line
    return Results.Ok(classifier.Classify(sample));
});

app.Run();

/// <summary>JSON body sent by the page to /api/identify.</summary>
public record IdentifyRequest(int R, int G, int B, double LightR, double LightG, double LightB, bool CorrectionApplied, string Method);
