using ArchTeck.AppKit.Updater;

namespace EfMigrationsUIUpdater;

internal static class Program
{
    // args: <sourceUpdateDir> <targetAppDir> <mainExePath> [parentPid]
    public static int Main(string[] args) => UpdaterRunner.Run(args, "EfMigrationsUIUpdater");
}
