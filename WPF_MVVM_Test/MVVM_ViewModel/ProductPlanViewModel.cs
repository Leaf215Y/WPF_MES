using ControlzEx.Standard;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model;
using WPF_MVVM_Test.Services;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    /// <summary>
    /// 生产计划ViewModel - 继承BaseViewModel，复用基础功能
    /// </summary>
    public class ProductPlanViewModel : BaseViewModel
    {
        #region 私有字段
        private readonly ProductPlanService _productPlanService;
        private string _message = string.Empty;
        private string _searchKeyword = string.Empty;
        private string _selectedDateType = string.Empty;
        private string _selectedProductName = string.Empty;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;
        private int _totalPages = 0;
        private bool _isLoading = false;
        #endregion

        #region 实时监控相关字段
        private System.Timers.Timer? _refreshTimer;
        private bool _isAutoRefreshEnabled = false;
        private int _autoRefreshInterval = 30; // 默认30秒刷新一次
        private DateTime _lastRefreshTime = DateTime.Now;
        #endregion

        #region 公共属性
        /// <summary>
        /// 生产计划列表
        /// </summary>
        public ObservableCollection<ProductplanModel> ProductPlans { get; }

        /// <summary>
        /// 状态消息
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string SearchKeyword
        {
            get => _searchKeyword;
            set => SetProperty(ref _searchKeyword, value);
        }

        /// <summary>
        /// 选中的日期类型
        /// </summary>
        public string SelectedDateType
        {
            get => _selectedDateType;
            set => SetProperty(ref _selectedDateType, value);
        }

        /// <summary>
        /// 选中的产品名称
        /// </summary>
        public string SelectedProductName
        {
            get => _selectedProductName;
            set => SetProperty(ref _selectedProductName, value);
        }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => SetProperty(ref _pageSize, value);
        }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount
        {
            get => _totalCount;
            set => SetProperty(ref _totalCount, value);
        }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages
        {
            get => _totalPages;
            set => SetProperty(ref _totalPages, value);
        }

        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// 分页信息显示文本
        /// </summary>
        public string PageInfo
        {
            get
            {
                if (TotalCount == 0)
                    return "暂无数据";
                
                var startIndex = (CurrentPage - 1) * PageSize + 1;
                var endIndex = Math.Min(CurrentPage * PageSize, TotalCount);
                
                return $"显示第 {startIndex}-{endIndex} 条记录，共 {TotalCount} 条";
            }
        }

        #region 分页相关属性
        /// <summary>
        /// 是否可以上一页
        /// </summary>
        public bool CanGoPreviousPage => CurrentPage > 1;

        /// <summary>
        /// 是否可以下一页
        /// </summary>
        public bool CanGoNextPage => CurrentPage < TotalPages;
        #endregion
        #endregion

        #region 筛选属性 - 匹配后端API参数
        private string _searchPlanNumber = string.Empty;
        private string _selectedUnit = string.Empty;
        private int? _selectedStatus = null;

        /// <summary>
        /// 计划编号搜索
        /// </summary>
        public string SearchPlanNumber
        {
            get => _searchPlanNumber;
            set => SetProperty(ref _searchPlanNumber, value);
        }

        /// <summary>
        /// 选中的单位
        /// </summary>
        public string SelectedUnit
        {
            get => _selectedUnit;
            set => SetProperty(ref _selectedUnit, value);
        }

        /// <summary>
        /// 选中的状态
        /// </summary>
        public int? SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }
        #endregion

        #region 实时监控属性
        /// <summary>
        /// 是否启用自动刷新
        /// </summary>
        public bool IsAutoRefreshEnabled
        {
            get => _isAutoRefreshEnabled;
            set
            {
                _isAutoRefreshEnabled = value;
                OnPropertyChanged();
                
                if (value)
                    StartAutoRefresh();
                else
                    StopAutoRefresh();
            }
        }

        /// <summary>
        /// 自动刷新间隔（秒）
        /// </summary>
        public int AutoRefreshInterval
        {
            get => _autoRefreshInterval;
            set
            {
                _autoRefreshInterval = Math.Max(5, value); // 最小5秒
                OnPropertyChanged();
                
                if (IsAutoRefreshEnabled)
                {
                    StopAutoRefresh();
                    StartAutoRefresh();
                }
            }
        }

        /// <summary>
        /// 最后刷新时间
        /// </summary>
        public DateTime LastRefreshTime
        {
            get => _lastRefreshTime;
            set
            {
                _lastRefreshTime = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LastRefreshTimeText));
            }
        }

        /// <summary>
        /// 最后刷新时间文本
        /// </summary>
        public string LastRefreshTimeText => $"最后更新: {LastRefreshTime:HH:mm:ss}";

        /// <summary>
        /// 自动刷新状态文本
        /// </summary>
        public string AutoRefreshStatusText => IsAutoRefreshEnabled 
            ? $"🔄 自动刷新中 ({AutoRefreshInterval}秒)" 
            : "⏸️ 已暂停自动刷新";
        #endregion

        #region 命令
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand FirstPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand LastPageCommand { get; }
        public ICommand ToggleAutoRefreshCommand { get; }
        #endregion

        #region 构造函数
        public ProductPlanViewModel()
        {
            ProductPlans = new ObservableCollection<ProductplanModel>();
            _productPlanService = new ProductPlanService();

            // 初始化命令
            RefreshCommand = CreateCommand(async () => await LoadProductPlansAsync());
            SearchCommand = CreateCommand(async () => await SearchProductPlansAsync());
            
            // 分页命令
            FirstPageCommand = CreateCommand(async () => await GoToPageAsync(1), () => CanGoPreviousPage);
            PreviousPageCommand = CreateCommand(async () => await GoToPageAsync(CurrentPage - 1), () => CanGoPreviousPage);
            NextPageCommand = CreateCommand(async () => await GoToPageAsync(CurrentPage + 1), () => CanGoNextPage);
            LastPageCommand = CreateCommand(async () => await GoToPageAsync(TotalPages), () => CanGoNextPage);

            // 实时监控命令
            ToggleAutoRefreshCommand = CreateCommand(ToggleAutoRefresh);

            // 启动时自动加载数据
            _ = LoadProductPlansAsync();
        }
        #endregion

        #region 实时监控方法
        /// <summary>
        /// 启动自动刷新
        /// </summary>
        private void StartAutoRefresh()
        {
            StopAutoRefresh(); // 先停止现有的定时器

            _refreshTimer = new System.Timers.Timer(AutoRefreshInterval * 1000);
            _refreshTimer.Elapsed += async (sender, e) =>
            {
                try
                {
                    // 在UI线程中执行刷新
                    await System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
                    {
                        if (!IsLoading) // 避免重复加载
                        {
                            await LoadProductPlansAsync();
                        }
                    });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"自动刷新异常: {ex.Message}");
                }
            };
            
            _refreshTimer.AutoReset = true;
            _refreshTimer.Enabled = true;
            _refreshTimer.Start();

            OnPropertyChanged(nameof(AutoRefreshStatusText));
            System.Diagnostics.Debug.WriteLine($"🔄 启动自动刷新，间隔 {AutoRefreshInterval} 秒");
        }

        /// <summary>
        /// 停止自动刷新
        /// </summary>
        private void StopAutoRefresh()
        {
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
                _refreshTimer = null;
                OnPropertyChanged(nameof(AutoRefreshStatusText));
                System.Diagnostics.Debug.WriteLine("⏸️ 停止自动刷新");
            }
        }

        /// <summary>
        /// 切换自动刷新状态
        /// </summary>
        private void ToggleAutoRefresh()
        {
            IsAutoRefreshEnabled = !IsAutoRefreshEnabled;
        }
        #endregion

        #region 数据加载方法
        /// <summary>
        /// 加载生产计划列表 - 使用正确的API参数
        /// </summary>
        private async Task LoadProductPlansAsync()
        {
            try
            {
                IsLoading = true;
                Message = "正在加载生产计划列表...";

                var (plans, totalCount, totalPages) = await _productPlanService.GetProductPlansAsync(
                    SearchPlanNumber,
                    SelectedUnit, 
                    SelectedStatus,
                    CurrentPage,
                    PageSize);

                ProductPlans.Clear();
                foreach (var plan in plans)
                {
                    ProductPlans.Add(plan);
                }

                TotalCount = totalCount;
                TotalPages = totalPages;
                
                // 通知分页相关属性更新
                OnPropertyChanged(nameof(PageInfo));
                OnPropertyChanged(nameof(CanGoPreviousPage));
                OnPropertyChanged(nameof(CanGoNextPage));
                
                // 刷新命令状态
                CommandManager.InvalidateRequerySuggested();

                Message = $"✅ 成功加载 {plans.Count} 条记录";
            }
            catch (Exception ex)
            {
                Message = $"❌ 加载失败: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"加载生产计划异常: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 搜索时停止自动刷新并重新开始
        /// </summary>
        private async Task SearchProductPlansAsync()
        {
            // 搜索时暂时停止自动刷新
            bool wasAutoRefreshEnabled = IsAutoRefreshEnabled;
            if (IsAutoRefreshEnabled)
            {
                StopAutoRefresh();
            }

            CurrentPage = 1; // 搜索时重置到第一页
            await LoadProductPlansAsync();

            // 搜索完成后恢复自动刷新
            if (wasAutoRefreshEnabled)
            {
                IsAutoRefreshEnabled = true;
            }
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 搜索生产计划
        /// </summary>
        //private async Task SearchProductPlansAsync()
        //{
        //    CurrentPage = 1; // 搜索时重置到第一页
        //    await LoadProductPlansAsync();
        //}

        /// <summary>
        /// 跳转到指定页
        /// </summary>
        private async Task GoToPageAsync(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages && pageNumber != CurrentPage)
            {
                CurrentPage = pageNumber;
                await LoadProductPlansAsync();
            }
        }

        /// <summary>
        /// 导出生产计划
        /// </summary>
        private void ExportProductPlans()
        {
            Message = "导出功能开发中...";
        }

        /// <summary>
        /// 新增生产计划
        /// </summary>
        private void AddProductPlan()
        {
            Message = "新增功能开发中...";
        }

        /// <summary>
        /// 编辑生产计划
        /// </summary>
        private void EditProductPlan(ProductplanModel plan)
        {
            if (plan != null)
            {
                Message = $"编辑计划: {plan.PlanName}";
            }
        }

        /// <summary>
        /// 删除生产计划
        /// </summary>
        private void DeleteProductPlan(ProductplanModel plan)
        {
            if (plan != null)
            {
                Message = $"删除计划: {plan.PlanName}";
            }
        }
        #endregion

    }
}
