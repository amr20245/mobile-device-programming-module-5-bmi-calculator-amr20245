using Microsoft.Maui.Controls;
using System;

namespace BmiCalculator
{
    /// <summary>
    /// Page 2: Performs the BMI calculation from the supplied weight and
    /// height values and displays both the numeric BMI and a category.  A
    /// button allows the user to navigate to additional resources, and a
    /// second button returns to the previous page.
    /// </summary>
    public partial class BMIResultPage : ContentPage
    {
        private readonly double _weight;
        private readonly double _height;
        private readonly string _gender;
        private double _bmi;

        public BMIResultPage(double weight, double height, string gender)
        {
            InitializeComponent();
            _weight = weight;
            _height = height;
            _gender = gender;
            CalculateBMI();
        }

        /// <summary>
        /// Calculates the BMI based on weight in pounds and height in inches.
        /// The formula is (weight / (height²)) * 703.
        /// </summary>
        private void CalculateBMI()
        {
            if (_height > 0)
            {
                _bmi = _weight / (_height * _height) * 703.0;
            }
            else
            {
                _bmi = 0;
            }

            BMIValueLabel.Text = $"BMI: {_bmi:0.0}";
            ClassificationLabel.Text = $"Category: {GetClassification()}";
        }

        /// <summary>
        /// Returns a textual classification for the calculated BMI.
        /// </summary>
        private string GetClassification()
        {
            if (_bmi < 18.5)
                return "Underweight";
            else if (_bmi < 25)
                return "Normal";
            else if (_bmi < 30)
                return "Overweight";
            else
                return "Obese";
        }

        /// <summary>
        /// Navigate to the resources page when the user taps the "Learn More" button.
        /// </summary>
        private async void OnLearnMoreClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ResourcesPage());
        }

        /// <summary>
        /// Return to the previous page when the user taps the "Go Back" button.
        /// </summary>
        private async void OnGoBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}