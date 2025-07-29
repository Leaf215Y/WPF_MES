using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Input;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    /// <summary>
    /// BOM新增页面的ViewModel
    /// </summary>
    public class BomAddViewModel : BaseViewModel
    {
        private string _bomNumber = "";
        private string _systemNumber = "";
        private bool _isDefaultBom = true;
        private string _bomVersion = "";
        private string _productName = "";
        private string _productNumber = "";
        private string _specification = "";
        private string _unit = "";
        private string _dailyOutput = "";
        private string _remark = "";

        /// <summary>
        /// 构造函数
        /// </summary>
        public BomAddViewModel()
        {
            // 初始化命令
            SelectProductCommand = CreateCommand(ExecuteSelectProduct);
            
            // 生成系统编号（示例）
            SystemNumber = $"SYS{DateTime.Now:yyyyMMddHHmmss}";
        }

        #region 属性

        /// <summary>
        /// BOM编号
        /// </summary>
        public string BomNumber
        {
            get => _bomNumber;
            set => SetProperty(ref _bomNumber, value);
        }

        /// <summary>
        /// 系统编号（只读）
        /// </summary>
        public string SystemNumber
        {
            get => _systemNumber;
            set => SetProperty(ref _systemNumber, value);
        }

        /// <summary>
        /// 是否默认BOM
        /// </summary>
        public bool IsDefaultBom
        {
            get => _isDefaultBom;
            set => SetProperty(ref _isDefaultBom, value);
        }

        /// <summary>
        /// BOM版本（只读，从产品选择后自动填充）
        /// </summary>
        public string BomVersion
        {
            get => _bomVersion;
            set => SetProperty(ref _bomVersion, value);
        }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value);
        }

        /// <summary>
        /// 产品编号（只读，从产品选择后自动填充）
        /// </summary>
        public string ProductNumber
        {
            get => _productNumber;
            set => SetProperty(ref _productNumber, value);
        }

        /// <summary>
        /// 规格型号（只读，从产品选择后自动填充）
        /// </summary>
        public string Specification
        {
            get => _specification;
            set => SetProperty(ref _specification, value);
        }

        /// <summary>
        /// 单位（只读，从产品选择后自动填充）
        /// </summary>
        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        /// <summary>
        /// 日产量
        /// </summary>
        public string DailyOutput
        {
            get => _dailyOutput;
            set => SetProperty(ref _dailyOutput, value);
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark
        {
            get => _remark;
            set => SetProperty(ref _remark, value);
        }

        #endregion

        #region 命令

        /// <summary>
        /// 选择产品命令
        /// </summary>
        public ICommand SelectProductCommand { get; }

        #endregion

        #region 命令执行方法

        /// <summary>
        /// 执行选择产品
        /// </summary>
        private void ExecuteSelectProduct()
        {
            try
            {                
                // 创建产品选择窗口
                var productSelectWindow = new Window
                {
                    Title = "选择产品",
                    Width = 700,
                    Height = 500,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    ResizeMode = ResizeMode.NoResize
                };

                // 创建产品选择UserControl
                var productSelectDialog = new WPF_MVVM_Test.MVVM_View.Bom.ProductSelectDialog();
                productSelectWindow.Content = productSelectDialog;

                // 显示对话框
                var result = productSelectWindow.ShowDialog();

                if (result == true)
                {
                    // 从对话框获取选中的产品信息
                    var selectedProduct = productSelectDialog.SelectedProduct;
                    
                    if (selectedProduct != null)
                    {
                        // 自动填充产品相关信息
                        ProductName = selectedProduct.MaterialName;
                        BomVersion = "1.0"; // 默认版本，可以根据需要调整
                        ProductNumber = selectedProduct.MaterialNumber;
                        Specification = selectedProduct.SpecificationModel;
                        Unit = selectedProduct.Unit;
                    }
                    //序列化输出
                    //MessageBox.Show(selectedProduct.EffectiveUnit);
                    MessageBox.Show(JsonSerializer.Serialize(selectedProduct, new JsonSerializerOptions { WriteIndented = true }), "选中产品信息", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"执行选择产品时发生错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion
    }


}