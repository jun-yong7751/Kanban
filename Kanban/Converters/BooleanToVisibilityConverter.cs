using System;
using System.Globalization; //CultureInfo때문
using System.Windows;
using System.Windows.Data; //IValueConvert 인터페이스 때문에 필요

namespace Kanban.Converters
{
    public class BooleanToVisibilityConverter : IValueConverter 
        //bool값을 wpf 화면에서 보이기/숨기기로 바꿔주는 변환기
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool visible = false;

            if (value is bool)
                visible = (bool)value;

            if (visible == true)
                return Visibility.Visible;

            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility)
            {
                Visibility visibility = (Visibility)value;
                return visibility == Visibility.Visible;
            }

            return false;
        }
    }
}