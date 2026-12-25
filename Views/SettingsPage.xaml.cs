using Samostoyayka.ViewModels;

namespace Samostoyayka.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();

        // ViewModel приходит из DI и использует тот же DatabaseService, что и главный экран
        BindingContext = viewModel;
    }
}