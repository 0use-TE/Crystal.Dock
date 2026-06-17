using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace Crystal.Dock.Android
{
    [Activity(
        Label = "Crystal.Dock.Android",
        Theme = "@style/MyTheme.NoActionBar",
        Icon = "@drawable/icon",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
    public class MainActivity : AvaloniaMainActivity
    {
    }
}
