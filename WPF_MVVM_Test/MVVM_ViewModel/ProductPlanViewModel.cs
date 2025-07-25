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
        public string PageInfo => $"共 {TotalCount} 条记录，第 {CurrentPage}/{TotalPages} 页";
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
        #endregion

        #region 构造函数
        public ProductPlanViewModel()
        {
            ProductPlans = new ObservableCollection<ProductplanModel>();
            _productPlanService = new ProductPlanService();

            // 使用BaseViewModel的CreateCommand方法创建命令
            RefreshCommand = CreateCommand(async () => await LoadProductPlansAsync());
            SearchCommand = CreateCommand(async () => await SearchProductPlansAsync());
            ExportCommand = CreateCommand(ExportProductPlans);
            AddCommand = CreateCommand(AddProductPlan);
            EditCommand = CreateCommand<ProductplanModel>(EditProductPlan);
            DeleteCommand = CreateCommand<ProductplanModel>(DeleteProductPlan);
            
            FirstPageCommand = CreateCommand(async () => await GoToPageAsync(1), () => CurrentPage > 1);
            PreviousPageCommand = CreateCommand(async () => await GoToPageAsync(CurrentPage - 1), () => CurrentPage > 1);
            NextPageCommand = CreateCommand(async () => await GoToPageAsync(CurrentPage + 1), () => CurrentPage < TotalPages);
            LastPageCommand = CreateCommand(async () => await GoToPageAsync(TotalPages), () => TotalPages > 0);

            // 启动时自动加载数据
            LoadProductPlansAsync();
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 加载生产计划列表
        /// </summary>
        private async Task LoadProductPlansAsync()
        {
            try
            {
                IsLoading = true;
                Message = "正在加载生产计划列表...";

                var skipCount = (CurrentPage - 1) * PageSize;

                // 获取列表数据
                var plans = await _productPlanService.GetProductPlansAsync(
                    SearchKeyword, SelectedDateType, SelectedProductName, 
                    "", skipCount, PageSize);

                // 获取总数信息
                var (totalCount, totalPages) = await _productPlanService.GetProductPlanCountAsync(
                    SearchKeyword, SelectedDateType, SelectedProductName);

                // 更新UI
                ProductPlans.Clear();
                foreach (var plan in plans)
                {
                    ProductPlans.Add(plan);
                }

                TotalCount = totalCount;
                TotalPages = totalPages;
                OnPropertyChanged(nameof(PageInfo));

                Message = $"成功加载 {plans.Count} 条生产计划记录";
            }
            catch (Exception ex)
            {
                Message = $"加载生产计划列表失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 搜索生产计划
        /// </summary>
        private async Task SearchProductPlansAsync()
        {
            CurrentPage = 1; // 搜索时重置到第一页
            await LoadProductPlansAsync();
        }

        /// <summary>
        /// 跳转到指定页
        /// </summary>
        private async Task GoToPageAsync(int page)
        {
            if (page >= 1 && page <= TotalPages)
            {
                CurrentPage = page;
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
