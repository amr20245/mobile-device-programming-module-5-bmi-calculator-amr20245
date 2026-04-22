using Microsoft.Maui.Controls;
using System;

namespace BmiCalculator
{
    /// <summary>
    /// The user input page (Page 1).  Allows the user to select weight, height
    /// and gender before calculating BMI.  Uses sliders for weight and height
    /// and tap gestures on images to select gender.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private double _weight = 90;
        private double _height = 50;
        private string _gender = string.Empty;

        public MainPage()
        {
            InitializeComponent();
            UpdateWeightLabel();
            UpdateHeightLabel();
        }

        /// <summary>
        /// Update the weight display label whenever the slider value changes.
        /// </summary>
        private void WeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            _weight = e.NewValue;
            UpdateWeightLabel();
        }

        /// <summary>
        /// Update the height display label whenever the slider value changes.
        /// </summary>
        private void HeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            _height = e.NewValue;
            UpdateHeightLabel();
        }

        private void UpdateWeightLabel()
        {
            WeightLabel.Text = $"Weight: {_weight:0} lbs";
        }

        private void UpdateHeightLabel()
        {
            HeightLabel.Text = $"Height: {_height:0} in";
        }

        /// <summary>
        /// Handle tapping on the male image.  Sets the gender and updates
        /// the border colours to visually indicate the selection.
        /// </summary>
        private void OnMaleTapped(object sender, TappedEventArgs e)
        {
            _gender = "Male";
            MaleFrame.BorderColor = Colors.Blue;
            FemaleFrame.BorderColor = Colors.Transparent;
        }

        /// <summary>
        /// Handle tapping on the female image.  Sets the gender and updates
        /// the border colours to visually indicate the selection.
        /// </summary>
        private void OnFemaleTapped(object sender, TappedEventArgs e)
        {
            _gender = "Female";
            FemaleFrame.BorderColor = Colors.HotPink;
            MaleFrame.BorderColor = Colors.Transparent;
        }

        /// <summary>
        /// When the user clicks the calculate button, navigate to the BMI
        /// results page.  The weight, height and gender values are passed
        /// via the constructor.
        /// </summary>
        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Navigate to the result page, passing the current values.
            await Navigation.PushAsync(new BMIResultPage(_weight, _height, _gender));
        }
    }
}