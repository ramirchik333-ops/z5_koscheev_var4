using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace KreditCalc
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalculatorPage : ContentPage
    {
        public CalculatorPage()
        {
            InitializeComponent();
            sliderStavka.ValueChanged -= OnStavkaChanged;
            sliderStavka.Maximum = 30;
            sliderStavka.Minimum = 1;
            sliderStavka.Value = 5;
            sliderStavka.ValueChanged += OnStavkaChanged;
            pickerVid.SelectedIndex = 0;
        }

        private void OnStavkaChanged(object sender, ValueChangedEventArgs e)
        {
            double stavka = Math.Round(e.NewValue, 1);
            labelStavka.Text = "процентная ставка: " + stavka + "%";
        }

        private void OnVidChanged(object sender, EventArgs e)
        {
            frameResult.IsVisible = false;
            labelError.IsVisible = false;
        }

        private void OnRaschitat(object sender, EventArgs e)
        {
            frameResult.IsVisible = false;
            labelError.IsVisible = false;

            string summaTekst = entrySumma.Text;
            if (string.IsNullOrWhiteSpace(summaTekst))
            {
                ShowError("введите сумму кредита.");
                return;
            }
            summaTekst = summaTekst.Replace(",", ".");

            double summa;
            if (!double.TryParse(summaTekst,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out summa) || summa <= 0)
            {
                ShowError("сумма должна быть положительным числом.");
                return;
            }

            if (summa > 100000000)
            {
                ShowError("сумма не может превышать 100 000 000.");
                return;
            }

            string srokTekst = entrySrok.Text;
            if (string.IsNullOrWhiteSpace(srokTekst))
            {
                ShowError("введите срок кредита.");
                return;
            }
            srokTekst = srokTekst.Replace(",", ".");

            int srok;
            if (!int.TryParse(srokTekst,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out srok) || srok <= 0)
            {
                ShowError("срок должен быть целым положительным числом.");
                return;
            }

            if (srok > 360)
            {
                ShowError("срок не может превышать 360 месяцев.");
                return;
            }

            if (pickerVid.SelectedIndex == -1)
            {
                ShowError("выберите вид платежа.");
                return;
            }

            double stavkaGod = Math.Round(sliderStavka.Value, 1);
            double stavkaMes = stavkaGod / 100.0 / 12.0;
            string vid = pickerVid.Items[pickerVid.SelectedIndex];

            if (vid == "аннуитетный")
            {
                double ezhemes;
                if (stavkaMes == 0)
                {
                    ezhemes = summa / srok;
                }
                else
                {
                    double koef = stavkaMes * Math.Pow(1 + stavkaMes, srok)
                                  / (Math.Pow(1 + stavkaMes, srok) - 1);
                    ezhemes = summa * koef;
                }

                double obshaya = ezhemes * srok;
                double pereplata = obshaya - summa;

                labelEzhemes.Text = "ежемесячный платёж: " + Math.Round(ezhemes, 2) + " руб.";
                labelEzhemes.IsVisible = true;
                labelObshaya.Text = "общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "переплата: " + Math.Round(pereplata, 2) + " руб.";
            }
            else if (vid == "дифференцированный")
            {
                double osnovnoy = summa / srok;
                double obshaya = 0;
                double ostatok = summa;

                for (int i = 0; i < srok; i++)
                {
                    double protsenty = ostatok * stavkaMes;
                    obshaya += osnovnoy + protsenty;
                    ostatok -= osnovnoy;
                }

                double pereplata = obshaya - summa;

                labelEzhemes.IsVisible = false;
                labelObshaya.Text = "общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "переплата: " + Math.Round(pereplata, 2) + " руб.";
            }
            else if (vid == "ипотека")
            {
                double ezhmesProtsenty = summa * stavkaMes;
                double obshaya = ezhmesProtsenty * srok + summa;
                double pereplata = obshaya - summa;

                labelEzhemes.Text = "ежемес. (проценты): " + Math.Round(ezhmesProtsenty, 2) + " руб.\n"
                                  + "последний платёж: " + Math.Round(ezhmesProtsenty + summa, 2) + " руб.";
                labelEzhemes.IsVisible = true;
                labelObshaya.Text = "общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "переплата: " + Math.Round(pereplata, 2) + " руб.";
            }

            frameResult.IsVisible = true;
        }

        private void ShowError(string tekst)
        {
            labelError.Text = tekst;
            labelError.IsVisible = true;
        }
        private async void OnStaticClicked(object sender, EventArgs e)
        {
            if (pickerVid.SelectedIndex == -1)
            {
                ShowError("выберите вид платежа.");
                return;
            }

            string vid = pickerVid.Items[pickerVid.SelectedIndex];
            double maxSlider = sliderStavka.Maximum;

            string opisanie = "";
            if (vid == "аннуитетный")
            {
                opisanie = "равные ежемесячные платежи на весь срок кредита.";
            }
            else if (vid == "дифференцированный")
            {
                opisanie = "уменьшающиеся платежи: основной долг равными частями + проценты на остаток.";
            }
            else if (vid == "ипотека")
            {
                opisanie = "оплата за жилье в котором вы живете";
            }

            ResultPage resultPage = new ResultPage(vid, opisanie, maxSlider);
            await Navigation.PushAsync(resultPage);
        }
    }
}