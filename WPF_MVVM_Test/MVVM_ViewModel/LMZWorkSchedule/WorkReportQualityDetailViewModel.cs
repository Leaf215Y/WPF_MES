using System;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model.LMZWorkSchedule;

namespace WPF_MVVM_Test.MVVM_ViewModel.LMZWorkSchedule
{
    /// <summary>
    /// 报工质检详情页面的ViewModel
    /// </summary>
    public class WorkReportQualityDetailViewModel : BaseViewModel
    {
        private WorkReportQualityItem? _currentItem;

        /// <summary>
        /// 页面导航事件 - 用于通知主窗口切换页面
        /// </summary>
        public static event Action<string>? RequestNavigateToPage;

        public WorkReportQualityDetailViewModel()
        {
            // 初始化命令
            BackCommand = CreateCommand(ExecuteBack);
            
            // 从MainWindowViewModel获取当前项目数据
            LoadCurrentItem();
        }
        
        /// <summary>
        /// 加载当前项目数据
        /// </summary>
        private void LoadCurrentItem()
        {
            if (WPF_MVVM_Test.MVVM_ViewModel.MainWindowViewModel.CurrentWorkReportQualityItem != null)
            {
                CurrentItem = WPF_MVVM_Test.MVVM_ViewModel.MainWindowViewModel.CurrentWorkReportQualityItem;
            }
        }
        
        /// <summary>
        /// 刷新当前项目数据（公共方法，供外部调用）
        /// </summary>
        public void RefreshCurrentItem()
        {
            LoadCurrentItem();
        }

        /// <summary>
        /// 当前显示的报工质检项目
        /// </summary>
        public WorkReportQualityItem? CurrentItem
        {
            get => _currentItem;
            set => SetProperty(ref _currentItem, value);
        }

        /// <summary>
        /// 返回命令
        /// </summary>
        public ICommand BackCommand { get; }

        /// <summary>
        /// 设置当前项目数据
        /// </summary>
        /// <param name="item">报工质检项目</param>
        public void SetCurrentItem(WorkReportQualityItem item)
        {
            CurrentItem = item;
        }

        /// <summary>
        /// 返回事件
        /// </summary>
        public event Action? BackRequested;

        /// <summary>
        /// 执行返回操作
        /// </summary>
        private void ExecuteBack()
        {
            // 触发页面导航事件，通知主窗口返回到列表页面
            RequestNavigateToPage?.Invoke("报工质检");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 清理资源
                CurrentItem = null;
            }
            base.Dispose(disposing);
        }
    }
}