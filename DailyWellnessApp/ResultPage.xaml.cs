namespace DailyWellnessApp;

public partial class ResultPage : ContentPage
{
    string gender;
    string status;
    double score;

    public ResultPage(string gender, double sleep, double stress, double activity)
    {
        InitializeComponent();

        this.gender = gender;

        score = (sleep * 8) - (stress * 5) + (activity * 0.5);

        if (score > 100) score = 100;
        if (score < 0) score = 0;

        if (score >= 80) status = "Excellent";
        else if (score >= 60) status = "Good";
        else if (score >= 40) status = "Fair";
        else status = "Poor";

        ScoreLabel.Text = score.ToString("F0");
        StatusLabel.Text = status;
    }

    async void OnRecommendationsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RecommendationPage(status, gender));
    }

    async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}