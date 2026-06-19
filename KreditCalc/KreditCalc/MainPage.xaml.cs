using Xamarin.Forms;

namespace KreditCalc
{
    public partial class MainPage : TabbedPage
    {
        public MainPage(string lastName)
        {
            InitializeComponent();
            Title = "привет, путешественник " + lastName + "!";
        }

    }
}