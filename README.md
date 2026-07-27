# Luxel.UI.App GitHub Packages sample

This is a standalone .NET 10 application that restores and runs [`Luxel.UI.App`](https://github.com/ikihiki/luxel/pkgs/nuget/Luxel.UI.App) version `0.1.0-ci.1` from GitHub Packages.

The repository intentionally contains no `ProjectReference` and has no dependency on a Luxel source checkout. CI restores the package into a clean GitHub-hosted runner, builds it, verifies the bundled SPIR-V/DXIL/font assets, and renders one frame under Linux X11 + Vulkan.

## Local setup

GitHub Packages requires authentication even for public NuGet packages. Create a GitHub personal access token (classic) with `read:packages`, then configure the checked-in source without committing the token:

```bash
dotnet nuget update source github_luxel \
  --username YOUR_GITHUB_USERNAME \
  --password YOUR_GITHUB_TOKEN \
  --store-password-in-clear-text \
  --configfile NuGet.Config
```

Then restore and run:

```bash
dotnet restore --configfile NuGet.Config
dotnet run
```

`NuGet.Config` is committed without credentials. Do not commit the authenticated version.
