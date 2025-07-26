using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model;
using WPF_MVVM_Test.Services;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    public class SelectSalesOrderViewModel : BaseViewModel
    {
        #region 事件
        public event Action<SalesOrderModel>? OrderSelected;
        #endregion

        #region 私有字段
        private readonly SalesOrderService _salesOrderService;
        private string _searchKeyword = string.Empty;
        private SalesOrderModel? _selectedOrder;
        private ObservableCollection<SalesOrderModel> _salesOrders = new();
        private bool _isLoading = false;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;
        private int _totalPage = 0;
        #endregion

        #region 公共属性
        public string SearchKeyword
        {
            get => _searchKeyword;
            set => SetProperty(ref _searchKeyword, value);
        }

        public SalesOrderModel? SelectedOrder
        {
            get => _selectedOrder;
            set 
            { 
                SetProperty(ref _selectedOrder, value);
                // 现在可以使用RaiseCanExecuteChanged方法了
                ((RelayCommand)ConfirmCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<SalesOrderModel> SalesOrders
        {
            get => _salesOrders;
            set => SetProperty(ref _salesOrders, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string PageInfo => $"共 {_totalCount} 条，第 {_currentPage}/{_totalPage} 页";
        #endregion

        #region 命令
        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand ConfirmCommand { get; }
        #endregion

        #region 构造函数
        public SelectSalesOrderViewModel()
        {
            _salesOrderService = new SalesOrderService();
            
            SearchCommand = CreateCommand(ExecuteSearchAsync);
            ResetCommand = CreateCommand(ExecuteResetAsync);
            ConfirmCommand = CreateCommand(ConfirmSelection, () => SelectedOrder != null);

            // 初始加载数据
            LoadDataAsync();
        }
        #endregion

        #region 私有方法
        private async void LoadDataAsync()
        {
            try
            {
                IsLoading = true;
                var (orders, totalCount, totalPage) = await _salesOrderService.GetSalesOrdersAsync(
                    SearchKeyword, _currentPage, _pageSize);
                
                SalesOrders = new ObservableCollection<SalesOrderModel>(orders);
                _totalCount = totalCount;
                _totalPage = totalPage;
                
                OnPropertyChanged(nameof(PageInfo));
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"加载销售订单数据失败：{ex.Message}", "错误",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void ExecuteSearchAsync()
        {
            _currentPage = 1; // 重置到第一页
            await SearchOrdersAsync();
        }

        private async void ExecuteResetAsync()
        {
            SearchKeyword = string.Empty;
            _currentPage = 1;
            await SearchOrdersAsync();
        }

        private async Task SearchOrdersAsync()
        {
            try
            {
                IsLoading = true;
                var (orders, totalCount, totalPage) = await _salesOrderService.GetSalesOrdersAsync(
                    SearchKeyword, _currentPage, _pageSize);
                
                SalesOrders = new ObservableCollection<SalesOrderModel>(orders);
                _totalCount = totalCount;
                _totalPage = totalPage;
                
                OnPropertyChanged(nameof(PageInfo));
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"搜索销售订单失败：{ex.Message}", "错误",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ConfirmSelection()
        {
            if (SelectedOrder != null)
            {
                OrderSelected?.Invoke(SelectedOrder);
            }
        }
        #endregion
    }
}



