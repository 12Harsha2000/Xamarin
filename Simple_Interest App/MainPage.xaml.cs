using System;
using Xamarin.Forms;

namespace SimpleInterestApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            // Get input values
            if (double.TryParse(PrincipalEntry.Text, out double principal) &&
                double.TryParse(RateEntry.Text, out double rate) &&
                double.TryParse(TimeEntry.Text, out double time))
            {
                // Calculate simple interest
                double simpleInterest = (principal * rate * time) / 100;

                // Display the result
                ResultLabel.Text = $"Simple Interest: {simpleInterest:C}";
            }
            else
            {
                // Handle invalid input
                ResultLabel.Text = "Invalid input. Please enter valid numbers.";
            }
        }
    }
}







//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Xamarin.Forms;

//namespace Simple_Interest_App
//{
//    public partial class MainPage : ContentPage
//    {
//        public MainPage()
//        {
//            InitializeComponent();
//        }
//    }
//}
