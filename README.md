# WordPerfect Document Metadata and Preview for SkyCD

Read extended document properties and preview the leading text in WordPerfect documents and templates.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **WordPerfect Document Metadata and Preview**, and install it. Restart SkyCD to load the plugin.

## Supported formats

[WordPerfect WPD and WPT](https://en.wikipedia.org/wiki/WordPerfect).

## Run the tests

Run the test suite with the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source.

    dotnet test tests/SkyCD.Plugin.Metadata.WordPerfect.Tests/SkyCD.Plugin.Metadata.WordPerfect.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) accompanies the extracted code.
