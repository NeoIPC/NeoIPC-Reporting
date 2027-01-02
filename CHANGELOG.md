# Changelog

Notable changes to the NeoIPC reporting service and the container image it ships in.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the version lives in
[Directory.Build.props](Directory.Build.props). The release workflow reads the section matching the
released version out of this file and publishes it as the GitHub Release body. A pull-request job
fails while the version declared there is not described here, and on a tag push the section is
extracted before the image is built, so a version this file does not describe fails its release
with nothing published.

Report content is not authored here: the Quarto sources and the R package are pinned by
`pinned-sources.yml` and baked into the image at build time, so a change to a report appears in that
product's own changelog, and here only as the pin that carries it.

## [Unreleased]

## [0.7.0] - 2027-01-02

- The image bakes the reports at `reports-v0.5.0-alpha`, in place of `reports-v0.4.0-alpha`; neoipcr stays at
  `v0.0.0.9009`, so the stored reference datasets stay valid. All reports come in ten languages beside
  English, each with a notice that its translation is unofficial. What else the reports bring is in their own
  changelog.

### Added

- The service can render reports in Afrikaans, Dutch, French, Lithuanian, Swedish, and Ukrainian, beside
  English, Estonian, German, Greek, Italian, Spanish, and Turkish: the image carries each language's
  locale and the TeX packages that its PDFs need. A deployment offers a report in one of them once its
  `Reporting__RenderReadyLanguages` names the language and the report has a source in it.

## [0.6.0] - 2026-12-31

- The image bakes the reports at `reports-v0.4.0-alpha` and neoipcr at `v0.0.0.9009`, in place of
  `reports-v0.3.0-alpha` and `v0.0.0.9008`. What those carry is in their own changelogs. The Partner
  Report compares nothing with a reference dataset that an earlier neoipcr calculated, and its tables
  say so, so the stored reference datasets have to be calculated again with this neoipcr and uploaded
  after the service is updated.

### Added

- `GET` and `POST /partner-report` and `GET /reference-report` take two parameters for the table of
  surgical site infections per 100 procedures: `includeSsiRateTable`, whether the report shows it, which
  it does by default, and `includeSsiRateGroupsAndStrata`, whether the table adds the procedure groups
  and their infection-risk strata, which it does not by default.
- The same endpoints take `includeInfectiousAgentSpeciesTable`, whether the report shows the table of the
  infectious agents at every rank down to the species, which it does not by default. The reports' preset
  `full` switches it on.
- The image ships `THIRD_PARTY_NOTICES.md` beside the service, carrying the licence text of every
  package that the published output's dependency manifest lists; MIT asks the copyright and
  permission notice to accompany every copy of the software, and a published image is a copy. A unit
  test fails the build whose published output lists a package with no entry in that file, names a
  package that no longer ships, or gives one package two entries, and the same test holds the
  image's own build stage to copying the file into the image.
- The image carries the reports' `VERSION` and `CHANGELOG.md` beside them, in `/toolkit/reports`, so that a
  report can tell the release it comes from.

### Changed

- `GET /reference-report` prints for a birth-weight class or gestational-age range only the tables and
  figures that the reports' preset for such a group, `class-range-edition`, and their defaults show,
  whatever the request asks for. neoipcr leaves the tables that such a report does not print out of the
  group's dataset, all but the summary of the validation, and the report would stop at the first of them.
  A table or figure that the request switches off stays off. This holds for a stored dataset that lacks
  tables and for a live report with a birth-weight or gestational-age limit; earlier versions of neoipcr
  left no table out of a class's dataset, and for one of theirs the request decides as before.
- `GET /partner-report` against the reference dataset of a birth-weight class or gestational-age range
  also hands the report the overall reference dataset, from which it takes the network's design effects
  for the confidence intervals of figures that few infants carry. Among the stored datasets over all
  infants that record the same settings, the reporting period, the countries, and the sparse-data
  threshold among them, the service takes the one from the same import, or else the newest, and logs
  which; without one the report is made as before.
