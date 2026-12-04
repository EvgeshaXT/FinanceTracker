using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FinanceTracker.ViewModels;

public partial class AboutDialogViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Version { get; set; } = "1.1 - special edition";

    [ObservableProperty]
    public partial string Author { get; set; } = "Ленский Е. С.";

    [ObservableProperty]
    public partial string Email { get; set; } = "evgeshaxt@gmail.com";

    [ObservableProperty]
    public partial string GitHub { get; set; } = "https://github.com/EvgeshaXT/FinanceTracker";

    public Uri GitHubUri => new(GitHub);
}