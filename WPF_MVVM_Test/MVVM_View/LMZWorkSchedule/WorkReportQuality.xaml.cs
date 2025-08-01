using System.Windows.Controls;

namespace WPF_MVVM_Test.MVVM_View.LMZWorkSchedule
{
    /// <summary>
    /// 报工质检页面用户控件
    /// 用于显示和管理生产报工和质量检验相关功能
    /// 该控件属于LMZ工作计划模块的一部分
    /// </summary>
    public partial class WorkReportQuality : System.Windows.Controls.UserControl
    {
        /// <summary>
        /// 初始化报工质检用户控件
        /// 设置控件的初始状态和数据绑定
        /// </summary>
        public WorkReportQuality()
        {
            // 初始化XAML定义的UI组件
            InitializeComponent();
        }
    }
}