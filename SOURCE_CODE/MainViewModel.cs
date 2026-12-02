using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ProcessHuntCTF.Shared.Models;

namespace ProcessHuntCTF.Host
{
    /// <summary>
    /// View model for the main window.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<ParticipantViewModel> _participants = new();
        private ParticipantViewModel? _selectedParticipant;

        public ObservableCollection<ParticipantViewModel> Participants
        {
            get => _participants;
            set
            {
                _participants = value;
                OnPropertyChanged();
            }
        }

        public ParticipantViewModel? SelectedParticipant
        {
            get => _selectedParticipant;
            set
            {
                _selectedParticipant = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Wrapper for Participant to add UI-specific properties.
    /// </summary>
    public class ParticipantViewModel : INotifyPropertyChanged
    {
        private readonly Participant _participant;

        public ParticipantViewModel(Participant participant)
        {
            _participant = participant;
        }

        public Participant Model => _participant;

        public string ParticipantId => _participant.ParticipantId;
        public string? Name => _participant.Name;
        public string ComputerIdentifier => _participant.ComputerIdentifier;
        public ParticipantStatus Status => _participant.Status;
        public DateTime? StartedAt => _participant.StartedAt;
        public DateTime? SubmittedAt => _participant.SubmittedAt;
        public int Rank => _participant.Rank;
        public bool IsWinner => _participant.IsWinner;
        public bool HasValidSubmission => _participant.IsWinner || (!string.IsNullOrEmpty(_participant.SubmittedFlag) && _participant.Challenge?.Flag == _participant.SubmittedFlag);

        public ChallengeInstance? Challenge => _participant.Challenge;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Refresh()
        {
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(StartedAt));
            OnPropertyChanged(nameof(SubmittedAt));
            OnPropertyChanged(nameof(Rank));
            OnPropertyChanged(nameof(IsWinner));
            OnPropertyChanged(nameof(HasValidSubmission));
            OnPropertyChanged(nameof(Challenge));
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}