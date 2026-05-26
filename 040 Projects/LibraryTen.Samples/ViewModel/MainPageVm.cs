using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Custom.zBind.SampleApp
{
    public class MainPageVm : INotifyPropertyChanged
    {
        private long count = 10;
        public event PropertyChangedEventHandler? PropertyChanged;

        public MainPageVm()
        {
            var timer = Application.Current?.Dispatcher.CreateTimer();
            timer?.Interval = TimeSpan.FromMilliseconds(17);
            timer?.Tick += (s, e) => Application.Current?.Dispatcher.Dispatch(() =>
            this.Count++);
            timer?.Start();
        }

        public long Count
        {
            get => this.count;
            set
            {
                if (this.count != value)
                {
                    this.count = value;
                    this.OnPropertyChanged();
                }
            }
        }

        public void OnPropertyChanged([CallerMemberName] string? propertyName = default)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
