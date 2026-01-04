namespace MihaiNarcisaIlaria_Lab7.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Info", "Ai apasat butonul din aplicatia Narcisei!", "OK");
        }
    }
}