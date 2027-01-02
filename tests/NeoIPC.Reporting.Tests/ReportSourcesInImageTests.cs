using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using NUnit.Framework;

namespace NeoIPC.Reporting.Tests;

/// <summary>
/// What the reports in the image read beside their own sources. From two files a
/// report can tell the release it comes from: <c>VERSION</c> names the last one,
/// and <c>CHANGELOG.md</c> says whether anything has changed since. From
/// <c>common/list-names.&lt;language&gt;.yaml</c> it takes the names of the
/// antibiotics and the infectious agents in its language, and from a cascade of
/// files at the top of <c>reports/</c> the strings that it shares with the others.
/// </summary>
/// <remarks>
/// Runs the image <see cref="SmokeTestImage"/> resolves, as
/// <see cref="ImageFontTests"/> does.
/// </remarks>
[TestFixture]
[Category("Container")]
public class ReportSourcesInImageTests
{
    IContainer? _container;

    [OneTimeSetUp]
    public async Task StartContainer()
    {
        var imageTag = await SmokeTestImage.ResolveAsync();

        // Skip rather than fail when there is no Docker to talk to; see
        // NegativePathTests.StartContainer for why the try spans Build().
        try
        {
            _container = new ContainerBuilder(imageTag).Build();
            await _container.StartAsync();
        }
        catch (DockerUnavailableException ex)
        {
            Assert.Ignore($"Category=Container tests need a running Docker daemon. {ex.Message}");
        }
    }

    [OneTimeTearDown]
    public async Task StopContainer()
    {
        if (_container is not null) await _container.DisposeAsync();
    }

    async Task<string> Run(params string[] command)
    {
        var result = await _container!.ExecAsync(command);
        Assert.That(result.ExitCode, Is.Zero, result.Stderr);
        return result.Stdout;
    }

    Task<string> Read(string path) => Run("cat", path);

    [Test]
    public async Task TheReportsInTheImage_NameTheirRelease()
    {
        var version = (await Read("/toolkit/reports/VERSION")).Trim();
        var headings = (await Read("/toolkit/reports/CHANGELOG.md")).Split('\n')
            .Where(line => line.StartsWith("## ", StringComparison.Ordinal));

        Assert.That(headings, Has.Some.StartsWith($"## [{version}] - "),
            "the changelog describes the release that VERSION names");
    }

    // A report reads its strings through a cascade of files and stops where an
    // English one is missing. The reports' own function walks the cascade here,
    // so that a file it gains needs no list in this test to be looked for.
    [Test]
    public async Task TheReportsInTheImage_FindEveryFileThatTheirStringsComeFrom()
    {
        const string script = """
            for (file in Sys.glob('/toolkit/reports/*/content/_sR.yaml')) {
              setwd(dirname(dirname(file)))
              report <- basename(getwd())
              source('../common/helpers.R')
              strings <- function(locale) {
                localeObj <<- parse_locales(locale)[[1]]
                get_string_resources(localeObj)
              }
              english <- strings('en')
              cat(report, 'en', length(english), '\n')
              pattern <- paste0('^', report, '[.]([^.]+)[.]qmd$')
              for (language in sub(pattern, '\\1', list.files(pattern = pattern)))
                cat(report, language, if (identical(strings(language), english)) 'English' else 'translated', '\n')
            }
            """;
        // R's yaml reads a file in the encoding of the locale, which only a render sets.
        var read = (await Run("env", "LC_ALL=C.UTF-8", "Rscript", "--vanilla", "-e", script))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Assert.Multiple(() =>
        {
            Assert.That(read, Has.Some.StartsWith("Reference-Report en ").And.Some.StartsWith("Partner-Report en ")
                .And.Some.StartsWith("Validation-Report en "), "the reports that the service renders");
            Assert.That(read, Has.Some.EqualTo("Reference-Report de translated"));
            Assert.That(read, Has.None.EndsWith(" 0").And.None.EndsWith(" English"),
                "every report has strings, and other ones in each language that it has a source in");
        });
    }

    // The image's build writes the files, which the toolkit's repository does
    // not hold, and a report that finds none prints the English names and only
    // logs that it did.
    [Test]
    public async Task TheReportsInTheImage_FindTheListsNamesInEveryLanguageTheyAreTranslatedInto()
    {
        var translations = await Run("find", "/toolkit/reports", "-mindepth", "2", "-maxdepth", "2",
            "-name", "*-Report.*.qmd");
        var languages = translations.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(path => path.Split('.')[^2])
            .Distinct()
            .ToArray();
        Assert.That(languages, Does.Contain("de"), translations);

        foreach (var language in languages)
        {
            // R's yaml reads a file in the encoding of the locale, which only a render sets.
            var counts = await Run("env", "LC_ALL=C.UTF-8", "Rscript", "--vanilla", "-e",
                $"names <- yaml::read_yaml('/toolkit/reports/common/list-names.{language}.yaml'); "
                + "cat(length(names$antibiotics), length(names$infectious_agents))");

            Assert.That(counts.Split(' ').Select(int.Parse).ToArray(), Has.Length.EqualTo(2).And.All.Positive,
                $"the names of the antibiotics and of the infectious agents in '{language}'");
        }
    }
}
