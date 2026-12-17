# EfMigrationsUI

> [!IMPORTANT]
> **EfMigrationsUI is now part of [DevToolsHub](https://github.com/archteck/DevToolsHub)**, as the *EF Core migrations* tool, and this repository is archived.
> The releases below still work, but new features and fixes only go to DevToolsHub. DevToolsHub reads your EfMigrationsUI settings the first time you open the tool.

Desktop app (Avalonia, .NET 11) to see, add, apply and script [Entity Framework Core migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/) without typing `dotnet ef ... --project ... --startup-project ... --context ...` over and over.

![Migrations of a DbContext, three applied and one pending](docs/images/main.png)

## What it does

- **Finds your DbContexts**: scans a folder of repositories for `.csproj` files (skipping `bin`, `obj`, `node_modules` and hidden folders) and reads, from the source files, each DbContext class and its migrations. Nothing is built for this, so the list is there at once. A context whose migrations live in another project (a separate migrations assembly) is shown under that project.
- **Picks the startup project**: the app in the same repository that references the context's project comes first. The choice, and the environment (`ASPNETCORE_ENVIRONMENT`/`DOTNET_ENVIRONMENT`), are remembered per project. It warns when the startup project doesn't reference `Microsoft.EntityFrameworkCore.Design`.
- **Check database** (F6): asks the database which migrations it has (`migrations list`) and marks each one *Applied* or *Pending*.
- **Update**: to the latest migration, to the selected one (which reverts later ones), or revert all (`database update 0`). It says what will be applied or reverted before it runs, then checks the database again.
- **Add migration** and **Remove last**: with name checks before running. Removing an applied migration reverts it in the database first (`--force`), after asking.
- **Migration code**: the Up and Down code of the selected migration, to read before you apply it.
- **SQL script**: from any migration to any other, idempotent or not; it starts from the last applied migration, so the default is the SQL of what's pending. Copy it or save it as a `.sql` file.
- **Model changes?**: tells you whether the model changed since the last migration (EF Core 8 and later).
- **Output**: every command runs `dotnet ef` and shows its output live, with errors in red and the exact command line, to copy into a terminal. *Cancel* (Esc) stops a running command.

![SQL script of the pending migrations](docs/images/script.png)

## dotnet-ef

The app runs the `dotnet ef` tool, the same one you would run in a terminal. If it isn't installed, the app offers to install it (`dotnet tool install --global dotnet-ef`), or to restore it when the repository's tool manifest (`.config/dotnet-tools.json`) lists it. *Tools > Update dotnet-ef* updates the global one.

`dotnet ef` builds the startup project and runs its startup code to create the DbContext, so the connection string is the one your app configures. To point it at another database, type a connection string in *Connection*: it is passed as `--connection`, shown as `***` in the output and the copied command, and never saved. Untick *Build first* to pass `--no-build` when the project is already built.

![A new migration and its code](docs/images/add.png)

## Install

Download the zip for your OS from [Releases](https://github.com/archteck/EfMigrationsUI/releases), unzip and run `EfMigrationsUI`. The builds are self-contained: no .NET runtime needed to run the app, but `dotnet ef` needs the .NET SDK your projects use. *Help > Check for updates* updates it in place.

## Build

```bash
git clone --recurse-submodules https://github.com/archteck/EfMigrationsUI.git
cd EfMigrationsUI
dotnet test
dotnet run --project src/EfMigrationsUI
```

- `src/EfMigrationsUI.Core`: everything that isn't UI (scanning, the `dotnet ef` command lines, reading their output, settings). It has no Avalonia reference, so it can move into another app.
- `src/EfMigrationsUI`: the Avalonia app.
- The updater and GitHub release code come from [AppKit](https://github.com/archteck/AppKit), a git submodule in `external/AppKit`.

## Release

Set `<Version>` in `src/EfMigrationsUI/EfMigrationsUI.csproj`, then push a `v*` tag (e.g. `v1.0.0`). The release workflow builds Windows, Linux and macOS zips and publishes them, even if one OS fails.

## License

MIT, see [LICENSE](LICENSE).
