using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace MauiApp3
{
    public class ClockViewModel : INotifyPropertyChanged
    {
        private DateTime _currentTime;
        private DateTime _startTime;
        private double _timeMultiplier = 10.0;

        public ClockViewModel()
        {
            _startTime = DateTime.Now;
            CurrentTime = _startTime;
            StartTimer();
        }

        private void StartTimer()
        {
            if (Application.Current?.Dispatcher != null)
            {
                var timer = Application.Current.Dispatcher.CreateTimer();
                timer.Interval = TimeSpan.FromSeconds(0.2);
                timer.Tick += (s, e) => UpdateTime();
                timer.Start();
            }
        }

        private void UpdateTime()
        {
            var realTimePassed = DateTime.Now - _startTime;
            var acceleratedTimePassed = realTimePassed * _timeMultiplier;
            CurrentTime = _startTime + acceleratedTimePassed;
        }

        public DateTime CurrentTime
        {
            get => _currentTime;
            set
            {
                if (_currentTime != value)
                {
                    _currentTime = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HourAngle));
                    OnPropertyChanged(nameof(MinuteAngle));
                    OnPropertyChanged(nameof(SecondAngle));
                }
            }
        }


        public double HourAngle => (CurrentTime.Hour % 12) * 30 + CurrentTime.Minute * 0.5;
        public double MinuteAngle => CurrentTime.Minute * 6 + CurrentTime.Second * 0.1;
        public double SecondAngle => CurrentTime.Second * 6;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}