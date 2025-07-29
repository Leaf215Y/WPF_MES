using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model.Plan;
using WPF_MVVM_Test.MVVM_View.Dialog;
using WPF_MVVM_Test.Services.Plan;

namespace WPF_MVVM_Test.MVVM_ViewModel.Plan
{
    /// <summary>
    /// 编辑生产计划ViewModel
    /// </summary>
    public class EditProductPlanViewModel : BaseViewModel
    {
        #region 私有字段
        private readonly ProductPlanService _productPlanService;
        private ProductplanModel _originalPlan;
        private string _message = string.Empty;
        #endregion

        #region 公共属性
        /// <summary>
        /// 计划编号
        /// </summary>
        private string _planNumber = string.Empty;
        public string PlanNumber
        {
            get => _planNumber;
            set => SetProperty(ref _planNumber, value);
        }

        /// <summary>
        /// 计划名称
        /// </summary>
        private string _planName = string.Empty;
        public string PlanName
        {
            get => _planName;
            set => SetProperty(ref _planName, value);
        }

        /// <summary>
        /// 来源类型
        /// </summary>
        private string _sourceType = string.Empty;
        public string SourceType
        {
            get => _sourceType;
            set => SetProperty(ref _sourceType, value);
        }

        /// <summary>
        /// 订单号
        /// </summary>
        private string _orderNumber = string.Empty;
        public string OrderNumber
        {
            get => _orderNumber;
            set => SetProperty(ref _orderNumber, value);
        }

