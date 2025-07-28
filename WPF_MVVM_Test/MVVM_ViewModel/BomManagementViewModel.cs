using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model;
using WPF_MVVM_Test.Services;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    /// <summary>
    /// BOM管理页面的ViewModel
    /// </summary>
    public class BomManagementViewModel : BaseViewModel
    {
        private readonly BomService _bomService;
        private string _productNameFilter = "";
        private string _bomNumberFilter = "";
        private int _currentPageIndex = 1;
        private int _pageSize = 20;
        private int _totalCount = 0;
        private int _totalPage = 0;
        private bool _isLoading = false;

        /// <summary>
        /// 构造函数
        /// </summary>
        public BomManagementViewModel()
        {
            _bomService = new BomService();
            BomItems = new ObservableCollection<BomItem>();
            
            // 初始化命令
            SearchCommand = CreateCommand(ExecuteSearch);
            RefreshCommand = CreateCommand(ExecuteRefresh);
            PreviousPageCommand = CreateCommand(ExecutePreviousPage, CanExecutePreviousPage);
            NextPageCommand = CreateCommand(ExecuteNextPage, CanExecuteNextPage);
            
            // 初始加载数据
            _ = LoadBomDataAsync();
        }

        #region 属性

        /// <summary>
        /// BOM项目集合
        /// </summary>
        public ObservableCollection<BomItem> BomItems { get; }

        /// <summary>
        /// 产品名称过滤条件
        /// </summary>
        public string ProductNameFilter
        {
            get => _productNameFilter;
            set => SetProperty(ref _productNameFilter, value);
        }

        /// <summary>
        /// BOM编号过滤条件
        /// </summary>
        public string BomNumberFilter
        {
            get => _bomNumberFilter;
            set => SetProperty(ref _bomNumberFilter, value);
        }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPageIndex
        {
            get => _currentPageIndex;
            set
            {
                if (SetProperty(ref _currentPageIndex, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                    OnPropertyChanged(nameof(CanExecutePreviousPage));
                    OnPropertyChanged(nameof(CanExecuteNextPage));
                }
            }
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
            set
            {
                if (SetProperty(ref _totalCount, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                }
            }
        }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPage
        {
            get => _totalPage;
            set
            {
                if (SetProperty(ref _totalPage, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                    OnPropertyChanged(nameof(CanExecuteNextPage));
                }
            }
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
        /// 分页信息显示
        /// </summary>
        public string PageInfo => $"第 {CurrentPageIndex} 页，共 {TotalPage} 页，总计 {TotalCount} 条记录";

        #endregion

        #region 命令

        /// <summary>
        /// 搜索命令
        /// </summary>
        public ICommand SearchCommand { get; }

        /// <summary>
        /// 刷新命令
        /// </summary>
        public ICommand RefreshCommand { get; }

        /// <summary>
        /// 上一页命令
        /// </summary>
        public ICommand PreviousPageCommand { get; }

        /// <summary>
        /// 下一页命令
        /// </summary>
        public ICommand NextPageCommand { get; }

        #endregion

        #region 命令执行方法

        /// <summary>
        /// 执行搜索
        /// </summary>
        private async void ExecuteSearch()
        {
            CurrentPageIndex = 1; // 搜索时重置到第一页
            await LoadBomDataAsync();
        }

        /// <summary>
        /// 执行刷新
        /// </summary>
        private async void ExecuteRefresh()
        {
            await LoadBomDataAsync();
        }

        /// <summary>
        /// 执行上一页
        /// </summary>
        private async void ExecutePreviousPage()
        {
            if (CanExecutePreviousPage())
            {
                CurrentPageIndex--;
                await LoadBomDataAsync();
            }
        }

        /// <summary>
        /// 执行下一页
        /// </summary>
        private async void ExecuteNextPage()
        {
            if (CanExecuteNextPage())
            {
                CurrentPageIndex++;
                await LoadBomDataAsync();
            }
        }

        /// <summary>
        /// 判断是否可以执行上一页
        /// </summary>
        private bool CanExecutePreviousPage()
        {
            return CurrentPageIndex > 1 && !IsLoading;
        }

        /// <summary>
        /// 判断是否可以执行下一页
        /// </summary>
        private bool CanExecuteNextPage()
        {
            return CurrentPageIndex < TotalPage && !IsLoading;
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 加载BOM数据
        /// </summary>
        private async Task LoadBomDataAsync()
        {
            try
            {
                IsLoading = true;

                var queryParams = new BomQueryParams
                {
                    ProductName = ProductNameFilter,
                    BomNumber = BomNumberFilter,
                    PageIndex = CurrentPageIndex,
                    PageSize = PageSize
                };

                var result = await _bomService.GetBomPagedAsync(queryParams);

                // 更新UI（需要在UI线程中执行）
                Application.Current.Dispatcher.Invoke(() =>
                {
                    BomItems.Clear();
                    foreach (var item in result.Data)
                    {
                        BomItems.Add(item);
                    }

                    TotalCount = result.TotalCount;
                    TotalPage = result.TotalPage;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载BOM数据失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion

        #region 资源释放

        /// <summary>
        /// 释放资源
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _bomService?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}