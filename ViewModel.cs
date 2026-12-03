using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace panel
{
    internal class ViewModel : ViewModelBase
    {
        private string _text;
        public string Text
        {
            get { return _text; }
            set
            {
             _text = value;
             OnPropertyChanged("Text");   
             OnPropertyChanged("TextWeight"); // Notify that TextWeight may have changed
             OnPropertyChanged("TextLength"); // Notify that DisplayText may have changed
            }
        }

        private bool _isBold;

        public bool IsBold
        {
            get { return _isBold; }
            set
            {
                _isBold = value;
                OnPropertyChanged("IsBold");
            }
        }

        public FontWeight TextWeight
        {
            get { return IsBold ? FontWeights.Bold : FontWeights.Normal; }
        }

        private bool _isUppercase;

        public bool IsUppercase
        {
            get { return _isUppercase; }
            set
            {
                _isUppercase = value;
                OnPropertyChanged("IsUppercase");
                OnPropertyChanged("DisplayText"); 
            }
        }

        public string DisplayText
        {
            get { return IsUppercase ? _text.ToUpper() : _text; }
        }

        private bool _isItalic;

        public bool IsItalic
        {
            get { return _isItalic; }
            set
            {
                _isItalic = value;
                OnPropertyChanged("IsItalic");
                OnPropertyChanged("TextStyle");
            }
        }

        public FontStyle TextStyle
        {
            get { return IsItalic ? FontStyles.Italic : FontStyles.Normal; }
        }

        private bool _isUnderlined;

        public bool IsUnderlined
        {
            get { return _isUnderlined; }
            set
            {
                _isUnderlined = value;
                OnPropertyChanged("IsUnderlined");
                OnPropertyChanged("TextDecoration");

            }
        }

        public TextDecorationCollection? TextDecoration
        {
            get { return IsUnderlined ? TextDecorations.Underline : null; }
        }

        private string _backgroundColor;

        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                _backgroundColor = value;
                OnPropertyChanged("BackgroundColor");
                
            }
        }

        private string _textColor;

        public string TextColor
        {
            get { return _textColor; }
            set
            {
                _textColor = value;
                OnPropertyChanged("TextColor");
            }
        }

        public int _fontSize;

        public int FontSize
        {
            get { return _fontSize; }
            set
            {
                _fontSize = value;
                OnPropertyChanged("FontSize");
            }
        }

        public int TextLength
        {
            get { return _text.Length== null ? 0 : _text.Length;}
        }
    }
}
