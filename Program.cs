using Luxel.Controls;
using Luxel.UI;
using Luxel.UI.App;
using static Luxel.Controls.Kit;

LuxelAppBuilder builder = LuxelApp.CreateBuilder(args);
builder.Options.Title = "Luxel GitHub Package Sample";
builder.Options.Width = 720;
builder.Options.Height = 420;
builder.Options.Theme = Theme.Dark;
builder.Options.RunFrames = int.TryParse(Environment.GetEnvironmentVariable("LUXEL_RUN_FRAMES"), out int frames)
    ? frames
    : null;

LuxelUiApplication app = builder.Build();
app.MapScreen("/", navigation => Center()[
    Card(VStack(12)[
        Heading("Luxel.UI.App from GitHub Packages"),
        Text("This application has no reference to the Luxel source repository."),
        Button(_ => navigation.Navigate("/verified"), "Verify navigation")
    ])
]);
app.MapScreen("/verified", navigation => Center()[
    Card(VStack(12)[
        Heading("Package verified"),
        Text("Windowing, rendering, controls, assets, and routing were restored from the package."),
        Button(_ => navigation.Back(), "Back")
    ])
]);

app.Run("/");
