using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace WPF_MVVM_Test.MVVM_View.Material
{
    /// <summary>
    /// 行索引转换器 - 用于显示DataGrid的行号
    /// </summary>
    public class RowIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DataGridRow row)
            {
                return (row.GetIndex() + 1).ToString();
            }
            return "1";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}