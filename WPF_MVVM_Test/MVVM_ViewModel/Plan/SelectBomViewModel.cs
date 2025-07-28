using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model.Plan;

namespace WPF_MVVM_Test.MVVM_ViewModel.Plan
{
    public class SelectBomViewModel : BaseViewModel
    {
        private ProductBomInfo _productInfo = new();
        private ObservableCollection<BomModel> _bomList = new();
        private BomModel? _selectedBom;
        private int _currentPage = 1;
        private int _totalCount = 0;
        private readonly int _pageSize = 10;

        public ProductBomInfo ProductInfo
        {
            get => _productInfo;
            set => SetProperty(ref _productInfo, value);
        }

        public ObservableCollection<BomModel> BomList
        {
            get => _bomList;
            set => SetProperty(ref _bomList, value);
        }

        public BomModel? SelectedBom
        {
            get => _selectedBom;
            set => SetProperty(ref _selectedBom, value);
        }

        public int CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        public int TotalCount
        {
            get => _totalCount;
            set => SetProperty(ref _totalCount, value);
        }

        public int TotalPage => (int)Math.Ceiling((double)TotalCount / _pageSize);

        public string PageInfo => $"共 {TotalCount} 条";

        public bool CanGoPreviousPage => CurrentPage > 1;
        public bool CanGoNextPage => CurrentPage < TotalPage;

        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand GoToPageCommand { get; }
        public ICommand TakeOverCommand { get; }
        public ICommand ConfirmCommand { get; }

        public SelectBomViewModel(ProductBomInfo productInfo)
        {
            ProductInfo = productInfo;
            
            PreviousPageCommand = CreateCommand(PreviousPage);
            NextPageCommand = CreateCommand(NextPage);
            GoToPageCommand = CreateCommand<string>(GoToPage);
            TakeOverCommand = CreateCommand(TakeOver);
            ConfirmCommand = CreateCommand(Confirm);

            LoadBomData();
        }

        private void LoadBomData()
        {
            // 模拟BOM数据
            var testBomData = new List<BomModel>();
            for (int i = 1; i <= 50; i++)
            {
                testBomData.Add(new BomModel
                {
                    Index = i,
                    BomCode = "BOM02221245",
                    Version = (1.0 + i * 0.1).ToString("F1"),
                    IsDefaultBom = i <= 5 ? "是" : "否",
                    Quantity = 500
                });
            }

            // 分页处理
            var pagedData = testBomData
                .Skip((CurrentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            BomList = new ObservableCollection<BomModel>(pagedData);
            TotalCount = testBomData.Count;

            OnPropertyChanged(nameof(TotalPage));
            OnPropertyChanged(nameof(PageInfo));
            OnPropertyChanged(nameof(CanGoPreviousPage));
            OnPropertyChanged(nameof(CanGoNextPage));
        }

        private void PreviousPage()
        {
            if (CanGoPreviousPage)
            {
                CurrentPage--;
                LoadBomData();
            }
        }

        private void NextPage()
        {
            if (CanGoNextPage)
            {
                CurrentPage++;
                LoadBomData();
            }
        }

        private void GoToPage(string pageStr)
        {
            if (int.TryParse(pageStr, out int page) && page >= 1 && page <= TotalPage)
            {
                CurrentPage = page;
                LoadBomData();
            }
        }

        private void TakeOver()
        {
            System.Windows.MessageBox.Show("接管功能开发中...", "提示");
        }

        private void Confirm()
        {
            if (SelectedBom == null)
            {
                System.Windows.MessageBox.Show("请选择一个BOM！", "提示",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            // 关闭对话框并返回结果
            foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
            {
                if (window is WPF_MVVM_Test.MVVM_View.Dialog.SelectBomDialog dialog)
                {
                    dialog.DialogResult = true;
                    dialog.Close();
                    break;
                }
            }
        }
    }
}