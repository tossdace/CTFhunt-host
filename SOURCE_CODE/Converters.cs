using System;
using System.Globalization;
using System.Windows.Data;
using ProcessHuntCTF.Shared.Models;

namespace ProcessHuntCTF.Host
{
    /// <summary>
    /// Converts participant status to a color.
    /// </summary>
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ParticipantStatus status)
            {
                return status switch
                {
                    ParticipantStatus.Registered => "#FF8B949E",      // Muted
                    ParticipantStatus.ChallengeGenerated => "#FFD29922", // Yellow
                    ParticipantStatus.ChallengeDeployed => "#FF58A6FF",  // Blue
                    ParticipantStatus.Running => "#FF3FB950",          // Green
                    ParticipantStatus.Submitted => "#FFD29922",        // Yellow
                    ParticipantStatus.Completed => "#FF58A6FF",        // Blue
                    ParticipantStatus.Disqualified => "#FFF85149",     // Red
                    _ => "#FF8B949E"
                };
            }
            return "#FF8B949E";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts boolean to checkmark/cross.
    /// </summary>
    public class BoolToCheckConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? "✓" : "✗";
            return "✗";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts boolean to color (green for true, red for false).
    /// </summary>
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? "#FF3FB950" : "#FFF85149";
            return "#FFF85149";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}