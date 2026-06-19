using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace KreditCalc
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CurrencyPage : ContentPage
    {
        public CurrencyPage()
        {
            InitializeComponent();
            datePicker.Date = System.DateTime.Today;
        }
    }
}