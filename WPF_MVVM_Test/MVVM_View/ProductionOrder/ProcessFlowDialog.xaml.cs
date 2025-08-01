using System.Windows;
using WPF_MVVM_Test.MVVM_Model.ProductionOrder;
using WPF_MVVM_Test.MVVM_ViewModel.Process_process;

namespace WPF_MVVM_Test.MVVM_View.ProductionOrder
{
    /// <summary>
    /// ProcessFlowDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ProcessFlowDialog : Window
    {
        public ProcessFlowDialog(ProductionOrderModel productionOrder)
        {
            InitializeComponent();
            
            // 设置DataContext
            var viewModel = new ProcessFlowViewModel(productionOrder.Id);
            ProcessFlowControl.DataContext = viewModel;
        }
    }
} 