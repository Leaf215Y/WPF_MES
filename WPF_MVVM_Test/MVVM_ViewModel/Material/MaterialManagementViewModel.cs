using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model.Material;

namespace WPF_MVVM_Test.MVVM_ViewModel.Material
{
    /// <summary>
    /// 物料管理ViewModel
    /// </summary>
    public class MaterialManagementViewModel : BaseViewModel
    {
        private ObservableCollection<MVVM_Model.Material.Material> _materialItems;
        private string _materialNameFilter = string.Empty;
        private string _materialCodeFilter = string.Empty;
        private string _categoryFilter = string.Empty;
        private bool _isLoading = false;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int _pageSize = 10;
        private int _totalItems = 0;
        private string _jumpToPage = "1";

        public MaterialManagementViewModel()
        {
            // 初始化集合
            _materialItems = new ObservableCollection<MVVM_Model.Material.Material>();

            // 初始化命令
            SearchCommand = CreateCommand(ExecuteSearch);
            RefreshCommand = CreateCommand(ExecuteRefresh);
            AddMaterialCommand = CreateCommand(ExecuteAddMaterial);
            EditMaterialCommand = CreateCommand<MVVM_Model.Material.Material>(ExecuteEditMaterial);
            DeleteMaterialCommand = CreateCommand<MVVM_Model.Material.Material>(ExecuteDeleteMaterial);
            
            // 分页命令
            FirstPageCommand = CreateCommand(ExecuteFirstPage, CanExecuteFirstPage);
            PreviousPageCommand = CreateCommand(ExecutePreviousPage, CanExecutePreviousPage);
            NextPageCommand = CreateCommand(ExecuteNextPage, CanExecuteNextPage);
            LastPageCommand = CreateCommand(ExecuteLastPage, CanExecuteLastPage);
            GoToPageCommand = CreateCommand(ExecuteGoToPage);

            // 加载测试数据
            LoadTestData();
        }

        #region 属性

        /// <summary>
        /// 物料列表
        /// </summary>
        public ObservableCollection<MVVM_Model.Material.Material> MaterialItems
        {
            get => _materialItems;
            set => SetProperty(ref _materialItems, value);
        }

        /// <summary>
        /// 物料名称过滤条件
        /// </summary>
        public string MaterialNameFilter
        {
            get => _materialNameFilter;
            set => SetProperty(ref _materialNameFilter, value);
        }

        /// <summary>
        /// 物料编码过滤条件
        /// </summary>
        public string MaterialCodeFilter
        {
            get => _materialCodeFilter;
            set => SetProperty(ref _materialCodeFilter, value);
        }

