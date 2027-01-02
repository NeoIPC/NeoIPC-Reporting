using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using NUnit.Framework;

namespace NeoIPC.Reporting.Tests;

/// <summary>
/// Quarto writes a PDF in every language that the image generates a locale for,
/// which are the languages the service can serve a report in.
/// </summary>
/// <remarks>
/// A language needs TeX packages of its own, and a missing one stops the render,
/// since tlmgr cannot install it at run time. The missing hyphenation patterns of
/// a language stop it as well, after LuaLaTeX has written the PDF, so the test
/// renders with Quarto rather than looking for files or running LuaLaTeX alone.
/// The document declares the archival standard that the reports declare, since
/// babel takes another way to a document's language then, which an error of its
/// own can end for one script alone.
/// Runs the image <see cref="SmokeTestImage"/> resolves, as
/// <see cref="ImageFontTests"/> does.
/// </remarks>
[TestFixture]
[Category("Container")]
public class PdfLanguagesInImageTests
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

    [Test]
    public async Task APdf_IsWrittenInEveryLanguageOfTheImagesLocales()
    {
        // `locale -a` names one as en_GB.utf8, and C, C.utf8, and POSIX beside them.
        var locales = await _container!.ExecAsync(["locale", "-a"]);
        var languages = locales.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Where(locale => locale.Contains('_', StringComparison.Ordinal))
            .Select(locale => locale.Split('_')[0])
            .Distinct()
            .ToArray();
        Assert.That(languages, Is.SupersetOf(new[] { "de", "en" }), locales.Stdout + locales.Stderr);

        var failures = new List<string>();
        foreach (var language in languages)
        {
            var render = await _container.ExecAsync(["sh", "-c",
                $"mkdir -p /tmp/languages && cd /tmp/languages && printf -- '---\\nlang: {language}\\npdf-standard: a-4\\n---\\n\\nText.\\n' > {language}.qmd"
                + $" && quarto render {language}.qmd --to pdf -M pdf-engine:lualatex && test -s {language}.pdf"]);
            if (render.ExitCode != 0)
                failures.Add($"{language}: {render.Stdout}{render.Stderr}");
        }

        TestContext.Out.WriteLine($"Languages tried: {string.Join(", ", languages)}");
        Assert.That(failures, Is.Empty);
    }
}
