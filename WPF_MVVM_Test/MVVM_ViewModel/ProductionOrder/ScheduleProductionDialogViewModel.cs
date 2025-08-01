using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Runtime.CompilerServices;
using WPF_MVVM_Test.MVVM_Model.ProductionOrder;
using WPF_MVVM_Test.Services.ProductionOrder;

namespace WPF_MVVM_Test.MVVM_ViewModel.ProductionOrder
{
    public class ScheduleProductionDialogViewModel : INotifyPropertyChanged
    {
        private readonly ProductionOrderService _productionOrderService;
        private readonly ProductionOrderModel _originalOrder;
        private bool _dialogResult;
        private string _orderNumber = string.Empty;
        private string _orderName = string.Empty;
        private string _productNumber = string.Empty;
        private string _specification = string.Empty;
        private string _unit = string.Empty;
        private string _bomCode = string.Empty;
        private decimal _planQuantity;
        private DateTime _planStartTime = DateTime.Today;
        private DateTime _planEndTime = DateTime.Today.AddDays(7);
        private string _remark = string.Empty;

        #region 基础信息属性（只读）
        public string OrderNumber
        {
            get => _orderNumber;
            set { _orderNumber = value; OnPropertyChanged(); }
        }

        public string OrderName
        {
            get => _orderName;
            set { _orderName = value; OnPropertyChanged(); }
        }

        // 添加ProductName属性以匹配界面绑定
        public string ProductName
        {
            get => _orderName; // 工单名称通常就是产品名称
            set { _orderName = value; OnPropertyChanged(); OnPropertyChanged(nameof(OrderName)); }
        }

        public string ProductNumber
        {
            get => _productNumber;
            set { _productNumber = value; OnPropertyChanged(); }
        }

        public string Specification
        {
            get => _specification;
            set { _specification = value; OnPropertyChanged(); }
        }

        public string Unit
        {
            get => _unit;
            set { _unit = value; OnPropertyChanged(); }
        }

        public string BomCode
        {
            get => _bomCode;
            set { _bomCode = value; OnPropertyChanged(); }
        }
        #endregion

        #region 排产信息属性（可编辑）
        public decimal PlanQuantity
        {
            get => _planQuantity;
            set { _planQuantity = value; OnPropertyChanged(); }
        }

        // 添加StartTime和EndTime属性以匹配界面绑定
        public DateTime StartTime
        {
            get => _planStartTime;
            set { _planStartTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanStartTime)); }
        }

        public DateTime EndTime
        {
            get => _planEndTime;
            set { _planEndTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanEndTime)); }
        }

        public DateTime PlanStartTime
        {
            get => _planStartTime;
            set { _planStartTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(StartTime)); }
        }

        public DateTime PlanEndTime
        {
            get => _planEndTime;
            set { _planEndTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(EndTime)); }
        }

        public string Remark
        {
            get => _remark;
            set { _remark = value; OnPropertyChanged(); }
        }
        #endregion

        public ObservableCollection<BomItem> BomItems { get; set; } = new ObservableCollection<BomItem>();

        public bool DialogResult
        {
            get => _dialogResult;
            set
            {
                _dialogResult = value;
                OnPropertyChanged();
            }
        }

        public ScheduleProductionDialogViewModel(ProductionOrderModel order)
        {
            _originalOrder = order;
            _productionOrderService = new ProductionOrderService();
            
            // 反填基础信息
            FillBasicInfo();
            
            // 异步加载物料信息
            _ = LoadMaterialsAsync();
        }

        private void FillBasicInfo()
        {
            if (_originalOrder != null)
            {
                OrderNumber = _originalOrder.OrderNumber ?? string.Empty;
                OrderName = _originalOrder.OrderName ?? _originalOrder.ProductName ?? string.Empty;
                ProductNumber = _originalOrder.ProductNumber ?? string.Empty;
                Specification = _originalOrder.Specification ?? string.Empty;
                Unit = _originalOrder.Unit ?? string.Empty;
                BomCode = _originalOrder.BomCode ?? string.Empty;
                PlanQuantity = _originalOrder.PlanQuantity;
                
                // 设置时间，如果原工单有计划时间，使用原时间，否则使用默认值
                if (_originalOrder.PlanStartTime.HasValue)
                {
                    PlanStartTime = _originalOrder.PlanStartTime.Value;
                    StartTime = _originalOrder.PlanStartTime.Value;
                }
                else
                {
                    PlanStartTime = DateTime.Today;
                    StartTime = DateTime.Today;
                }
                
                if (_originalOrder.PlanEndTime.HasValue)
                {
                    PlanEndTime = _originalOrder.PlanEndTime.Value;
                    EndTime = _originalOrder.PlanEndTime.Value;
                }
                else
                {
                    PlanEndTime = DateTime.Today.AddDays(7);
                    EndTime = DateTime.Today.AddDays(7);
                }
                
                // 清空备注，让用户输入新的排产备注
                Remark = string.Empty;
            }
        }

        private async Task LoadMaterialsAsync()
        {
            try
            {
                var response = await _productionOrderService.GetProductionOrderMaterialListAsync(_originalOrder.Id);
                
                if (response.IsSuc && response.Data?.Materials != null)
                {
                    BomItems.Clear();
                    
                    foreach (var material in response.Data.Materials)
                    {
                        BomItems.Add(new BomItem
                        {
                            MaterialName = material.MaterialName,
                            MaterialNumber = material.MaterialNumber,
                            Specification = material.Specification,
                            RequiredQuantity = (decimal)material.EstimatedUsage,
                            Unit = material.Unit,
                            AvailableQuantity = 0,
                            Status = "待确认"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载物料信息失败: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class BomItem
    {
        public string MaterialName { get; set; } = string.Empty;
        public string MaterialNumber { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public decimal RequiredQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal AvailableQuantity { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
