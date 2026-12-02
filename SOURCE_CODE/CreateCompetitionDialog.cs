using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ProcessHuntCTF.Host
{
    public partial class CreateCompetitionDialog : Window
    {
        public string CompetitionName { get; private set; } = "PROCESS HUNT CTF 2.0";
        public int DurationMinutes { get; private set; } = 15;
        public bool IsDemoMode { get; private set; } = false;

        private System.Windows.Controls.CheckBox? _demoModeCheckBox;

        public CreateCompetitionDialog(bool currentDemoMode)
        {
            InitializeComponent();
            IsDemoMode = currentDemoMode;
            _demoModeCheckBox.IsChecked = currentDemoMode;
        }

        private void InitializeComponent()
        {
            Title = "Create New Competition";
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            Background = (Brush)FindResource("PrimaryDarkBrush");
            Foreground = (Brush)FindResource("TextPrimaryBrush");

            var stack = new StackPanel { Margin = new Thickness(20) };

            // Competition Name
            stack.Children.Add(new System.Windows.Controls.Label { Content = "COMPETITION NAME:", Margin = new Thickness(0, 0, 0, 4) });
            var nameBox = new System.Windows.Controls.TextBox { Name = "NameBox", Text = CompetitionName, Margin = new Thickness(0, 0, 0, 16) };
            stack.Children.Add(nameBox);

            // Duration
            stack.Children.Add(new System.Windows.Controls.Label { Content = "DURATION (MINUTES):", Margin = new Thickness(0, 0, 0, 4) });
            var durationBox = new System.Windows.Controls.TextBox { Name = "DurationBox", Text = DurationMinutes.ToString(), Margin = new Thickness(0, 0, 0, 16) };
            stack.Children.Add(durationBox);

            // Demo Mode
            _demoModeCheckBox = new System.Windows.Controls.CheckBox 
            { 
                Name = "DemoModeCheckBox",
                Content = "DEMO MODE (Accelerated timing for testing)",
                IsChecked = IsDemoMode,
                FontWeight = FontWeights.Bold,
                Foreground = (Brush)FindResource("AccentYellowBrush"),
                Margin = new Thickness(0, 0, 0, 16)
            };
            stack.Children.Add(_demoModeCheckBox);

            // Buttons
            var buttonPanel = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okBtn = new System.Windows.Controls.Button { Content = "CREATE", Style = (Style)FindResource("SuccessButton"), Width = 100, Margin = new Thickness(0, 0, 8, 0) };
            okBtn.Click += (s, e) =>
            {
                if (int.TryParse(durationBox.Text, out var duration) && duration > 0)
                {
                    CompetitionName = nameBox.Text.Trim();
                    DurationMinutes = duration;
                    IsDemoMode = _demoModeCheckBox.IsChecked == true;
                    DialogResult = true;
                }
                else
                {
                    MessageBox.Show("Please enter a valid duration.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            };
            buttonPanel.Children.Add(okBtn);

            var cancelBtn = new System.Windows.Controls.Button { Content = "CANCEL", Style = (Style)FindResource("SecondaryButton"), Width = 100 };
            cancelBtn.Click += (s, e) => DialogResult = false;
            buttonPanel.Children.Add(cancelBtn);

            stack.Children.Add(buttonPanel);

            // Credit line
            var creditText = new TextBlock
            {
                Text = "made by tossdace",
                Style = (Style)FindResource("MonoText"),
                FontSize = 10,
                Foreground = (Brush)FindResource("TextMutedBrush"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 12, 0, 0)
            };
            stack.Children.Add(creditText);

            Content = stack;
        }
    }
}