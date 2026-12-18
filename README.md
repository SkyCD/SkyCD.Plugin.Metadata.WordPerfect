[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.WordPerfect?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.WordPerfect?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# WordPerfect Document Metadata and Preview

When SkyCD indexes a folder of [WordPerfect](https://www.wordperfect.com/) documents, this plugin
reads the details each file already carries about itself: title, author, subject, keywords,
category, owner, project, revision and version numbers, and the dates the document was created,
completed, recorded, modified and versioned. It also draws a small picture of the document's
opening text, so a catalog entry tells you what the file is instead of showing a bare name like
`report-1997-3.wpd`. Everything is read locally from the file you already own: no online lookup, no
account, and the file on disk is never changed.

Supported files: WordPerfect documents (`.wpd`) and templates (`.wpt`), whether they are stored as
one plain file or inside the container file that older WordPerfect releases used.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "WordPerfect Document Metadata and Preview" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

Version 0.1.6 and newer need SkyCD 3.0.3 or newer.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.WordPerfect.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the contents of its `lib/` folder into a
   new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Releases also feed the marketplace:
[plugins.json manifest](https://skycd.github.io/SkyCD.Plugin.Metadata.WordPerfect/plugins.json)
and [NuGet service index](https://skycd.github.io/SkyCD.Plugin.Metadata.WordPerfect/index.json).

## Usage

The plugin adds no window of its own. It answers SkyCD's metadata collection, which runs while you
scan a folder, and the **Fill missing data…** command for the files you select afterwards.

1. Scan or rescan the folder that holds your WordPerfect documents, for example a folder containing
   `Annual Report.wpd`.
2. After the scan, each document's catalog entry carries the facts the file provides: `Container`
   (`wpd`), `Storage` (`compound` when the document sits inside a container file, `flat` otherwise)
   and `FormatVersion` (`5`, `6.0`, `6.1+`, `Mac 2.x`, `Mac 3.0-3.5`, `Mac 3.5e` or `unknown`).
   Documents that carry a document summary also fill `Title`, `Author`, `Subject`, `Keywords`,
   `Category`, `Abstract`, `Comments`, `Office`, `Department`, `Division`, `Owner`, `Project`,
   `Publisher`, `Language`, `Source`, `Status`, `Security`, `Purpose`, `RevisionNumber`,
   `VersionNumber`, `DocumentNumber`, `CreatedAt`, `CompletedAt`, `RecordedAt`, `ModifiedAt` and
   `VersionDate`. Only the fields a document actually contains are filled, so an empty field stays
   empty rather than being guessed.
3. Documents whose text can be read also get a preview image: the opening text laid out as a page,
   stored on the entry and shown in SkyCD's preview and thumbnail views.
4. To fill an entry that was scanned before the plugin was installed, select the file and choose
   **Fill missing data…**.

## What this plugin reads, and what it does not

- The document summary fields come from WordPerfect 6 and later, which the plugin labels `6.0` and
  `6.1+`. WordPerfect 5 documents still give `Container`, `Storage`, `FormatVersion` and a preview
  image, but no summary fields.
- Macintosh WordPerfect documents give their header facts and format version only. Their text is
  laid out differently, so no preview is drawn rather than a guess.
- Password-protected documents are reported as needing a password. The plugin never decrypts a file.
- Text that could only be salvaged from the raw document area also produces no preview, because it
  is not a reliable reading of the document.
- A damaged, truncated or unrelated file produces no values and does not stop the scan.
- A file above the plugin's 64 MB size cap is refused before it is read. SkyCD's own limits are
  usually smaller and apply first.
- Nothing is written back to disk, and the plugin only holds the file's bytes in memory, so a
  document cannot make SkyCD open some other file.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses:

- [OpenMcdf](third-party-licenses/OpenMcdf) (MPL-2.0)

## Contributing

- Report bugs and request features through
  [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.WordPerfect/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK. This plugin builds entirely from the published
  `SkyCD.SDK` NuGet package, so no SkyCD source checkout is required; restore needs read access to
  the SkyCD GitHub Packages feed.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Metadata.WordPerfect/SkyCD.Plugin.Metadata.WordPerfect.csproj -c Release`
  and
  `dotnet test tests/SkyCD.Plugin.Metadata.WordPerfect.Tests/SkyCD.Plugin.Metadata.WordPerfect.Tests.csproj -c Release`.