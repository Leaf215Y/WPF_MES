using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Runtime.CompilerServices;
using WPF_MVVM_Test.MVVM_ViewModel;

namespace WPF_MVVM_Test.MVVM_ViewModel.ProductionOrder
{
    /// <summary>
    /// 生产工单ViewModel - 管理生产工单的显示和操作
    /// </summary>
    public class ProductionOrderViewModel : BaseViewModel
    {
        #region 私有字段
        private string _message = string.Empty;
        private string _searchOrderNumber = string.Empty;
        private string _searchProductName = string.Empty;
        private int? _searchStatus = null;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;
        private int _totalPages = 0;
        private bool _isLoading = false;
        private string _goToPage = string.Empty;
        #endregion

        #region 公共属性
        /// <summary>
        /// 生产工单列表
        /// </summary>
        public ObservableCollection<ProductionOrderModel> ProductionOrders { get; }

        /// <summary>
        /// 状态消息
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// 工单编号搜索
        /// </summary>
        public string SearchOrderNumber
        {
            get => _searchOrderNumber;
            set => SetProperty(ref _searchOrderNumber, value);
        }

        /// <summary>
        /// 产品名称搜索
        /// </summary>
        public string SearchProductName
        {
            get => _searchProductName;
            set => SetProperty(ref _searchProductName, value);
        }

