using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ProcessHuntCTF.Host
{
    public partial class AddParticipantDialog : Window
    {
        public string ParticipantName { get; private set; } = "";
        public string ComputerName { get; private set; } = Environment.MachineName;

        public AddParticipantDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Title = "Add Participant";
            Width = 400;
            Height = 280;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            Background = (Brush)FindResource("PrimaryDarkBrush");
            Foreground = (Brush)FindResource("TextPrimaryBrush");

            var stack = new StackPanel { Margin = new Thickness(20) };

            // Participant Name (optional)
            stack.Children.Add(new System.Windows.Controls.Label { Content = "PARTICIPANT NAME (OPTIONAL):", Margin = new Thickness(0, 0, 0, 4) });
            var nameBox = new System.Windows.Controls.TextBox { Name = "NameBox", Text = "", Margin = new Thickness(0, 0, 0, 16) };
            stack.Children.Add(nameBox);

            // Computer Identifier
            stack.Children.Add(new System.Windows.Controls.Label { Content = "COMPUTER IDENTIFIER:", Margin = new Thickness(0, 0, 0, 4) });
            var computerBox = new System.Windows.Controls.TextBox { Name = "ComputerBox", Text = ComputerName, Margin = new Thickness(0, 0, 0, 16) };
            stack.Children.Add(computerBox);

            // Info text
            var infoText = new TextBlock
            {
                Text = "A unique Participant ID will be generated automatically.\nName is optional for identification purposes only.",
                FontSize = 11,
                Foreground = (Brush)FindResource("TextMutedBrush"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 16)
            };
            stack.Children.Add(infoText);

            // Buttons
            var buttonPanel = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okBtn = new System.Windows.Controls.Button { Content = "ADD", Style = (Style)FindResource("SuccessButton"), Width = 100, Margin = new Thickness(0, 0, 8, 0) };
            okBtn.Click += (s, e) =>
            {
                ParticipantName = nameBox.Text.Trim();
                ComputerName = computerBox.Text.Trim();
                if (string.IsNullOrEmpty(ComputerName))
                    ComputerName = Environment.MachineName;
                DialogResult = true;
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