- An upload to `POST /admin/reference-data` records whether the dataset lacks tables, a digest of its
  settings, and the time of its import, by which the two changes above treat stored datasets. A dataset
  that was uploaded to an earlier version of this service records none of them: one of a birth-weight
  class or gestational-age range that lacks tables has to be deleted and uploaded again, and so has the
  overall dataset that belongs to it.
- The parameters endpoint of the Partner Report states `true` as the default of
  `includeAntibioticUtilisationTable` and `includeSecondaryBsiRateTable`, as the baked reports have it;
  both were `false`.
- The image runs Quarto 1.11.9 in place of 1.10.18; both bundle Pandoc 3.10. Three of the changes in
  [Quarto's changelog](https://github.com/quarto-dev/quarto-cli/blob/v1.11.9/news/changelog-1.11.md)
  bear on the reports. Quarto's LaTeX template defines `\komascript_documentmetadata_test:` when
  `pdf-standard` is set, without which KOMA-Script 3.49.3 aborts on `\DocumentMetadata` in its
  document classes ([quarto-cli issue 15143](https://github.com/quarto-dev/quarto-cli/issues/15143)):
  the reports use `scrartcl` with `pdf-standard: [a-4]`, which Quarto writes as `\DocumentMetadata`, so
  under Quarto 1.10.18 every PDF render would fail once the image's TeX Live snapshot, which carries
  KOMA-Script 3.49.2, moved past that release. In HTML, an external link that opens in a new tab, as
  the reports' `link-external-newwindow: true` makes every external link do, carries a description
  for screen readers, "(opens in a new tab)"
  ([quarto-cli pull request 9469](https://github.com/quarto-dev/quarto-cli/pull/9469)); Quarto
  has it in English only, so a report's other editions announce it in English unless the report
  supplies `link-external-newwindow-label` in their languages. A document's front matter no longer
  replaces what its project, its directories, and its `metadata-files` set for the same key before
  Pandoc runs: a single value in the front matter still wins, but lists are combined and maps merged
  ([quarto-cli issues 9864](https://github.com/quarto-dev/quarto-cli/issues/9864) and
  [11139](https://github.com/quarto-dev/quarto-cli/issues/11139)). No report's front matter sets a
  list or a map that another of these sources sets, so this changes no report.
- A failed Pandoc conversion is logged on the `.Pandoc` channel at `Error`. Quarto 1.11 logs
  Pandoc's error output as an ERROR record, followed by `Pandoc conversion failed (exit code N)`,
  where 1.10 left that output in the INFO records it streams while Pandoc runs and logged only a
  warning that rendering had failed
  ([quarto-cli pull request 14897](https://github.com/quarto-dev/quarto-cli/pull/14897)). It still
  streams those records, which repeat the error output cut at arbitrary points. Where they repeat it
  exactly, the service keeps them at `Trace`, so the failure is reported once; where they do not, as
  when Quarto's log leaves out a chunk, it logs them as before, so nothing is lost.
- The local development stack's database is PostgreSQL 18 with PostGIS 3.7, in place of PostgreSQL 14
  with PostGIS 3.5, whose community support has ended. `compose.yml` names the image itself, on a new
  volume, `postgres18`, mounted where the image keeps its cluster from PostgreSQL 18 on, and no longer
  reads `POSTGIS_VERSION` from `.env`. An existing stack therefore starts on an empty database and
  has to be seeded again; its previous volume, `neoipc-reporting_postgres`, stays until it is removed
  by hand (`docker volume rm`), since `docker compose down -v` removes only the volumes the file
  names.
- The workspace-mode image installs `r-cran-pkgload` in place of `r-cran-devtools`. Both places that
  read the editable `/neoipcr` in the image — the reports' loader, through `NEOIPCR_DEV_PATH`, and
  the validation-exception check — read it with `pkgload::load_all`, so the image carried `devtools`
  only as the owner of that call, while its dependencies pulled `testthat` and a development
  toolchain (`pkgdown`, `roxygen2`, `profvis`) into an image that merely loads a package. The check
  now pins `attach_testthat = FALSE` on its load, so that load never attaches `testthat` to the
  search path, whether or not the image carries it, as the renders pin it.

### Removed

- `sparseDataThreshold` is no longer a parameter of a Partner- or Reference-Report request: the two
  parameters endpoints no longer offer it, and a report rendered from a request that still sends it
  uses the threshold the report itself holds. The baked reports have dropped the parameter as well.

### Fixed

- A PDF renders in every language that the service knows a locale for: Estonian, German, Greek, Italian,
  Spanish, and Turkish beside English. The image had babel's packages for them without their hyphenation
  patterns, and for Greek without its font encoding, so each such render ended with an error. No
  deployment was affected that offers the reports in English alone, as `RenderReadyLanguages` does unless
  it is set.
- The image build stops, naming the package, when a TeX package the reports need, or one of its
  dependencies, is not installed. `tlmgr install` reports success when installing a package fails, as
  when its download breaks off, so such a build passed and its image rendered no PDF. The build first
  installs the packages a second time, after a pause of 30 seconds, where one is missing or where the
  archive did not give its list of them.

### Security

- Quarto 1.11.9 bundles Deno 2.9.8, which rejects certificates from the compromised eMudhra and
  emSign certificate authorities in the HTTPS requests Quarto's commands make
  ([quarto-cli issue 15152](https://github.com/quarto-dev/quarto-cli/issues/15152)).
- The service references YamlDotNet 18.1.2 in place of 18.1.0. That library computes the hash code
  of its sequence and mapping nodes with unbounded recursion, so parsing a tiny YAML document that
  carries a self-aliasing anchored sequence as a mapping key ends the process with an uncatchable
  `StackOverflowException` ([GHSA-r5w3-c3gf-w53h](https://github.com/advisories/GHSA-r5w3-c3gf-w53h),
  CVE-2026-142212). The service gives this library only the YAML files baked into the image from the
  pinned Surveillance-Toolkit checkout — the Validation Report's string resources — and never what a
  request carries, so nothing outside a deployment could reach the parser.

## [0.5.0] - 2026-10-09

- The image bakes the reports at `reports-v0.3.0-alpha` and neoipcr at `v0.0.0.9008`, in place of
  `reports-v0.2.0-alpha` and `v0.0.0.9007`. What those carry is in their own changelogs. They bring
  the Validation Report's account of the stored validation-exception file, with the appendix and the
  switch the two parameters below drive, and neoipcr's warning rules, whose findings no longer keep a
  patient out of the Partner and Reference Reports, and its new rule 62, whose findings do. Both can
  change those reports' counts, and the stored file's records for rule 54 need review, as neoipcr's
  `NEWS.md` sets out.

### Added

- `GET /validation-report` takes `applyValidationExceptions`, which renders the report without the
  stored validation-exception file when false, and `includeUnusedValidationExceptions`, which adds
  the report's appendix of the file's records for the departments in scope that match no record or
  exempt nothing. Both need the F_NEOIPC_ADMIN authority, judged by value, since the app sends every
  boolean on every request; a caller without it is refused with `insufficient-authority`. The report
  receives the day the stored file was uploaded (`validationExceptionFileUploadedAt`), which its
  header states, whether or not the file is applied.
- `GET /admin/dhis2-public-base-url` returns the address the reports' links to DHIS2 take
  (`publicBaseUrl`) and whether it is the configured `Reporting:Dhis2PublicBaseUrl` (`configured`),
  and the service logs that address when it starts. It reads the setting only then, so after a
  change both show whether the running container took the new value.

### Changed

- `PUT /admin/validation-exceptions` checks an upload with neoipcr's reader before it stores it, and
  refuses a file the reader refuses, such as one that is not UTF-8 text, or one whose records do not
  name their department (`DEPARTMENT_CODE`), with `invalid-validation-exceptions` and the reason; the
  stored file stays as it was. A check that fails in itself is a 500 and logged, never a refusal.
  The upload has a request timeout of two minutes.
- `GET /admin/validation-exceptions` reports a stored file whose metadata sidecar cannot be read, from
  the data file's size and the time it was last written, since the renders apply such a file all the
  same; it answered 404.

### Fixed

- A report request without a DHIS2 session cookie, or with an empty one, is refused with 401 and
  `missing-dhis2-session` before the request's other checks, rather than with an uncoded 500, or a
  403 for an empty cookie. Every 401 carries the challenge `WWW-Authenticate: Dhis2Session`, which
  RFC 9110 requires.
- An upload whose body fails mid-copy, as when the client aborts or the request times out, leaves no
  partial file behind, and two uploads stored at once can no longer pair one's file with the other's
  metadata.

## [0.4.0] - 2026-10-01

- The image bakes the reports at `reports-v0.2.0-alpha` and neoipcr at `v0.0.0.9007`, in place of
  `reports-v0.1.0-alpha` and `v0.0.0.9001`. What those carry is in their own changelogs. They bring
  the report parameters this release passes on, the Validation Report's `rules` and
  `dhis2PublicBaseUrl` and the Partner and Reference Reports' `includeValidationSummaryTable`, and
  the Partner and Reference Reports' figures in Noto Sans, which the fonts below make conform to
  PDF/A-4. neoipcr's reconciliation of stored values and its new validation rules can change those
  reports' rates and counts, as the reports' changelog sets out.

### Added

- `GET /validation-report` renders the Validation Report, which lists every record a NeoIPC
  validation rule flags, to HTML or PDF for the departments `departmentFilter` names (every department
  the DHIS2 session can see when it names none), applying the rules `rules` names (all when absent) and
  admitting test departments with `includeTestData`. It needs the F_NEOIPC_REPORT authority and applies
  the admin-uploaded validation-exception file when there is one. A rule id the report does not know is
  refused with `unknown-validation-rule`, and a request that accepts only JSON with
  `no-acceptable-output`, since the report has no data output.
- `GET /validation-report/rules?locale=` lists the rules the report applies, each with a one-sentence
  summary of what it checks, read from the report's own string resources in the requested language and
  in English where a summary is not translated; a locale the report does not serve is a 400. String
  resources the report could not render from, among them a summary the report's YAML reader takes for
  a null, a logical, or a number, whether unquoted or by its tag, are a 500 that names no server path.
  The list is stricter than the report by its own choice in two cases: a summary that is not a
  scalar is a 500 in any language, although the report reads a one-item sequence as its item, and
  blank text is a 500 in the English summary and shows the English one in a translation, where the
  report renders it as it stands.
  `GET /validation-report/locales` and `GET /validation-report/parameters` follow the other reports'.
  Which languages the report offers is governed by `RenderReadyLanguages`, as for the others.
- `--emit-schemas` writes `validation-report.json` beside the other two schemas, and the parameter
  generator carries an `integer[]` report parameter as `int[]`.
- `Reporting:Dhis2PublicBaseUrl` names the base URL at which the users' browsers reach DHIS2. The
  Validation Report's links from each patient to the Tracker Capture dashboard use it, since
  `Reporting:Dhis2BaseUrl` is usually an in-cluster address the browser cannot resolve; unset, the
  links use `Dhis2BaseUrl`. The service refuses to start on one that is not, as written,
  `http://` or `https://`, a host of dot-separated labels of ASCII letters, digits, `-`, and `_`, an
  optional port from 1 to 65535, and a path of ASCII letters, digits, `-`, `.`, `_`, `~`, and
  `%`-escapes: whitespace, credentials, an IPv6 literal, a query or fragment (an empty one included),
  a host outside ASCII rather than in its `xn--` form, and any character a Markdown link destination
  would rewrite or end on are all refused. No refusal repeats the value.
- `includeValidationSummaryTable` on `GET /partner-report`, `POST /partner-report`, and
  `GET /reference-report` switches the reports' data-validation summary table, the first section after
  the header, which they show when the parameter is absent.

### Changed

- **Upgrade note:** while `Reporting:Dhis2PublicBaseUrl` is unset, `Reporting:Dhis2BaseUrl`, without
  its query and fragment, is the base of the Validation Report's links to DHIS2, and the service
  refuses to start on one that does not have the shape the new setting is held to, with a message
  naming `Reporting:Dhis2PublicBaseUrl` as the setting to give. A deployment whose
  `Reporting:Dhis2BaseUrl` is an IPv6 literal, names a host outside ASCII, or has a context path with
  a character outside that allow-list, such as `;`, `,`, `+`, or `(`, must set
  `Reporting:Dhis2PublicBaseUrl` before upgrading, or the service does not start. Only the Validation
  Report writes these links, yet the refusal stops the whole service: it is deliberately at startup,
  so a deployment learns of the misconfiguration when it deploys rather than on the first Validation
  Report render.
- The image sets EB Garamond from the completed static OTFs of the EBGaramond12 repository, pinned to
  a commit and shipped with their SIL OFL licence, in place of Debian's `fonts-ebgaramond`, the
  unfinished original release whose bold face lacks the subscript digits, ≥, and −: the bold Q₁, Q₂,
  and Q₃ headers of the Partner and Reference Reports' tables rendered as boxes.
- The image installs every Noto Sans family as the Noto project's static OTFs in the Compact Font
  Format (CFF) flavour, Noto Sans in its four faces and the others in their regular face and, where
  they have one, their bold face, pinned to a commit and shipped with their SIL OFL licence. The Partner
  and Reference Reports draw their PDF figures with the Cairo device in Noto Sans, and Cairo embeds a
  TrueType font's glyphs outside WinAnsi as a CID-keyed font without the `CIDToGIDMap` entry PDF/A-4
  requires, while it embeds a CFF font as CFF. So fontconfig now serves these OTFs in place of the
  TrueType faces of `fonts-noto-core`, no longer offers DejaVu, and falls back from Noto Sans to Noto
  Sans Math and the two Symbols families, then to each script's own Noto Sans family, and to EB Garamond
  only for the few characters no Noto font carries; the image build fails if that stops holding. A
  figure in Nepali, Hebrew, Arabic, or any other script a Noto Sans family carries therefore conforms,
  with ≥ from Noto Sans Math. LuaLaTeX also prefers the OTFs, so the Validation Report's body text is now
  set in their newer Noto Sans build. A figure in a script that only other Noto families carry, such as
  Tibetan, still embeds a TrueType font, and Chinese, Japanese, and Korean have no font, so a figure
  draws them as boxes; such a script's font is added together with the language that needs it.
- The image no longer installs `fonts-noto-extra`, about 325 MiB of Noto weights, widths, and families
  that no report sets.
- A render copies its report's own directory into its private workdir instead of linking each file
  back to the report sources, so an HTML render can show an image kept in that directory: Quarto
  copies the images a document shows into its output and sets their timestamps, which it cannot do
  through a link to a file in the image's root-owned `/toolkit`, since the service does not own it.

### Fixed

- A render whose workdir could not be set up, such as one meeting a file it could not copy or link,
  left its `render_<random>/` directory behind under `Reporting:ReportsTempDir`; it now deletes it
  before the error leaves.

### Security

- A refused `Reporting:Dhis2BaseUrl` no longer repeats its value in the startup error, which reaches
  the host's log: every refusal wrote the value out, whether it was not a valid URL, used a scheme
  other than http or https, carried userinfo, or named a loopback or unspecified host, so a password
  in its userinfo, or a token in its query, reached the log with it.
- The warning logged when DHIS2 does not answer the session lookup in time names the
  `Reporting:Dhis2BaseUrl` address without its query, which could carry a token.

## [0.3.0] - 2026-09-07

### Added

- An MIT licence, with the notice shipped inside the image.

### Changed

- The image bakes the reports at `reports-v0.1.0-alpha` and neoipcr at `v0.0.0.9001`, in place of the
  first alpha of each. What that carries is in those products' own changelogs; the two that change
  this service's behaviour are the Reference Report's department filter, which now reaches the render,
  and the antibiotic-utilization table, whose exported name the reports call and which no earlier
  neoipcr release carried.
- Quarto 1.10.18 and the TeX Live packages the reports' archival-PDF (PDF/A) output requires; a
  KOMA-Script "tagging not supported" warning surfaces as an error on the LaTeX log channel rather
  than letting a document assert a conformance it lost.
- Each report mode — live fetch, stored reference dataset, uploaded partner dataset — accepts only
  the parameters it can honour, and refuses the rest under its own problem code instead of ignoring
  them. The reference report takes a `departmentFilter` parameter in place of the removed
  `hospitalFilter`, and the service passes it to the report, which the pin below carries, so the
  filter reaches the rendered output rather than being ignored. A failed output negotiation is a coded `406`
  rather than a bodiless `415`, and a request whose dataset is stored or uploaded, but which accepts
  no rendered output, is refused before any stored dataset is looked up.
- The default `Reporting:Dhis2BaseUrl` is `http://dhis2-backend:8080`, the DHIS2 service's name in
  this repository's own compose file; a deployment that sets nothing follows it.
- R and the `r-cran-*` packages track the current CRAN release again; the stopgap `r-base-core` pin
  is gone.
- Dependencies moved to current releases, among them Roslyn 5.9.0 for the source generator,
  AngleSharp 1.8.0, Testcontainers 4.15, `Microsoft.AspNetCore.OpenApi` 10.0.11 and the
  `alpine/git` image that clones the report sources, 2.54.0.
- The image builds on the .NET SDK 10.0.400 and runs on ASP.NET Core 10.0.11. The generator's
  Roslyn can be no newer than the compiler in the SDK image, so the two move together.
- TinyTeX 2026.09, its packages installed from the TeX Live snapshot of 2026-08-31, the earliest
  day whose `texlive-scripts` revision matches the bundle's.

### Fixed

- A DHIS2 that did not answer within the session client's timeout crashed the request with a
  `500`; the session now fails authentication, so the request is refused with the `401` or `403`
  an invalid session gets, and the log names the likely cause.
- The assembly inside the image reported `1.0.0` whatever tag the image carried; it now reports the
  service's version, which the release workflow verifies against the tag.
- The documented local development stack crash-looped: its compose overlay selected the Development
  settings, which point the report sources at a checkout that does not exist inside the image.
- `--emit-schemas` wrote CRLF on Windows and LF elsewhere, so the schema snapshots diffed for drift
  changed with whichever platform wrote them last.

### Security

- `Microsoft.OpenApi` resolves to 2.7.5 or later, clearing GHSA-v5pm-xwqc-g5wc (stack overflow on
  a circular schema reference). `Microsoft.AspNetCore.OpenApi` 10.0.11 requires that floor itself,
  so the service no longer carries a direct reference to hold it.
- Testcontainers 4.15 brings SSH.NET 2026.0.0, clearing GHSA-q939-rpr3-3284 (arbitrary file write
  through a recursive SCP download) from the test project; the image never contained it.

## [0.2.0] - 2026-07-06

### Added

- Render-engine failures are recovered to per-source log channels at their true severity: LaTeX
  errors from Quarto's error block, R errors from knitr's output, so a failed render can be filtered
  by engine and severity instead of read out of the render's progress output.
- Stable error codes on `problem+json` responses.
- Release verification in CI: the unit and generator tests run before the image is built, a version
  regression within a release line is rejected, a moved tag is rejected, and a GitHub Release
  documents each tagged image.

### Changed

- Immutable upstream pins for the report sources and the R package — `reports-v0.0.1-alpha` and
  neoipcr `v0.0.0.9000` in this release — so a published image records exactly which versions of
  each it was built from and a rebuild bakes the same report and package sources. The release
  workflow verifies the pinned versions exist and that the pinned R package is the one the pinned
  reports were tested against.
- Report languages are gated to a render-ready allowlist; a byte-identical reference-data upload is
  rejected with `409`; unit codes are required only for online partner reports; the
  locale-independent JSON output is served without a locale; `q=0` in content negotiation is
  honoured throughout; render working directories are retained by a `RenderWorkdirRetention`
  setting; storage lives on an application-owned volume.

### Fixed

- A cancelled render terminates the whole `quarto` → `Rscript`/`lualatex`/`pandoc` process tree
  instead of orphaning it, so repeated timeouts no longer accumulate detached processes.
- `confidenceIntervals=all|rate|none` was rejected with `400`, because the parameter was bound
  case-sensitively as an enum whose names are capitalized; it now accepts the lowercase tokens the
  app sends.

[Unreleased]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.7.0...HEAD
[0.7.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.6.0...v0.7.0
[0.6.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/NeoIPC/NeoIPC-Reporting/compare/v0.1.4...v0.2.0
