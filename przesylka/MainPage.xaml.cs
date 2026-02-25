namespace przesylka
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void CheckImage(object? sender, EventArgs e)
        {
            if(mail.IsChecked)
            {
                image.Source = "pocztowka.png";
                Price.Text = "Cena: 1 zl";
            } else if (lista.IsChecked)
            {
                image.Source = "list.png";
                Price.Text = "Cena: 1,50 zl";
            } else if (parcel.IsChecked)
            {
                image.Source = "paczka.png";
                Price.Text = "Cena: 10 zl";
            }
        }
        private void Confirm(object? sender, EventArgs e)
        {
            if(PostCode.Text.Length == 5)
            {
                Comunicate.Text = "Dane przesyłki zostały wprowadzone";
            } else if (PostCode.Text.Length == 0)
            {
                Comunicate.Text = "Nieprawidłowa liczba cyfr w kodzie pocztowym";
            }
        }
    }
}
