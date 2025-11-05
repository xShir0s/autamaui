using Windows.UI;

namespace auta
{
    public partial class MainPage : ContentPage
    {
        int cena_bazowa = 75000;
        int count = 0;
        int total_price = 75000;
        public MainPage()
        {
            InitializeComponent();
            Colorpicker.SelectedIndex = 2;
            Stal.IsChecked = true;
            
        }

        private void handleCheckbox(object? sender, EventArgs e)
        {
            if (Aluminium.IsChecked)
            {
                total_price = total_price+ 7000;
                Rims.IsVisible = true;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }
            else if(total_price > 75000)
            {
                total_price = total_price - 7000;
                Rims.IsVisible = false;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }

        }

        private void handleCheckboxClima(object? sender, EventArgs e)
        {
            if(ClimatronicCheckbox.IsChecked)
            {
                total_price = total_price + 8500;
                Climatronic.IsVisible = true;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }
            else
            {
                total_price = total_price - 8500;
                Climatronic.IsVisible = false;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }

        }
        private void handleCheckboxPark(object? sender, EventArgs e)
        {
            if (ParksensorsCheckbox.IsChecked)
            {
                total_price = total_price + 6500;
                Parksensor.IsVisible = true;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }
            else
            {
                total_price = total_price - 6500;
                Parksensor.IsVisible = false;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }

        }

        private void handleCheckboxNavi(object? sender, EventArgs e)
        {
            if (ClimatronicCheckbox.IsChecked)
            {
                total_price = total_price + 5000;
                Navigation.IsVisible = true;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }
            else
            {
                total_price = total_price - 5000;
                Navigation.IsVisible = false;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }

        }

        private void handlePicker(object? sender, EventArgs e)
        {
            

            Car.Source = (Colorpicker.SelectedItem + ".png");

            if (Colorpicker.SelectedIndex != 2)
            {
                total_price =+ total_price + 9000;
                Paint.IsVisible = true;
                Totalprice.Text = $"Cena Razem: {total_price}";
            }
            else if (Colorpicker.SelectedIndex == 2 && total_price > 75000) {
                total_price =+ total_price - 9000;
                Totalprice.Text = $"Cena Razem: {total_price}"; 
                Paint.IsVisible = false; 
            }

        }
    }
}
