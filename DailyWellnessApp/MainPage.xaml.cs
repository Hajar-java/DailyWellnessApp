namespace DailyWellnessApp;

public partial class MainPage : ContentPage
{
    string selectedGender = "";

    public MainPage()
    {
        InitializeComponent();
    }

    void OnMaleTapped(object sender, EventArgs e)
    {
        selectedGender = "Male";
        MaleImage.Opacity = 1;
        FemaleImage.Opacity = 0.5;
    }

    void OnFemaleTapped(object sender, EventArgs e)
    {
        selectedGender = "Female";
        FemaleImage.Opacity = 1;
        MaleImage.Opacity = 0.5;
    }

    void OnSleepChanged(object sender, ValueChangedEventArgs e)
    {
        SleepLabel.Text = $"{e.NewValue:F1} h";
    }

    void OnStressChanged(object sender, ValueChangedEventArgs e)
    {
        StressLabel.Text = $"{e.NewValue:F0}";
    }

    void OnActivityChanged(object sender, ValueChangedEventArgs e)
    {
        ActivityLabel.Text = $"{e.NewValue:F0} min";
    }

    async void OnNextClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new ResultPage(
                selectedGender,
                SleepSlider.Value,
                StressSlider.Value,
                ActivitySlider.Value));
    }
}