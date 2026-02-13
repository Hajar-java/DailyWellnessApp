namespace DailyWellnessApp;

public partial class RecommendationPage : ContentPage
{
    public RecommendationPage(string status, string gender)
    {
        InitializeComponent();
        RecommendationLabel.Text = GetRecommendation(status, gender);
    }

    string GetRecommendation(string status, string gender)
    {
        if (status == "Excellent")
        {
            if (gender == "Male")
                return "Maintain routine. Add resistance training 2–3 times weekly. Ensure protein intake.";
            else
                return "Keep strong habits. Add yoga or pilates. Prioritize calcium and vitamin D.";
        }

        if (status == "Good")
        {
            if (gender == "Male")
                return "Sleep earlier. Add 15 min cardio. Stay hydrated.";
            else
                return "Balanced breakfast. Add 15 min walking. Focus on iron-rich foods.";
        }

        if (status == "Fair")
        {
            if (gender == "Male")
                return "Add 1 hour sleep. Reduce caffeine. Light mobility.";
            else
                return "Improve sleep consistency. Reduce screen time. Add meditation.";
        }

        if (gender == "Male")
            return "Rest today. Avoid heavy workouts. Hydrate and walk gently.";
        else
            return "Prioritize rest. Short nap. Gentle yoga only.";
    }

    async void OnBackToResults(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    async void OnBackToInputs(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}