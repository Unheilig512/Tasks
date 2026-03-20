using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Pr5.ViewModels;

namespace Pr5.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<int> FontSizes { get; set; }
        private int _selectedFontSize;
        public int SelectedFontSize
        {
            get { return _selectedFontSize; }
            set
            {
                _selectedFontSize = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedFontSize)));
            }
        }
        public MainViewModel()
        {
            FontSizes = new ObservableCollection<int>()
            {8, 10, 12, 14, 16, 18, 24, 36};
        }

        private FontFamily _selectedFontFamily;
        public FontFamily SelectedFontFamily
        {
            get { return _selectedFontFamily; }
            set
            {
                if (_selectedFontFamily != value)
                {
                    _selectedFontFamily = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedFontFamily)));
                }
            }
        }


        public event PropertyChangedEventHandler PropertyChanged = delegate { };
    }

}