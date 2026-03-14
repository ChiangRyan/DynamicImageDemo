using System;
using System.ComponentModel;

namespace DynamicImageDemo
{
    public class ViewModel : INotifyPropertyChanged
    {

        // 輸出值
        private bool _screenminimized;
        private bool _palletstatus;
        private int _iOutValue;
        private double _fOutValue;
        private double _posX;
        private double _posY;
        private double _posZ;
        private double _posC;
        private double _translateX;
        private double _translateY;


        public event Action PosXChanged;
        public event Action PosZChanged;
        public event Action PosCChanged;
        public event Action PosYChanged;

        public bool Screenminimized
        {
            get => _screenminimized;
            set
            {
                if (_screenminimized != value)
                {
                    _screenminimized = value;
                    OnPropertyChanged(nameof(Screenminimized));
                }
            }
        }

        public bool Palletstatus
        {
            get => _palletstatus;
            set => SetProperty(ref _palletstatus, value);
        }
 

        public int IOutValue
        {
            get => _iOutValue;
            set => SetProperty(ref _iOutValue, value);
        }

       

        public double FOutValue
        {
            get => _fOutValue;
            set => SetProperty(ref _fOutValue, value);
        }

        public double PosX
        {
            get => _posX;
            set
            {
                if (SetProperty(ref _posX, value))
                {
                    PosXChanged?.Invoke(); // 通知 PosX 被更新
                }
            }
        }

        public double PosZ
        {
            get => _posZ;
            set
            {
                if (SetProperty(ref _posZ, value))
                {
                    PosZChanged?.Invoke(); // 通知 PosZ 被更新
                }
            }
        }

        public double PosC
        {
            get => _posC;
            set
            {
                if (SetProperty(ref _posC, value))
                {
                    PosCChanged?.Invoke(); // 通知 PosC 被更新   
                }
            }
        }

        public double PosY
        {
            get => _posY;
            set
            {
                if (SetProperty(ref _posY, value))
                {
                    PosYChanged?.Invoke(); // 通知 PosY 被更新
                }
            }
        }

        
        public double TranslateX
        {
            get => _translateX;
            set => SetProperty(ref _translateX, value);
        }

       
        public double TranslateY
        {
            get => _translateY; 
            set => SetProperty(ref _translateY, value);
        }


        // 實現 INotifyPropertyChanged 介面
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T storage, T value, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value)) return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
