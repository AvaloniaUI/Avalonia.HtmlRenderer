![License](https://img.shields.io/github/license/avaloniaui/avalonia.svg) [![NuGet](https://img.shields.io/nuget/v/Avalonia.HtmlRenderer.svg)](https://www.nuget.org/packages/Avalonia.HtmlRenderer) [![downloads](https://img.shields.io/nuget/dt/avalonia.htmlrenderer)](https://www.nuget.org/packages/Avalonia.HtmlRenderer)

# Avalonia.HtmlRenderer

Avalonia port of the https://github.com/ArthurHub/HTML-Renderer project.
Fully managed implementation of HTML engine.

Note, this library doesn't replace WebView/WebBrowser controls, as its capabilities are limited.
Many modern HTML features are not supported.

For samples, see Demo project.

```xml
<PackageReference Include="Avalonia.HtmlRenderer" Version="12.0.0" />
```


https://user-images.githubusercontent.com/3163374/220894702-ccac91f5-a027-4bae-8dcb-cba942fe32fe.mp4

## Building

Shared build files come from the `build-common` submodule, so initialize it first:

```shell
git submodule update --init
dotnet run --project build/_build.csproj
```

This builds the library and the desktop demo, then installs the package into the local NuGet cache as version `9999.0.0-localbuild`.
To only create the package in `artifacts/packages`, add `-- --target CreateNugetPackages`.

## License

[MIT](licence.md). Includes modified [HTML-Renderer](https://github.com/ArthurHub/HTML-Renderer) source code under the BSD 3-Clause license, see [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
