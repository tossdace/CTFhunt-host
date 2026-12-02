using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace ProcessHuntCTF.Host
{
    public partial class GeneratePackageDialog : Window
    {
        public List<string> SelectedParticipantIds { get; private set; } = new();
        public string OutputDirectory { get; private set; } = "";

        public GeneratePackageDialog(List<string> availableParticipantIds)
        {
            InitializeComponent(availableParticipantIds);
        }

        private void InitializeComponent(List<string> availableParticipantIds)
        {
            Title = "Generate Player Packages";
            Width = 500;
            Height = 450;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            Background = (Brush)FindResource("PrimaryDarkBrush");
            Foreground = (Brush)FindResource("TextPrimaryBrush");

            var stack = new StackPanel { Margin = new Thickness(20) };

            // Participant Selection
            stack.Children.Add(new System.Windows.Controls.Label { Content = "SELECT PARTICIPANTS:", Margin = new Thickness(0, 0, 0, 4) });
            
            var listBox = new System.Windows.Controls.ListBox 
            { 
                Name = "ParticipantListBox", 
                SelectionMode = System.Windows.Controls.SelectionMode.Multiple,
                Height = 200,
                Background = (Brush)FindResource("TertiaryDarkBrush"),
                Foreground = (Brush)FindResource("TextPrimaryBrush"),
                BorderBrush = (Brush)FindResource("BorderBrush"),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 16)
            };

            foreach (var id in availableParticipantIds)
            {
                var item = new System.Windows.Controls.CheckBox
                {
                    Content = id,
                    IsChecked = true,
                    Foreground = (Brush)FindResource("TextPrimaryBrush"),
                    FontFamily = (FontFamily)FindResource("MonoFont"),
                    FontSize = 12,
                    Margin = new Thickness(4, 2, 4, 2)
                };
                listBox.Items.Add(item);
            }

            stack.Children.Add(listBox);

            // Select All / None buttons
            var selectPanel = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 16) };
            var selectAllBtn = new System.Windows.Controls.Button { Content = "SELECT ALL", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 4, 12, 4), Margin = new Thickness(0, 0, 8, 0) };
            selectAllBtn.Click += (s, e) => 
            {
                foreach (var item in listBox.Items)
                {
                    if (item is System.Windows.Controls.CheckBox cb) cb.IsChecked = true;
                }
            };
            selectPanel.Children.Add(selectAllBtn);

            var selectNoneBtn = new System.Windows.Controls.Button { Content = "SELECT NONE", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 4, 12, 4) };
            selectNoneBtn.Click += (s, e) => 
            {
                foreach (var item in listBox.Items)
                {
                    if (item is System.Windows.Controls.CheckBox cb) cb.IsChecked = false;
                }
            };
            selectPanel.Children.Add(selectNoneBtn);
            stack.Children.Add(selectPanel);

            // Output Directory
            stack.Children.Add(new System.Windows.Controls.Label { Content = "OUTPUT DIRECTORY:", Margin = new Thickness(0, 0, 0, 4) });
            var dirPanel = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            var dirBox = new System.Windows.Controls.TextBox { Name = "DirBox", Width = 350, Margin = new Thickness(0, 0, 8, 0) };
            dirBox.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ProcessHuntCTF_Players");
            dirPanel.Children.Add(dirBox);

            var browseBtn = new System.Windows.Controls.Button { Content = "BROWSE", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(12, 4, 12, 4) };
            browseBtn.Click += (s, e) =>
            {
                // Use SaveFileDialog as a folder picker workaround
                var dialog = new SaveFileDialog
                {
                    Title = "Select output directory for player packages",
                    Filter = "Folder|*.thisisfolder",
                    FileName = "SelectFolder",
                    InitialDirectory = dirBox.Text,
                    CheckPathExists = true,
                    ValidateNames = false
                };
                if (dialog.ShowDialog() == true)
                {
                    dirBox.Text = Path.GetDirectoryName(dialog.FileName) ?? dirBox.Text;
                }
            };
            dirPanel.Children.Add(browseBtn);
            stack.Children.Add(dirPanel);

            // Buttons
            var buttonPanel = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
            var okBtn = new System.Windows.Controls.Button { Content = "GENERATE", Style = (Style)FindResource("SuccessButton"), Width = 120, Margin = new Thickness(0, 0, 8, 0) };
            okBtn.Click += (s, e) =>
            {
                SelectedParticipantIds.Clear();
                foreach (var item in listBox.Items)
                {
                    if (item is System.Windows.Controls.CheckBox cb && cb.IsChecked == true)
                    {
                        SelectedParticipantIds.Add(cb.Content.ToString()!);
                    }
                }

                if (SelectedParticipantIds.Count == 0)
                {
                    MessageBox.Show("Please select at least one participant.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                OutputDirectory = dirBox.Text.Trim();
                if (string.IsNullOrEmpty(OutputDirectory))
                {
                    MessageBox.Show("Please specify an output directory.", "Invalid Directory", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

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