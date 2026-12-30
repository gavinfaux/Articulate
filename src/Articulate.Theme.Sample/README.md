# Articulate.Theme.Sample

`Articulate.Theme.Sample` is a small Razor Class Library theme package for Articulate.

- Canonical theme key: `Sample`
- Views use modern Razor layout files with `_ViewStart.cshtml` and `_Layout.cshtml`
- Theme views live under `App_Plugins/Articulate/Themes/Sample/Views/`
- Theme assets live under `wwwroot/App_Plugins/Articulate/Themes/Sample/assets/`

The package registers itself with Articulate by contributing the `Sample` theme key through `IArticulateThemeDescriptorProvider`.

## Local use

Build the sample theme for local validation with any package lane:

```sh
dotnet run --file build/build.cs -- build --lane v17 --sample
dotnet run --file build/build.cs -- build --lane v18 --sample
dotnet run --file build/build.cs -- build --lane v19 --sample
```

Native E2E and Docker test sites use the resulting package locally. It is not published to the general NuGet feed.

## Views

This sample uses `_ViewStart.cshtml` and `_Layout.cshtml`, and theme-owned partials such as `Menu.cshtml`, `Pager.cshtml`, `PostCard.cshtml` and `CommentsDisqus.cshtml`.

See the [Articulate docs](https://shazwazza.github.io/Articulate/) for the full theme guidance:

- [Creating a theme](https://shazwazza.github.io/Articulate/themes/creating-a-theme/)
- [Theme file structure](https://shazwazza.github.io/Articulate/themes/theme-file-structure/)
- [Comments](https://shazwazza.github.io/Articulate/guides/comments/)

For local development in this repository, the sample theme is referenced by `Articulate.Tests.Website`.
