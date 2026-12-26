namespace VoiceCommander;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnOpenYouTubeClicked(object sender, EventArgs e)
    {
#if ANDROID
        var context = Android.App.Application.Context;
        var launchIntent = context.PackageManager?.GetLaunchIntentForPackage("com.google.android.youtube");

        if (launchIntent is not null)
        {
            launchIntent.AddFlags(Android.Content.ActivityFlags.NewTask);
            context.StartActivity(launchIntent);
            StatusLabel.Text = "Opening YouTube app...";
            return;
        }

        var webIntent = new Android.Content.Intent(
            Android.Content.Intent.ActionView,
            Android.Net.Uri.Parse("https://www.youtube.com"));
        webIntent.AddFlags(Android.Content.ActivityFlags.NewTask);
        context.StartActivity(webIntent);
        StatusLabel.Text = "Opening YouTube in browser...";
#endif
    }
}
