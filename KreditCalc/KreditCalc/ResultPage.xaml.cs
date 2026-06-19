using System;
using Xamarin.Forms;

namespace KreditCalc
{
    public partial class ResultPage : ContentPage
    {
        public ResultPage(string vid, string opisanie, double maxSlider)
        {
            InitializeComponent();
            LabelVid.Text = "вид платежа: " + vid;
            LabelOpis.Text = opisanie;
            LabelSlider.Text = "макс. значение слайдера: " + maxSlider + "%";
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}