        /// <summary>
        /// 状态搜索
        /// </summary>
        public int? SearchStatus
        {
            get => _searchStatus;
            set => SetProperty(ref _searchStatus, value);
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
        /// 跳转页面输入
        /// </summary>
        public string GoToPage
        {
            get => _goToPage;
            set => SetProperty(ref _goToPage, value);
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
                
                return $"共{TotalCount}条";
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

        /// <summary>
        /// 状态选项列表 - 用于下拉框绑定
        /// </summary>
        public List<StatusOption> StatusOptions { get; } = new List<StatusOption>
        {
            new StatusOption { Value = null, Text = "全部状态" },
            new StatusOption { Value = 0, Text = "待排产" },
            new StatusOption { Value = 1, Text = "未开始" },
            new StatusOption { Value = 2, Text = "进行中" },
            new StatusOption { Value = 3, Text = "已完成" },
            new StatusOption { Value = 4, Text = "已暂停" },
            new StatusOption { Value = 5, Text = "已关闭" }
        };

        /// <summary>
        /// 每页条数选项
        /// </summary>
        public List<int> PageSizeOptions { get; } = new List<int> { 10, 20, 50, 100 };
        #endregion

        #region 命令
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ClearSearchCommand { get; }
        public ICommand AddProductionOrderCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand StartProductionCommand { get; }
        public ICommand PauseProductionCommand { get; }
        public ICommand CompleteProductionCommand { get; }
        public ICommand CancelProductionCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand FirstPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand LastPageCommand { get; }
        
        // 新增命令
        public ICommand StartSelectedCommand { get; }
        public ICommand CancelSelectedCommand { get; }
        public ICommand EndSelectedCommand { get; }
        public ICommand RecallSelectedCommand { get; }
        public ICommand ScheduleProductionCommand { get; }
        public ICommand ViewProductionCommand { get; }
        public ICommand GoToPageCommand { get; }
        #endregion

        #region 构造函数
        public ProductionOrderViewModel()
        {
            ProductionOrders = new ObservableCollection<ProductionOrderModel>();

            // 初始化命令
            RefreshCommand = CreateCommand(() => _ = LoadProductionOrdersAsync());
            SearchCommand = CreateCommand(() => _ = SearchProductionOrdersAsync());
            ClearSearchCommand = CreateCommand(() => _ = ClearSearchAsync());
            AddProductionOrderCommand = CreateCommand(NavigateToAddPage);
            EditCommand = CreateCommand<ProductionOrderModel>(EditProductionOrder);
            StartProductionCommand = CreateCommand<ProductionOrderModel>(StartProduction);
            PauseProductionCommand = CreateCommand<ProductionOrderModel>(PauseProduction);
            CompleteProductionCommand = CreateCommand<ProductionOrderModel>(CompleteProduction);
            CancelProductionCommand = CreateCommand<ProductionOrderModel>(CancelProduction);
            ExportCommand = CreateCommand(ExportProductionOrders);

            // 分页命令
            FirstPageCommand = CreateCommand(() => _ = GoToPageAsync(1), () => CanGoPreviousPage);
            PreviousPageCommand = CreateCommand(() => _ = GoToPageAsync(CurrentPage - 1), () => CanGoPreviousPage);
            NextPageCommand = CreateCommand(() => _ = GoToPageAsync(CurrentPage + 1), () => CanGoNextPage);
            LastPageCommand = CreateCommand(() => _ = GoToPageAsync(TotalPages), () => CanGoNextPage);

            // 新增命令
            StartSelectedCommand = CreateCommand(StartSelectedProduction);
            CancelSelectedCommand = CreateCommand(CancelSelectedProduction);
            EndSelectedCommand = CreateCommand(EndSelectedProduction);
            RecallSelectedCommand = CreateCommand(RecallSelectedProduction);
            ScheduleProductionCommand = CreateCommand<ProductionOrderModel>(ScheduleProduction);
            ViewProductionCommand = CreateCommand<ProductionOrderModel>(ViewProduction);
            GoToPageCommand = CreateCommand(GoToSpecificPage);

            // 启动时自动加载数据
            _ = LoadProductionOrdersAsync();
        }
        #endregion

        #region 数据加载方法
        /// <summary>
        /// 加载生产工单列表
        /// </summary>
        private async Task LoadProductionOrdersAsync()
        {
            try
            {
                IsLoading = true;
                Message = "正在加载生产工单列表...";

                // 模拟API调用 - 这里应该调用真实的生产工单服务
                await Task.Delay(1000); // 模拟网络延迟

                // 生成测试数据
                var testOrders = GenerateTestData();
                
                ProductionOrders.Clear();
                foreach (var order in testOrders)
                {
                    ProductionOrders.Add(order);
                }

                TotalCount = testOrders.Count;
                TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
                
                // 通知分页相关属性更新
                OnPropertyChanged(nameof(PageInfo));
                OnPropertyChanged(nameof(CanGoPreviousPage));
                OnPropertyChanged(nameof(CanGoNextPage));
                
                // 刷新命令状态
                CommandManager.InvalidateRequerySuggested();

                Message = $"✅ 成功加载 {testOrders.Count} 条生产工单记录";
            }
            catch (Exception ex)
            {
                Message = $"❌ 加载失败: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"加载生产工单异常: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 搜索生产工单
        /// </summary>
        private async Task SearchProductionOrdersAsync()
        {
            CurrentPage = 1; // 搜索时重置到第一页
            await LoadProductionOrdersAsync();
        }

        /// <summary>
        /// 清空搜索条件
        /// </summary>
        private async Task ClearSearchAsync()
        {
            SearchOrderNumber = string.Empty;
            SearchProductName = string.Empty;
            SearchStatus = null;
            
            CurrentPage = 1;
            await LoadProductionOrdersAsync();
        }

        /// <summary>
        /// 跳转到指定页
        /// </summary>
        private async Task GoToPageAsync(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages && pageNumber != CurrentPage)
            {
                CurrentPage = pageNumber;
                await LoadProductionOrdersAsync();
            }
        }
        #endregion

        #region 操作方法
        /// <summary>
        /// 导航到新增页面
        /// </summary>
        private void NavigateToAddPage()
        {
            Message = "新增生产工单功能开发中...";
        }

        /// <summary>
        /// 编辑生产工单
        /// </summary>
        private void EditProductionOrder(ProductionOrderModel order)
        {
            if (order != null)
            {
                Message = $"编辑生产工单: {order.OrderNumber}";
            }
        }

        /// <summary>
        /// 开始生产
        /// </summary>
        private void StartProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                order.Status = 1; // 设置为生产中
                order.StatusText = "生产中";
                Message = $"✅ 生产工单 {order.OrderNumber} 已开始生产";
            }
        }

        /// <summary>
        /// 暂停生产
        /// </summary>
        private void PauseProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                order.Status = 3; // 设置为已暂停
                order.StatusText = "已暂停";
                Message = $"⏸️ 生产工单 {order.OrderNumber} 已暂停";
            }
        }

