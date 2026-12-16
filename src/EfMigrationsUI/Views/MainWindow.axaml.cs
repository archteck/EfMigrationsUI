using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using EfMigrationsUI.ViewModels;

namespace EfMigrationsUI.Views;

public partial class MainWindow : Window
{
    private bool _initialized;

    public MainWindow()
    {
        InitializeComponent();
    }

    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (_initialized || ViewModel is not { } vm)
        {
            return;
        }

        _initialized = true;
        vm.Confirm = ConfirmAsync;
        // Keep the newest output in view.
        vm.Log.CollectionChanged += (_, args) =>
        {
            if (args.Action == NotifyCollectionChangedAction.Add)
            {
                Dispatcher.UIThread.Post(() => LogScroller.ScrollToEnd(), DispatcherPriority.Background);
            }
        };
        await vm.InitializeAsync();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        ViewModel?.CancelRunning();
    }

    private async Task<bool> ConfirmAsync(string title, string message, string confirm) =>
        await ChoiceDialog.AskAsync(this, title, message, [confirm, "Cancel"], defaultIndex: 1, accentIndex: 0) == 0;

    private async void BrowseRoot_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not { } vm)
        {
            return;
        }

        var options = new FolderPickerOpenOptions { Title = "Pick the folder that holds your repositories", AllowMultiple = false };
        if (!string.IsNullOrWhiteSpace(vm.ProjectRoot) && Directory.Exists(vm.ProjectRoot))
        {
            options.SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(vm.ProjectRoot);
        }

        var folders = await StorageProvider.OpenFolderPickerAsync(options);
        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path)
        {
            vm.ProjectRoot = path;
            await vm.ScanCommand.ExecuteAsync(null);
        }
    }

    private async void OpenProjectFolder_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { OpenContext: { } item } vm && !await Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(item.Project.Directory)))
        {
            vm.StatusMessage = $"Couldn't open {item.Project.Directory}.";
        }
    }

    private async void OpenMigrationFile_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { MigrationCodePath: { } path } vm && !await Launcher.LaunchFileInfoAsync(new FileInfo(path)))
        {
            vm.StatusMessage = $"Couldn't open {path}.";
        }
    }

    private async void CopyCommand_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { LastCommand: { } command } vm)
        {
            await CopyAsync(command);
            vm.StatusMessage = "Copied the command. A connection string you typed shows as ***.";
        }
    }

    private async void CopyLog_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } vm)
        {
            await CopyAsync(vm.LogText());
            vm.StatusMessage = "Copied the output.";
        }
    }

    private async void CopyScript_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { HasScript: true } vm)
        {
            await CopyAsync(vm.ScriptText);
            vm.StatusMessage = "Copied the SQL script.";
        }
    }

    private async void SaveScript_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not { HasScript: true } vm)
        {
            return;
        }

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save the SQL script",
            SuggestedFileName = $"{vm.OpenContext?.Context.Name ?? "migrations"}.sql",
            DefaultExtension = "sql",
            FileTypeChoices = [new FilePickerFileType("SQL script") { Patterns = ["*.sql"] }, FilePickerFileTypes.All],
        });
        if (file?.TryGetLocalPath() is { } path)
        {
            await vm.SaveScriptAsync(path);
        }
    }

    private async Task CopyAsync(string text)
    {
        if (Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(text);
        }
    }

    private void Exit_OnClick(object? sender, RoutedEventArgs e) => Close();
}
