using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using ProcessHuntCTF.Shared.Models;
using ProcessHuntCTF.Shared.Configuration;
using ProcessHuntCTF.Shared.Services;
using ProcessHuntCTF.Shared.Utilities;
using Newtonsoft.Json;
using WpfBrush = System.Windows.Media.Brush;
using WpfMessageBox = System.Windows.MessageBox;
using WpfSaveFileDialog = Microsoft.Win32.SaveFileDialog;
using WpfClipboard = System.Windows.Clipboard;

namespace ProcessHuntCTF.Host
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly CompetitionManager _competitionManager;
        private readonly PlayerConfig _playerConfig;
        private readonly HostConfig _hostConfig;
        private readonly string _baseDirectory;
        private readonly DispatcherTimer _uiTimer;
        private Competition? _currentCompetition;
        private bool _isDemoMode = false;

        public MainWindow()
        {
            InitializeComponent();
            
            _viewModel = (MainViewModel)DataContext;
            _baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            
            // Load configurations
            _hostConfig = LoadHostConfig();
            _playerConfig = LoadPlayerConfig();
            
            // Apply demo mode setting
            _playerConfig.EnableDemoMode = _isDemoMode;
            _playerConfig.DemoModeAccelerator = _hostConfig.DemoModeAccelerator;
            
            // Initialize competition manager
            _competitionManager = new CompetitionManager(_hostConfig, _baseDirectory);
            
            // UI update timer
            _uiTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();
            
            // Register converters in resources
            Resources["StatusToColorConverter"] = new StatusToColorConverter();
            Resources["BoolToCheckConverter"] = new BoolToCheckConverter();
            Resources["BoolToColorConverter"] = new BoolToColorConverter();
            
            UpdateUIState();
        }

        private HostConfig LoadHostConfig()
        {
            var configPath = Path.Combine(_baseDirectory, "HostConfig.json");
            if (File.Exists(configPath))
            {
                try
                {
                    var json = File.ReadAllText(configPath);
                    return JsonConvert.DeserializeObject<HostConfig>(json) ?? new HostConfig();
                }
                catch
                {
                    return new HostConfig();
                }
            }
            return new HostConfig();
        }

        private PlayerConfig LoadPlayerConfig()
        {
            var configPath = Path.Combine(_baseDirectory, "PlayerConfig.json");
            if (File.Exists(configPath))
            {
                try
                {
                    var json = File.ReadAllText(configPath);
                    return JsonConvert.DeserializeObject<PlayerConfig>(json) ?? new PlayerConfig();
                }
                catch
                {
                    return new PlayerConfig();
                }
            }
            return new PlayerConfig();
        }

        private void SaveHostConfig()
        {
            var configPath = Path.Combine(_baseDirectory, "HostConfig.json");
            var json = JsonConvert.SerializeObject(_hostConfig, Formatting.Indented);
            File.WriteAllText(configPath, json);
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            UpdateCompetitionTimer();
            UpdateParticipantDetails();
        }

        private void UpdateCompetitionTimer()
        {
            if (_currentCompetition?.StartedAt == null)
            {
                CompetitionTimerText.Text = "00:00:00";
                return;
            }

            var elapsed = DateTime.UtcNow - _currentCompetition.StartedAt.Value;
            var total = TimeSpan.FromMinutes(_currentCompetition.DurationMinutes);
            var remaining = total - elapsed;

            if (remaining <= TimeSpan.Zero)
            {
                CompetitionTimerText.Text = "00:00:00";
                CompetitionTimerText.Foreground = (WpfBrush)FindResource("AccentRedBrush");
            }
            else
            {
                CompetitionTimerText.Text = remaining.ToString(@"hh\:mm\:ss");
                CompetitionTimerText.Foreground = remaining.TotalMinutes <= 2 ? (WpfBrush)FindResource("AccentRedBrush") : (WpfBrush)FindResource("AccentGreenBrush");
            }
        }

        private void UpdateParticipantDetails()
        {
            if (_viewModel.SelectedParticipant != null)
            {
                _viewModel.SelectedParticipant.Refresh();
            }
        }

        private void UpdateUIState()
        {
            var hasCompetition = _currentCompetition != null;
            var hasParticipants = _currentCompetition?.Participants.Count > 0;
            var isRunning = _currentCompetition?.Status == CompetitionStatus.Running;
            var hasSelection = _viewModel.SelectedParticipant != null;

            GenerateParticipantBtn.IsEnabled = hasCompetition;
            GeneratePlayerPackageBtn.IsEnabled = hasCompetition && hasParticipants;
            StartChallengeBtn.IsEnabled = hasCompetition && hasParticipants && !isRunning;
            ResetChallengeBtn.IsEnabled = hasSelection && hasCompetition;
            EndChallengeBtn.IsEnabled = isRunning;
            ExportCsvBtn.IsEnabled = hasCompetition && hasParticipants;
            CleanupBtn.IsEnabled = hasCompetition;

            ParticipantCountText.Text = _currentCompetition?.Participants.Count.ToString() ?? "0";
            
            if (_currentCompetition != null)
            {
                var active = _currentCompetition.Participants.Count(p => p.Status == ParticipantStatus.Running);
                var completed = _currentCompetition.Participants.Count(p => p.Status == ParticipantStatus.Completed || p.Status == ParticipantStatus.Submitted);
                ActiveCountText.Text = $"Active: {active}";
                CompletedCountText.Text = $"Completed: {completed}";
                
                CompetitionStatusText.Text = _currentCompetition.Status.ToString().ToUpper();
                CompetitionStatusText.Foreground = _currentCompetition.Status switch
                {
                    CompetitionStatus.Created => (WpfBrush)FindResource("TextMutedBrush"),
                    CompetitionStatus.Running => (WpfBrush)FindResource("AccentGreenBrush"),
                    CompetitionStatus.Completed => (WpfBrush)FindResource("AccentBlueBrush"),
                    CompetitionStatus.Cancelled => (WpfBrush)FindResource("AccentRedBrush"),
                    _ => (WpfBrush)FindResource("TextSecondaryBrush")
                };
                }
                else
                {
                ActiveCountText.Text = "Active: 0";
                CompletedCountText.Text = "Completed: 0";
                CompetitionStatusText.Text = "NOT STARTED";
                CompetitionStatusText.Foreground = (WpfBrush)FindResource("AccentYellowBrush");
                }
        }

        // Event Handlers
        private void CreateCompetitionBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreateCompetitionDialog(_isDemoMode);
            if (dialog.ShowDialog() == true)
            {
                _currentCompetition = _competitionManager.CreateCompetition(
                    dialog.CompetitionName, 
                    dialog.DurationMinutes, 
                    dialog.IsDemoMode);
                
                _isDemoMode = dialog.IsDemoMode;
                _playerConfig.EnableDemoMode = _isDemoMode;
                _playerConfig.DemoModeAccelerator = _hostConfig.DemoModeAccelerator;
                DemoModeCheckBox.IsChecked = _isDemoMode;
                
                _viewModel.Participants.Clear();
                UpdateUIState();
                StatusText.Text = $"Competition created: {_currentCompetition.CompetitionId}";
            }
        }

        private void DemoModeCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            _isDemoMode = true;
            _playerConfig.EnableDemoMode = true;
            _playerConfig.DemoModeAccelerator = _hostConfig.DemoModeAccelerator;
            StatusText.Text = "DEMO MODE ENABLED - Accelerated timing active";
        }

        private void DemoModeCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            _isDemoMode = false;
            _playerConfig.EnableDemoMode = false;
            StatusText.Text = "Demo mode disabled";
        }

        private void GenerateParticipantBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            var dialog = new AddParticipantDialog();
            if (dialog.ShowDialog() == true)
            {
                var participant = _competitionManager.AddParticipant(dialog.ParticipantName, dialog.ComputerName);
                _viewModel.Participants.Add(new ParticipantViewModel(participant));
                UpdateUIState();
                StatusText.Text = $"Participant added: {participant.ParticipantId}";
            }
        }

        private void GeneratePlayerPackageBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            var dialog = new GeneratePackageDialog(_currentCompetition.Participants.Select(p => p.ParticipantId).ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    foreach (var participantId in dialog.SelectedParticipantIds)
                    {
                        var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
                        if (participant != null)
                        {
                            var challenge = _competitionManager.GenerateChallengeForParticipant(participantId, _playerConfig);
                            participant.Challenge = challenge;
                            participant.Status = ParticipantStatus.ChallengeGenerated;
                            
                            var vm = _viewModel.Participants.FirstOrDefault(v => v.ParticipantId == participantId);
                            vm?.Refresh();
                        }
                    }
                    
                    // Create player packages
                    var outputDir = dialog.OutputDirectory;
                    CreatePlayerPackages(outputDir, dialog.SelectedParticipantIds);
                    
                    UpdateUIState();
                    StatusText.Text = $"Player packages generated in: {outputDir}";
                    MessageBox.Show($"Player packages created successfully in:\n{outputDir}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating packages: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CreatePlayerPackages(string outputDir, List<string> participantIds)
        {
            var playerExePath = Path.Combine(_baseDirectory, "ProcessHunt.exe");
            var workerExePath = Path.Combine(_baseDirectory, "Worker.exe");
            
            if (!File.Exists(playerExePath) || !File.Exists(workerExePath))
            {
                throw new FileNotFoundException("Player or Worker executable not found. Build the project first.");
            }

            foreach (var participantId in participantIds)
            {
                var participant = _currentCompetition!.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
                if (participant?.Challenge == null) continue;

                var packageDir = Path.Combine(outputDir, $"ProcessHunt_Player_{participantId}");
                Directory.CreateDirectory(packageDir);

                // Copy player executable
                File.Copy(playerExePath, Path.Combine(packageDir, "ProcessHunt.exe"), true);

                // Copy worker executable (will be renamed by player)
                File.Copy(workerExePath, Path.Combine(packageDir, "Worker.exe"), true);

                // Copy PlayerConfig.json
                var configPath = Path.Combine(_baseDirectory, "PlayerConfig.json");
                if (File.Exists(configPath))
                {
                    File.Copy(configPath, Path.Combine(packageDir, "PlayerConfig.json"), true);
                }

                // Create challenge info file for the player
                var challengeInfo = new
                {
                    ParticipantId = participant.ParticipantId,
                    ChallengeId = participant.Challenge.ChallengeId,
                    ProcessName = participant.Challenge.ProcessName,
                    DurationMinutes = _currentCompetition.DurationMinutes,
                    IsDemoMode = _currentCompetition.IsDemoMode,
                    DemoAccelerator = _hostConfig.DemoModeAccelerator,
                    ClueSchedule = _playerConfig.ClueSchedule
                };

                var challengeJson = JsonConvert.SerializeObject(challengeInfo, Formatting.Indented);
                File.WriteAllText(Path.Combine(packageDir, "challenge.json"), challengeJson);

                // Create README for player
                var readme = $@"PROCESS HUNT CTF 2.0 - PLAYER PACKAGE
Participant: {participant.ParticipantId} ({participant.Name ?? "Unnamed"})
Challenge: {participant.Challenge.ChallengeId}

INSTRUCTIONS:
1. Run ProcessHunt.exe
2. Follow the on-screen instructions
3. Use Task Manager to find the suspicious process
4. Right-click the process → Open file location
5. Find the .dat file and decode the Base64 flag
6. Submit the flag to the presenter

DO NOT MODIFY ANY FILES IN THIS PACKAGE.
";
                File.WriteAllText(Path.Combine(packageDir, "README.txt"), readme);
            }
        }

        private void StartChallengeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            _competitionManager.StartCompetition();
            _currentCompetition.Status = CompetitionStatus.Running;
            _currentCompetition.StartedAt = DateTime.UtcNow;

            foreach (var participant in _currentCompetition.Participants)
            {
                if (participant.Challenge != null)
                {
                    participant.Status = ParticipantStatus.Running;
                    participant.StartedAt = DateTime.UtcNow;
                    var vm = _viewModel.Participants.FirstOrDefault(v => v.ParticipantId == participant.ParticipantId);
                    vm?.Refresh();
                }
            }

            UpdateUIState();
            StatusText.Text = "Competition started! Good luck participants!";
        }

        private void ResetChallengeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null || _viewModel.SelectedParticipant == null) return;

            var participantId = _viewModel.SelectedParticipant.ParticipantId;
            var result = MessageBox.Show(
                $"Reset challenge for participant {participantId}?\nThis will generate a new flag, process name, and challenge directory.",
                "Confirm Reset",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _competitionManager.ResetParticipantChallenge(participantId, _playerConfig);
                var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
                var vm = _viewModel.Participants.FirstOrDefault(v => v.ParticipantId == participantId);
                vm?.Refresh();
                UpdateUIState();
                StatusText.Text = $"Challenge reset for {participantId}";
            }
        }

        private void EndChallengeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            var result = MessageBox.Show(
                "End the competition? This will finalize rankings and prevent further submissions.",
                "Confirm End Competition",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _competitionManager.EndCompetition();
                _currentCompetition.Status = CompetitionStatus.Completed;
                _currentCompetition.EndedAt = DateTime.UtcNow;

                foreach (var vm in _viewModel.Participants)
                {
                    vm.Refresh();
                }

                UpdateUIState();
                StatusText.Text = "Competition ended. Results finalized.";
                MessageBox.Show("Competition ended. Scoreboard exported to CSV.", "Competition Ended", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExportCsvBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"ProcessHuntCTF_Results_{_currentCompetition.CompetitionId}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    _competitionManager.ExportScoreboard();
                    // Copy to user-selected location
                    var defaultPath = Path.Combine(_baseDirectory, _hostConfig.ScoreboardDirectory, $"Results_{_currentCompetition.CompetitionId}.csv");
                    if (File.Exists(defaultPath))
                    {
                        File.Copy(defaultPath, saveDialog.FileName, true);
                    }
                    StatusText.Text = $"Results exported to: {saveDialog.FileName}";
                    MessageBox.Show($"Results exported successfully to:\n{saveDialog.FileName}", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CleanupBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null) return;

            var result = MessageBox.Show(
                "Clean up all challenge files and stop worker processes?\nThis will remove all challenge directories and .dat files.",
                "Confirm Cleanup",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    foreach (var participant in _currentCompetition.Participants)
                    {
                        if (participant.Challenge != null)
                        {
                            var challengeManager = new ChallengeManager(_playerConfig);
                            challengeManager.CleanupChallenge(participant.Challenge);
                        }
                    }
                    StatusText.Text = "Cleanup completed.";
                    MessageBox.Show("All challenge files cleaned up successfully.", "Cleanup Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cleanup error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ParticipantsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateParticipantDetailView();
            UpdateUIState();
        }

        private void UpdateParticipantDetailView()
        {
            if (_viewModel.SelectedParticipant == null)
            {
                NoParticipantSelectedText.Visibility = Visibility.Visible;
                SelectedParticipantPanel.Visibility = Visibility.Collapsed;
                VerifyFlagBtn.IsEnabled = false;
                CopyChallengeDirBtn.IsEnabled = false;
                OpenChallengeDirBtn.IsEnabled = false;
                return;
            }

            var p = _viewModel.SelectedParticipant;
            var challenge = p.Challenge;

            NoParticipantSelectedText.Visibility = Visibility.Collapsed;
            SelectedParticipantPanel.Visibility = Visibility.Visible;
            VerifyFlagBtn.IsEnabled = true;
            CopyChallengeDirBtn.IsEnabled = challenge != null;
            OpenChallengeDirBtn.IsEnabled = challenge != null && Directory.Exists(challenge.ChallengeDirectory);

            DetailParticipantId.Text = p.ParticipantId;
            DetailName.Text = p.Name ?? "(unnamed)";
            DetailComputer.Text = p.ComputerIdentifier;

            if (challenge != null)
            {
                DetailChallengeId.Text = challenge.ChallengeId;
                DetailProcessName.Text = challenge.ProcessName;
                DetailDirectory.Text = challenge.ChallengeDirectory;
                DetailDatFile.Text = challenge.DatFileName;
                DetailFlag.Text = challenge.Flag;
                DetailEncodedFlag.Text = challenge.EncodedFlag;
            }
            else
            {
                DetailChallengeId.Text = "(none)";
                DetailProcessName.Text = "(none)";
                DetailDirectory.Text = "(none)";
                DetailDatFile.Text = "(none)";
                DetailFlag.Text = "(none)";
                DetailEncodedFlag.Text = "(none)";
            }

            DetailStarted.Text = p.StartedAt?.ToString("HH:mm:ss") ?? "(not started)";
            DetailSubmitted.Text = p.SubmittedAt?.ToString("HH:mm:ss") ?? "(not submitted)";

            if (p.StartedAt.HasValue)
            {
                var endTime = p.SubmittedAt ?? DateTime.UtcNow;
                var elapsed = endTime - p.StartedAt.Value;
                DetailElapsed.Text = elapsed.ToString(@"hh\:mm\:ss");
            }
            else
            {
                DetailElapsed.Text = "00:00:00";
            }

            // Load answer key from private storage
            var answerKey = _competitionManager.GetAnswerKey(p.ParticipantId);
            if (answerKey != null && answerKey.TryGetValue("Flag", out var flagObj))
            {
                DetailFlag.Text = flagObj?.ToString() ?? "(not found)";
            }
            if (answerKey != null && answerKey.TryGetValue("EncodedFlag", out var encodedObj))
            {
                DetailEncodedFlag.Text = encodedObj?.ToString() ?? "(not found)";
            }
        }

        private void FlagInputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                VerifyFlagBtn_Click(sender, e);
            }
        }

        private void VerifyFlagBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCompetition == null || _viewModel.SelectedParticipant == null) return;

            var submittedFlag = FlagInputBox.Text.Trim();
            if (string.IsNullOrEmpty(submittedFlag))
            {
                VerificationResultText.Text = "Please enter a flag.";
                VerificationResultText.Foreground = (Brush)FindResource("AccentYellowBrush");
                return;
            }

            var result = _competitionManager.VerifyFlag(_viewModel.SelectedParticipant.ParticipantId, submittedFlag);
            
            if (result.IsValid)
            {
                VerificationResultText.Text = $"✅ {result.VerificationMessage}";
                VerificationResultText.Foreground = (Brush)FindResource("AccentGreenBrush");
                
                _viewModel.SelectedParticipant.Refresh();
                UpdateParticipantDetailView();
                UpdateUIState();
            }
            else
            {
                VerificationResultText.Text = $"❌ {result.VerificationMessage}";
                VerificationResultText.Foreground = (Brush)FindResource("AccentRedBrush");
            }

            FlagInputBox.Clear();
        }

        private void CopyChallengeDirBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedParticipant?.Challenge != null)
            {
                Clipboard.SetText(_viewModel.SelectedParticipant.Challenge.ChallengeDirectory);
                StatusText.Text = "Challenge directory copied to clipboard";
            }
        }

        private void OpenChallengeDirBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedParticipant?.Challenge != null && Directory.Exists(_viewModel.SelectedParticipant.Challenge.ChallengeDirectory))
            {
                System.Diagnostics.Process.Start("explorer.exe", _viewModel.SelectedParticipant.Challenge.ChallengeDirectory);
            }
        }
    }
}