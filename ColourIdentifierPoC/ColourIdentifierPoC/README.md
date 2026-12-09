# Colour Identifier – Proof of Concept

A small proof of concept for the final year project *Machine Learning versus CIEDE2000 Colour Matching for Naming Colours under Different Lighting*.

Upload a photo, click an object, and the app names its colour. It shows the confidence, the RGB, HEX and CIELAB values, the class scores and the feature vector the ML model uses.

## What is in the solution

| Project | What it does |
|---|---|
| `src/ColourCore` | Class library with the colour logic: sRGB to CIELAB conversion, the CIEDE2000 formula, the 12 reference colours, the CIEDE2000 classifier and a **simulated** ML classifier. |
| `src/ColourIdentifier.Web` | ASP.NET Core app. Serves the web page in `wwwroot` and an API (`POST /api/identify`) that runs the ColourCore classifiers. |
| `tests/ColourCore.Tests` | xUnit tests. CIEDE2000 is checked against the published reference values of Sharma, Wu and Dalal (2005). |

## How to run it

1. Open `ColourIdentifierPoC.sln` in Visual Studio 2022 (17.8 or later) or Visual Studio 2026, with the **ASP.NET and web development** workload installed.
2. In Solution Explorer, right-click **ColourIdentifier.Web** and choose **Set as Startup Project**.
3. Press **F5**. A browser opens at `http://localhost:5080`.
4. Click a coloured block in the sample image, or upload your own photo.
   - The **Engine** line shows `C# ColourCore (server)` when the C# code produced the result.
   - Try **Simulate warm bulb**, then switch **Lighting correction** on and off.
5. To run the tests, open **Test > Test Explorer** and click **Run All**.

NuGet packages (xUnit) download automatically the first time you build, so an internet connection is needed once.

## How it works

1. The browser loads the photo and resizes it to a maximum of 1,200 px.
2. Grey-world lighting correction estimates the light colour from the whole photo and corrects it (optional).
3. A square area around the click is sampled; very light or dark outlier pixels are removed and the median colour is used.
4. The colour and the light-colour features are sent to `/api/identify`.
5. ColourCore classifies the colour using either CIEDE2000 matching or the simulated ML model, and returns the top 5 scores.

## Proof-of-concept limitations

- **The ML model is simulated.** `SimulatedMlClassifier` converts colour distances into probabilities with a simple formula. In the final project it is replaced by a LightGBM model trained with ML.NET on labelled phone photos.
- The 12 reference colours are hand-picked here; in the final project they are calculated from the training data.
- This is a web app for demonstration. The final app is an Android app built with .NET MAUI that reuses the ColourCore library.
- If the C# server is not running (for example when the page is opened as a file), the page falls back to the same logic written in JavaScript.
