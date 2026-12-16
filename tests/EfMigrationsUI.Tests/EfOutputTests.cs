using EfMigrationsUI.Core.Models;
using EfMigrationsUI.Core.Services;

namespace EfMigrationsUI.Tests;

public class EfOutputTests
{
    // What dotnet ef 10 writes for `migrations list --json --prefix-output`.
    private static readonly string[] ListOutput =
    [
        "info:    Build started...",
        "info:    Build succeeded.",
        "data:    [",
        "data:      {",
        "data:        \"id\": \"20250101120000_InitialCreate\",",
        "data:        \"name\": \"InitialCreate\",",
        "data:        \"safeName\": \"InitialCreate\",",
        "data:        \"applied\": true",
        "data:      },",
        "data:      {",
        "data:        \"id\": \"20250203093000_AddBookIsbn\",",
        "data:        \"name\": \"AddBookIsbn\",",
        "data:        \"safeName\": \"AddBookIsbn\",",
        "data:        \"applied\": false",
        "data:      },",
        "data:      {",
        "data:        \"id\": \"20250301000000_Third\",",
        "data:        \"name\": \"Third\",",
        "data:        \"safeName\": \"Third\",",
        "data:        \"applied\": null",
        "data:      }",
        "data:    ]",
    ];

    [Theory]
    [InlineData("info:    Build started...", OutputLevel.Info, "Build started...")]
    [InlineData("warn:    No migrations were found.", OutputLevel.Warning, "No migrations were found.")]
    [InlineData("error:   Build failed.", OutputLevel.Error, "Build failed.")]
    [InlineData("verbose: Using project 'x'.", OutputLevel.Verbose, "Using project 'x'.")]
    [InlineData("data:        \"id\": 1", OutputLevel.Data, "    \"id\": 1")]
    [InlineData("      Executed DbCommand (0ms)", OutputLevel.Info, "      Executed DbCommand (0ms)")]
    public void Classifies_prefixed_lines(string line, OutputLevel level, string text)
    {
        var parsed = EfOutput.ParseLine(line, fromStandardError: false);
        Assert.Equal(level, parsed.Level);
        Assert.Equal(text, parsed.Text);
    }

    [Fact]
    public void Unprefixed_standard_error_is_an_error() =>
        Assert.Equal(OutputLevel.Error, EfOutput.ParseLine("Could not execute because...", fromStandardError: true).Level);

    [Fact]
    public void Parses_the_migration_list()
    {
        var lines = ListOutput.Select(l => EfOutput.ParseLine(l, false));

        var list = EfOutput.ParseMigrationList(lines);

        Assert.NotNull(list);
        Assert.Equal(
            [
                new MigrationStatus("20250101120000_InitialCreate", "InitialCreate", true),
                new MigrationStatus("20250203093000_AddBookIsbn", "AddBookIsbn", false),
                new MigrationStatus("20250301000000_Third", "Third", null),
            ],
            list);
    }

    [Fact]
    public void No_list_without_data_lines() =>
        Assert.Null(EfOutput.ParseMigrationList([new OutputLine(OutputLevel.Error, "Build failed.")]));

    [Fact]
    public void Reads_the_tool_version()
    {
        OutputLine[] lines =
        [
            new(OutputLevel.Info, ""),
            new(OutputLevel.Info, "Entity Framework Core .NET Command-line Tools"),
            new(OutputLevel.Info, "10.0.1"),
        ];
        Assert.Equal("10.0.1", EfOutput.ParseToolVersion(lines));
        Assert.Null(EfOutput.ParseToolVersion([new OutputLine(OutputLevel.Info, "Could not execute because the specified command or file was not found.")]));
    }
}