        /// <summary>
        /// 分类过滤条件
        /// </summary>
        public string CategoryFilter
        {
            get => _categoryFilter;
            set => SetProperty(ref _categoryFilter, value);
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
        /// 当前页码
        /// </summary>
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (SetProperty(ref _currentPage, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                    UpdatePageCommands();
                }
            }
        }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages
        {
            get => _totalPages;
            set
            {
                if (SetProperty(ref _totalPages, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                    UpdatePageCommands();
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
        public int TotalItems
        {
            get => _totalItems;
            set
            {
                if (SetProperty(ref _totalItems, value))
                {
                    OnPropertyChanged(nameof(PageInfo));
                }
            }
        }

        /// <summary>
        /// 跳转页码
        /// </summary>
        public string JumpToPage
        {
            get => _jumpToPage;
            set => SetProperty(ref _jumpToPage, value);
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string PageInfo => $"共 {TotalItems} 条记录，第 {CurrentPage}/{TotalPages} 页";

        #endregion

        #region 命令

        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand AddMaterialCommand { get; }
        public ICommand EditMaterialCommand { get; }
        public ICommand DeleteMaterialCommand { get; }

        // 分页命令
        public ICommand FirstPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand LastPageCommand { get; }
        public ICommand GoToPageCommand { get; }

        #endregion

        #region 命令执行方法

        private void ExecuteSearch()
        {
            IsLoading = true;
            
            // 模拟搜索延迟
            System.Threading.Tasks.Task.Delay(500).ContinueWith(_ =>
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    LoadTestData(); // 重新加载数据（实际项目中会根据搜索条件调用API）
                    IsLoading = false;
                });
            });
        }

        private void ExecuteRefresh()
        {
            MaterialNameFilter = string.Empty;
            MaterialCodeFilter = string.Empty;
            CategoryFilter = string.Empty;
            CurrentPage = 1;
            LoadTestData();
        }

        private void ExecuteAddMaterial()
        {
            // TODO: 打开新增物料对话框
            System.Windows.MessageBox.Show("新增物料功能待实现", "提示", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void ExecuteEditMaterial(MVVM_Model.Material.Material material)
        {
            if (material != null)
            {
                // TODO: 打开编辑物料对话框
                System.Windows.MessageBox.Show($"编辑物料：{material.MaterialName}", "提示", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void ExecuteDeleteMaterial(MVVM_Model.Material.Material material)
        {
            if (material != null)
            {
                var result = System.Windows.MessageBox.Show($"确定要删除物料 '{material.MaterialName}' 吗？", 
                    "确认删除", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
                
                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    MaterialItems.Remove(material);
                    TotalItems = MaterialItems.Count;
                    UpdatePagination();
                }
            }
        }

        #endregion

        #region 分页方法

        private void ExecuteFirstPage()
        {
            CurrentPage = 1;
            LoadCurrentPageData();
        }

        private void ExecutePreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadCurrentPageData();
            }
        }

        private void ExecuteNextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                LoadCurrentPageData();
            }
        }

        private void ExecuteLastPage()
        {
            CurrentPage = TotalPages;
            LoadCurrentPageData();
        }

        private void ExecuteGoToPage()
        {
            if (int.TryParse(JumpToPage, out int pageNumber))
            {
                if (pageNumber >= 1 && pageNumber <= TotalPages)
                {
                    CurrentPage = pageNumber;
                    LoadCurrentPageData();
                }
            }
        }

        private bool CanExecuteFirstPage() => CurrentPage > 1;
        private bool CanExecutePreviousPage() => CurrentPage > 1;
        private bool CanExecuteNextPage() => CurrentPage < TotalPages;
        private bool CanExecuteLastPage() => CurrentPage < TotalPages;

        private void UpdatePageCommands()
        {
            (FirstPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (PreviousPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (NextPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (LastPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void LoadCurrentPageData()
        {
            // 实际项目中这里会调用API获取指定页的数据
            // 这里只是模拟分页效果
        }

        private void UpdatePagination()
        {
            TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize);
            if (CurrentPage > TotalPages && TotalPages > 0)
            {
                CurrentPage = TotalPages;
            }
        }

        #endregion

        #region 数据加载

        /// <summary>
        /// 加载测试数据
        /// </summary>
        private void LoadTestData()
        {
            MaterialItems.Clear();

            // 创建测试数据
            var testData = new[]
            {
                new MVVM_Model.Material.Material
                {
                    MaterialCode = "WLH02154",
                    MaterialName = "物料一",
                    Specification = "BLUE",
                    Unit = "个",
                    Category = "实物一",
                    Supplier = "采购",
                    Price = 25.50m,
                    StockQuantity = 100,
                    MinStock = 20,
                    ImageUrl = "/Images/material1.jpg",
                    Status = "启用",
                    CreatedTime = DateTime.Now.AddDays(-10),
                    Remark = "测试物料1"
                },
                new MVVM_Model.Material.Material
                {
                    MaterialCode = "WLH02155",
                    MaterialName = "物料二",
                    Specification = "RED",
                    Unit = "个",
                    Category = "实物二",
                    Supplier = "采购",
                    Price = 30.00m,
                    StockQuantity = 15,
                    MinStock = 20,
                    ImageUrl = "/Images/material2.jpg",
                    Status = "启用",
                    CreatedTime = DateTime.Now.AddDays(-8),
                    Remark = "测试物料2"
                },
                new MVVM_Model.Material.Material
                {
                    MaterialCode = "WLH02156",
                    MaterialName = "物料三",
                    Specification = "GREEN",
                    Unit = "个",
                    Category = "实物三",
                    Supplier = "采购",
                    Price = 18.75m,
                    StockQuantity = 80,
                    MinStock = 30,
                    ImageUrl = "/Images/material3.jpg",
                    Status = "启用",
                    CreatedTime = DateTime.Now.AddDays(-5),
                    Remark = "测试物料3"
                },
                new MVVM_Model.Material.Material
                {
                    MaterialCode = "WLH02157",
                    MaterialName = "物料四",
                    Specification = "YELLOW",
                    Unit = "个",
                    Category = "实物四",
                    Supplier = "采购",
                    Price = 42.30m,
                    StockQuantity = 50,
                    MinStock = 25,
                    ImageUrl = "/Images/material4.jpg",
                    Status = "启用",
                    CreatedTime = DateTime.Now.AddDays(-3),
                    Remark = "测试物料4"
                },
                new MVVM_Model.Material.Material
                {
                    MaterialCode = "WLH02158",
                    MaterialName = "物料五",
                    Specification = "BLACK",
                    Unit = "个",
                    Category = "实物五",
                    Supplier = "采购",
                    Price = 35.80m,
                    StockQuantity = 10,
                    MinStock = 15,
                    ImageUrl = "/Images/material5.jpg",
                    Status = "停用",
                    CreatedTime = DateTime.Now.AddDays(-1),
                    Remark = "测试物料5"
                }
            };

            foreach (var item in testData)
            {
                MaterialItems.Add(item);
            }

            TotalItems = MaterialItems.Count;
            UpdatePagination();
        }

        #endregion
    }
}