using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuanLyThietBi
{
    public class Device : INotifyPropertyChanged
    {
        private string _deviceId;
        private string _deviceName;
        private string _category;
        private decimal _price;
        private int _quantity;

        public string DeviceId
        {
            get { return _deviceId; }
            set { _deviceId = value; OnPropertyChanged(); }
        }

        public string DeviceName
        {
            get { return _deviceName; }
            set { _deviceName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get { return _category; }
            set { _category = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get { return _price; }
            set { _price = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}