        /// <summary>
        /// 完成生产
        /// </summary>
        private void CompleteProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                order.Status = 3; // 设置为已完成
                order.StatusText = "已完成";
                order.ActualEndTime = DateTime.Now; // 设置实际完工时间
                Message = $"✅ 生产工单 {order.OrderNumber} 已完成";
            }
        }

        /// <summary>
        /// 取消生产
        /// </summary>
        private void CancelProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                order.Status = 4; // 设置为已取消
                order.StatusText = "已取消";
                Message = $"❌ 生产工单 {order.OrderNumber} 已取消";
            }
        }

        /// <summary>
        /// 导出生产工单
        /// </summary>
        private void ExportProductionOrders()
        {
            Message = "导出功能开发中...";
        }

        /// <summary>
        /// 开始选中工单
        /// </summary>
        private void StartSelectedProduction()
        {
            var selectedOrders = ProductionOrders.Where(o => o.IsSelected).ToList();
            if (selectedOrders.Count == 0)
            {
                Message = "请先选择要开始的工单";
                return;
            }

            foreach (var order in selectedOrders)
            {
                order.Status = 2; // 设置为进行中
                order.StatusText = "进行中";
            }
            Message = $"✅ 已开始 {selectedOrders.Count} 个工单的生产";
        }

        /// <summary>
        /// 取消选中工单
        /// </summary>
        private void CancelSelectedProduction()
        {
            var selectedOrders = ProductionOrders.Where(o => o.IsSelected).ToList();
            if (selectedOrders.Count == 0)
            {
                Message = "请先选择要取消的工单";
                return;
            }

            foreach (var order in selectedOrders)
            {
                order.Status = 5; // 设置为已关闭
                order.StatusText = "已关闭";
            }
            Message = $"❌ 已取消 {selectedOrders.Count} 个工单";
        }

        /// <summary>
        /// 结束选中工单
        /// </summary>
        private void EndSelectedProduction()
        {
            var selectedOrders = ProductionOrders.Where(o => o.IsSelected).ToList();
            if (selectedOrders.Count == 0)
            {
                Message = "请先选择要结束的工单";
                return;
            }

            foreach (var order in selectedOrders)
            {
                order.Status = 3; // 设置为已完成
                order.StatusText = "已完成";
                order.ActualEndTime = DateTime.Now; // 设置实际完工时间
            }
            Message = $"✅ 已结束 {selectedOrders.Count} 个工单";
        }

        /// <summary>
        /// 撤回选中工单
        /// </summary>
        private void RecallSelectedProduction()
        {
            var selectedOrders = ProductionOrders.Where(o => o.IsSelected).ToList();
            if (selectedOrders.Count == 0)
            {
                Message = "请先选择要撤回的工单";
                return;
            }

            foreach (var order in selectedOrders)
            {
                order.Status = 0; // 设置为待排产
                order.StatusText = "待排产";
            }
            Message = $"🔄 已撤回 {selectedOrders.Count} 个工单";
        }

        /// <summary>
        /// 排产操作
        /// </summary>
        private void ScheduleProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                order.Status = 1; // 设置为未开始
                order.StatusText = "未开始";
                Message = $"📋 工单 {order.OrderNumber} 已排产";
            }
        }

        /// <summary>
        /// 查看操作
        /// </summary>
        private void ViewProduction(ProductionOrderModel order)
        {
            if (order != null)
            {
                Message = $"👁️ 查看工单详情: {order.OrderNumber}";
            }
        }

        /// <summary>
        /// 跳转到指定页面
        /// </summary>
        private void GoToSpecificPage()
        {
            if (int.TryParse(GoToPage, out int pageNumber))
            {
                if (pageNumber >= 1 && pageNumber <= TotalPages)
                {
                    _ = GoToPageAsync(pageNumber);
                }
                else
                {
                    Message = $"页码必须在 1-{TotalPages} 之间";
                }
            }
            else
            {
                Message = "请输入有效的页码";
            }
        }
        #endregion

        #region 测试数据生成
        /// <summary>
        /// 生成测试数据
        /// </summary>
        private List<ProductionOrderModel> GenerateTestData()
        {
            var orders = new List<ProductionOrderModel>();
            var random = new Random();

            for (int i = 1; i <= 25; i++)
            {
                var status = random.Next(0, 6);
                var order = new ProductionOrderModel
                {
                    Id = Guid.NewGuid(),
                    Index = i,
                    OrderNumber = $"GDBH{i:D4}",
                    ProductName = "新产品02",
                    ProductNumber = $"CP{i:D3}",
                    Specification = "红色",
                    Unit = "个",
                    PlanQuantity = 500,
                    ActualQuantity = status >= 2 ? random.Next(100, 500) : 0,
                    Status = status,
                    StatusText = GetStatusText(status),
                    StartTime = DateTime.Parse("2025-07-29 15:39"),
                    EndTime = DateTime.Parse("2025-07-29 15:39"),
                    ActualStartTime = status >= 2 ? DateTime.Parse("2025-07-29 15:39") : null,
                    ActualEndTime = status == 3 ? DateTime.Parse("2025-07-29 15:39") : null,
                    AssociatedPlan = "新产品计划",
                    ProductType = "半成品",
                    DemandDate = DateTime.Parse("2025-07-29"),
                    CreatedTime = DateTime.Now.AddDays(-random.Next(1, 60)),
                    Remark = $"测试生产工单{i}"
                };

                // 根据状态设置工序进度
                SetProcessProgress(order, status, random);

                orders.Add(order);
            }

            return orders;
        }

        /// <summary>
        /// 设置工序进度
        /// </summary>
        private void SetProcessProgress(ProductionOrderModel order, int status, Random random)
        {
            switch (status)
            {
                case 0: // 待排产
                    order.Process1Progress = "0%";
                    order.Process2Progress = "0%";
                    order.Process3Progress = "0%";
                    order.Process4Progress = "0%";
                    break;
                case 1: // 未开始
                    order.Process1Progress = "0%";
                    order.Process2Progress = "0%";
                    order.Process3Progress = "0%";
                    order.Process4Progress = "0%";
                    break;
                case 2: // 进行中
                    order.Process1Progress = "100%";
                    order.Process2Progress = $"{random.Next(20, 80)}%";
                    order.Process3Progress = $"{random.Next(0, 30)}%";
                    order.Process4Progress = "0%";
                    break;
                case 3: // 已完成
                    order.Process1Progress = "100%";
                    order.Process2Progress = "100%";
                    order.Process3Progress = "100%";
                    order.Process4Progress = "100%";
                    break;
                case 4: // 已暂停
                    order.Process1Progress = "100%";
                    order.Process2Progress = $"{random.Next(50, 90)}%";
                    order.Process3Progress = $"{random.Next(0, 50)}%";
                    order.Process4Progress = "0%";
                    break;
                case 5: // 已关闭
                    order.Process1Progress = "0%";
                    order.Process2Progress = "0%";
                    order.Process3Progress = "0%";
                    order.Process4Progress = "0%";
                    break;
            }
        }

        /// <summary>
        /// 获取状态文本
        /// </summary>
        private string GetStatusText(int status)
        {
            return status switch
            {
                0 => "待排产",
                1 => "未开始",
                2 => "进行中",
                3 => "已完成",
                4 => "已暂停",
                5 => "已关闭",
                _ => "未知"
            };
        }
        #endregion
    }

    /// <summary>
    /// 生产工单模型
    /// </summary>
    public class ProductionOrderModel : INotifyPropertyChanged
    {
        private Guid _id;
        private string _orderNumber = string.Empty;
        private string _productName = string.Empty;
        private string _productNumber = string.Empty;
        private string _specification = string.Empty;
        private string _unit = string.Empty;
        private decimal _planQuantity;
        private decimal _actualQuantity;
        private int _status;
        private string _statusText = string.Empty;
        private DateTime? _startTime;
        private DateTime? _endTime;
        private DateTime _createdTime;
        private string _remark = string.Empty;
        private int _index;
        private bool _isSelected;
        private DateTime? _actualStartTime;
        private DateTime? _actualEndTime;
        private string _associatedPlan = string.Empty;
        private string _productType = string.Empty;
        private DateTime? _demandDate;

        // 工序进度属性
        private string _process1Progress = "0%";
        private string _process2Progress = "0%";
        private string _process3Progress = "0%";
        private string _process4Progress = "0%";

        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public int Index
        {
            get => _index;
            set => SetProperty(ref _index, value);
        }

        public string OrderNumber
        {
            get => _orderNumber;
            set => SetProperty(ref _orderNumber, value);
        }

        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value);
        }

        public string ProductNumber
        {
            get => _productNumber;
            set => SetProperty(ref _productNumber, value);
        }

        public string Specification
        {
            get => _specification;
            set => SetProperty(ref _specification, value);
        }

        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        public decimal PlanQuantity
        {
            get => _planQuantity;
            set => SetProperty(ref _planQuantity, value);
        }

        public decimal ActualQuantity
        {
            get => _actualQuantity;
            set => SetProperty(ref _actualQuantity, value);
        }

        public int Status
        {
            get => _status;
            set 
            { 
                SetProperty(ref _status, value);
                OnPropertyChanged(nameof(StatusColor));
                OnPropertyChanged(nameof(CanSchedule));
                OnPropertyChanged(nameof(CanView));
            }
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public DateTime? StartTime
        {
            get => _startTime;
            set => SetProperty(ref _startTime, value);
        }

        public DateTime? EndTime
        {
            get => _endTime;
            set => SetProperty(ref _endTime, value);
        }

        public DateTime? ActualStartTime
        {
            get => _actualStartTime;
            set => SetProperty(ref _actualStartTime, value);
        }

        public DateTime? ActualEndTime
        {
            get => _actualEndTime;
            set => SetProperty(ref _actualEndTime, value);
        }

        /// <summary>
        /// 关联计划
        /// </summary>
        public string AssociatedPlan
        {
            get => _associatedPlan;
            set => SetProperty(ref _associatedPlan, value);
        }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType
        {
            get => _productType;
            set => SetProperty(ref _productType, value);
        }

        /// <summary>
        /// 需求日期
        /// </summary>
        public DateTime? DemandDate
        {
            get => _demandDate;
            set => SetProperty(ref _demandDate, value);
        }

        public DateTime CreatedTime
        {
            get => _createdTime;
            set => SetProperty(ref _createdTime, value);
        }

        public string Remark
        {
            get => _remark;
            set => SetProperty(ref _remark, value);
        }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        /// <summary>
        /// 工序1进度
        /// </summary>
        public string Process1Progress
        {
            get => _process1Progress;
            set => SetProperty(ref _process1Progress, value);
        }

        /// <summary>
        /// 工序2进度
        /// </summary>
        public string Process2Progress
        {
            get => _process2Progress;
            set => SetProperty(ref _process2Progress, value);
        }

        /// <summary>
        /// 工序3进度
        /// </summary>
        public string Process3Progress
        {
            get => _process3Progress;
            set => SetProperty(ref _process3Progress, value);
        }

        /// <summary>
        /// 工序4进度
        /// </summary>
        public string Process4Progress
        {
            get => _process4Progress;
            set => SetProperty(ref _process4Progress, value);
        }

        /// <summary>
        /// 状态颜色
        /// </summary>
        public string StatusColor
        {
            get
            {
                return Status switch
                {
                    0 => "#8C8C8C",  // 待排产 - 灰色
                    1 => "#1890FF",  // 未开始 - 蓝色
                    2 => "#52C41A",  // 进行中 - 绿色
                    3 => "#FA8C16",  // 已完成 - 橙色
                    4 => "#FF4D4F",  // 已暂停 - 红色
                    5 => "#6C757D",  // 已关闭 - 深灰色
                    _ => "#8C8C8C"   // 默认灰色
                };
            }
        }

        /// <summary>
        /// 是否可以排产
        /// </summary>
        public bool CanSchedule => Status == 0; // 只有待排产状态可以排产

        /// <summary>
        /// 是否可以查看
        /// </summary>
        public bool CanView => Status > 0; // 除了待排产状态都可以查看

        #region INotifyPropertyChanged实现
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }

    /// <summary>
    /// 状态选项类 - 用于下拉框
    /// </summary>
    public class StatusOption
    {
        public int? Value { get; set; }
        public string Text { get; set; } = string.Empty;
    }
} 