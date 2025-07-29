using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using WPF_MVVM_Test.MVVM_ViewModel.Plan;

namespace WPF_MVVM_Test.MVVM_View.Dialog
{
    /// <summary>
    /// EditProductPlanDialog.xaml 的交互逻辑
    /// </summary>
    public partial class EditProductPlanDialog : Window
    {
        public EditProductPlanDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 取消按钮点击事件
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    /// <summary>
    /// 编辑模式到保存按钮文本转换器
    /// </summary>
    public class EditModeToSaveTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isEditMode)
            {
                return isEditMode ? "更新" : "保存";
            }
            return "保存";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 