        /// <summary>
        /// 产品名称
        /// </summary>
        private string _productName = string.Empty;
        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value);
        }

        /// <summary>
        /// 产品编号
        /// </summary>
        private string _productNumber = string.Empty;
        public string ProductNumber
        {
            get => _productNumber;
            set => SetProperty(ref _productNumber, value);
        }

        /// <summary>
        /// 产品类型
        /// </summary>
        private string _productType = string.Empty;
        public string ProductType
        {
            get => _productType;
            set => SetProperty(ref _productType, value);
        }

        /// <summary>
        /// 规格型号
        /// </summary>
        private string _specification = string.Empty;
        public string Specification
        {
            get => _specification;
            set => SetProperty(ref _specification, value);
        }

        /// <summary>
        /// 单位
        /// </summary>
        private string _unit = string.Empty;
        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        /// <summary>
        /// 计划数量
        /// </summary>
        private decimal _planQuantity;
        public decimal PlanQuantity
        {
            get => _planQuantity;
            set => SetProperty(ref _planQuantity, value);
        }

        /// <summary>
        /// 计划开工时间
        /// </summary>
        private DateTime? _planStartTime;
        public DateTime? PlanStartTime
        {
            get => _planStartTime;
            set => SetProperty(ref _planStartTime, value);
        }

        /// <summary>
        /// 计划完工时间
        /// </summary>
        private DateTime? _planEndTime;
        public DateTime? PlanEndTime
        {
            get => _planEndTime;
            set => SetProperty(ref _planEndTime, value);
        }

        /// <summary>
        /// 需求日期
        /// </summary>
        private DateTime? _requiredDate;
        public DateTime? RequiredDate
        {
            get => _requiredDate;
            set => SetProperty(ref _requiredDate, value);
        }

        /// <summary>
        /// 备注
        /// </summary>
        private string _remark = string.Empty;
        public string Remark
        {
            get => _remark;
            set => SetProperty(ref _remark, value);
        }

        /// <summary>
        /// BOM ID
        /// </summary>
        private Guid _bomId;
        public Guid BomId
        {
            get => _bomId;
            set => SetProperty(ref _bomId, value);
        }

        /// <summary>
        /// 已选择的BOM信息
        /// </summary>
        private string _selectedBomInfo = string.Empty;
        public string SelectedBomInfo
        {
            get => _selectedBomInfo;
            set => SetProperty(ref _selectedBomInfo, value);
        }

        /// <summary>
        /// 是否有BOM信息
        /// </summary>
        public bool HasBomInfo => !string.IsNullOrWhiteSpace(SelectedBomInfo);

        /// <summary>
        /// 消息
        /// </summary>
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <summary>
        /// 是否有消息
        /// </summary>
        public bool HasMessage => !string.IsNullOrWhiteSpace(Message);

        /// <summary>
        /// 来源类型选项
        /// </summary>
        public List<string> SourceTypeOptions { get; } = new List<string>
        {
            "订单",
            "预测",
            "库存",
            "其他"
        };
        #endregion

        #region 命令
        /// <summary>
        /// 选择BOM命令
        /// </summary>
        public ICommand SelectBomCommand { get; }

        /// <summary>
        /// 保存命令
        /// </summary>
        public ICommand SaveCommand { get; }

        /// <summary>
        /// 取消命令
        /// </summary>
        public ICommand CancelCommand { get; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public EditProductPlanViewModel()
        {
            _productPlanService = new ProductPlanService();
            
            SelectBomCommand = CreateCommand(SelectBom);
            SaveCommand = CreateCommand(Save);
            CancelCommand = CreateCommand(Cancel);
        }

        /// <summary>
        /// 初始化编辑数据
        /// </summary>
        /// <param name="plan">要编辑的生产计划</param>
        public void InitializeData(ProductplanModel plan)
        {
            if (plan == null) return;

            _originalPlan = plan;

            // 反填数据
            PlanNumber = plan.PlanNumber ?? string.Empty;
            PlanName = plan.PlanName ?? string.Empty;
            SourceType = plan.SourceType ?? string.Empty;
            OrderNumber = plan.OrderNumber ?? string.Empty;
            ProductName = plan.ProductName ?? string.Empty;
            ProductNumber = plan.ProductNumber ?? string.Empty;
            ProductType = plan.ProductType ?? string.Empty;
            Specification = plan.Specification ?? string.Empty;
            Unit = plan.Unit ?? string.Empty;
            PlanQuantity = plan.PlanQuantity;
            PlanStartTime = plan.PlanStartTime;
            PlanEndTime = plan.PlanEndTime;
            RequiredDate = plan.RequiredDate;
            Remark = plan.Remark ?? string.Empty;
            if (Guid.TryParse(plan.BomId, out var bomGuid))
                BomId = bomGuid;
            else
                BomId = Guid.Empty;

            // 如果有BOM信息，显示BOM信息
            if (BomId != Guid.Empty)
            {
                SelectedBomInfo = $"BOM ID: {BomId} - 产品: {ProductName}";
            }

            // 通知属性变更
            OnPropertyChanged(nameof(PlanNumber));
            OnPropertyChanged(nameof(PlanName));
            OnPropertyChanged(nameof(SourceType));
            OnPropertyChanged(nameof(OrderNumber));
            OnPropertyChanged(nameof(ProductName));
            OnPropertyChanged(nameof(ProductNumber));
            OnPropertyChanged(nameof(ProductType));
            OnPropertyChanged(nameof(Specification));
            OnPropertyChanged(nameof(Unit));
            OnPropertyChanged(nameof(PlanQuantity));
            OnPropertyChanged(nameof(PlanStartTime));
            OnPropertyChanged(nameof(PlanEndTime));
            OnPropertyChanged(nameof(RequiredDate));
            OnPropertyChanged(nameof(Remark));
            OnPropertyChanged(nameof(SelectedBomInfo));
            OnPropertyChanged(nameof(HasBomInfo));
        }

        /// <summary>
        /// 选择BOM
        /// </summary>
        private void SelectBom()
        {
            try
            {
                // 创建产品信息对象
                var productInfo = new ProductBomInfo
                {
                    ProductName = ProductName,
                    ProductNumber = ProductNumber,
                    Specification = Specification,
                    Unit = Unit
                };

                // 打开BOM选择对话框
                var dialog = new WPF_MVVM_Test.MVVM_View.Dialog.SelectBomDialog(productInfo);
                dialog.Owner = Application.Current.MainWindow;
                
                if (dialog.ShowDialog() == true)
                {
                    // 获取选择的BOM信息
                    var selectedBom = dialog.DataContext as SelectBomViewModel;
                    if (selectedBom?.SelectedBom != null)
                    {
                        var bom = selectedBom.SelectedBom;
                        ProductName = bom.ProductName;
                        ProductNumber = bom.ProductId;
                        Specification = bom.ColorCode;
                        Unit = bom.Unit;
                        if (Guid.TryParse(bom.Id, out var bomGuid2))
                            BomId = bomGuid2;
                        else
                            BomId = Guid.Empty;
                        SelectedBomInfo = $"BOM编号：{bom.BomCode} 版本：{bom.Version}";

                        OnPropertyChanged(nameof(ProductName));
                        OnPropertyChanged(nameof(ProductNumber));
                        OnPropertyChanged(nameof(Specification));
                        OnPropertyChanged(nameof(Unit));
                        OnPropertyChanged(nameof(SelectedBomInfo));
                        OnPropertyChanged(nameof(HasBomInfo));
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"选择BOM时发生错误: {ex.Message}";
            }
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        private async void Save()
        {
            try
            {
                // 验证必填字段
                if (string.IsNullOrWhiteSpace(PlanNumber))
                {
                    Message = "请输入计划编号！";
                    return;
                }

                if (string.IsNullOrWhiteSpace(PlanName))
                {
                    Message = "请输入计划名称！";
                    return;
                }

                if (string.IsNullOrWhiteSpace(ProductName))
                {
                    Message = "请选择产品！";
                    return;
                }

                if (PlanQuantity <= 0)
                {
                    Message = "请输入有效的计划数量！";
                    return;
                }

                // 创建更新对象
                var updateModel = new UpdateProductplanModel
                {
                    Id = _originalPlan.Id,
                    PlanNumber = PlanNumber,
                    PlanName = PlanName,
                    BomId = BomId,
                    SourceType = SourceType,
                    OrderNumber = OrderNumber,
                    ProductName = ProductName,
                    ProductNumber = ProductNumber,
                    ProductType = ProductType,
                    Specification = Specification,
                    Unit = Unit,
                    PlanQuantity = PlanQuantity,
                    PlanStartTime = PlanStartTime,
                    PlanEndTime = PlanEndTime,
                    RequiredDate = RequiredDate,
                    Remark = Remark,
                    Status = _originalPlan.Status, // 保持原状态
                    Attachment = _originalPlan.Attachment // 保持原附件
                };

                // 调用服务更新数据
                var success = await _productPlanService.UpdateProductPlanAsync(updateModel);

                if (success)
                {
                    MessageBox.Show("生产计划更新成功！", "提示",
                         MessageBoxButton.OK, MessageBoxImage.Information);

                    // 关闭对话框
                    CloseDialog();
                }
                else
                {
                    Message = "更新失败，请重试！";
                }
            }
            catch (Exception ex)
            {
                Message = $"保存失败：{ex.Message}";
            }
        }

        /// <summary>
        /// 取消编辑
        /// </summary>
        private void Cancel()
        {
            CloseDialog();
        }

        /// <summary>
        /// 关闭对话框
        /// </summary>
        private void CloseDialog()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is EditProductPlanDialog dialog)
                {
                    dialog.DialogResult = true;
                    dialog.Close();
                    break;
                }
            }
        }
    }

    /// <summary>
    /// 更新生产计划模型
    /// </summary>
    public class UpdateProductplanModel
    {
        public Guid Id { get; set; }
        public string PlanNumber { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public Guid BomId { get; set; }
        public string SourceType { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal PlanQuantity { get; set; }
        public DateTime? PlanStartTime { get; set; }
        public DateTime? PlanEndTime { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Remark { get; set; } = string.Empty;
        public int Status { get; set; }
        public string Attachment { get; set; } = string.Empty;
    }
} 