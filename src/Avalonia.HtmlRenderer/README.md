# Avalonia.HtmlRenderer

Fully managed HTML rendering controls for [Avalonia](https://avaloniaui.net), based on the [HTML-Renderer](https://github.com/ArthurHub/HTML-Renderer) project.

This library is meant for displaying simple, mostly static HTML. It is not a browser: it does not run JavaScript, and many modern HTML and CSS features are not supported. To display full web pages, use [Avalonia.Controls.WebView](https://www.nuget.org/packages/Avalonia.Controls.WebView) instead.

## Getting started

Install the package:

```shell
dotnet add package Avalonia.HtmlRenderer
```

The controls are available in the default Avalonia XAML namespace:

```xml
<StackPanel xmlns="https://github.com/avaloniaui">
  <HtmlLabel Text="&lt;p&gt;Hello, &lt;b&gt;world&lt;/b&gt;!&lt;/p&gt;" />
</StackPanel>
```

- `HtmlLabel` sizes itself to its content and never shows scrollbars.
- `HtmlPanel` fills the available space and scrolls its content.

See the [demo project](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/tree/main/demo) for more examples.

## License

MIT. Includes modified HTML-Renderer source code under the BSD 3-Clause license, see `THIRD-PARTY-NOTICES.txt` in the package.
