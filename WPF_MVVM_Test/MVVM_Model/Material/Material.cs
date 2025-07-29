using System;
using System.ComponentModel;

namespace WPF_MVVM_Test.MVVM_Model.Material
{
    /// <summary>
    /// 物料信息模型
    /// </summary>
    public class Material : INotifyPropertyChanged
    {
        private string _materialCode = string.Empty;
        private string _materialName = string.Empty;
        private string _specification = string.Empty;
        private string _unit = string.Empty;
        private string _category = string.Empty;
        private string _supplier = string.Empty;
        private decimal _price;
        private int _stockQuantity;
        private int _minStock;
        private string _imageUrl = string.Empty;
        private string _status = string.Empty;
        private DateTime _createdTime = DateTime.Now;
        private string _remark = string.Empty;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialCode
        {
            get => _materialCode;
            set
            {
                if (_materialCode != value)
                {
                    _materialCode = value;
                    OnPropertyChanged(nameof(MaterialCode));
                }
            }
        }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName
        {
            get => _materialName;
            set
            {
                if (_materialName != value)
                {
                    _materialName = value;
                    OnPropertyChanged(nameof(MaterialName));
                }
            }
        }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification
        {
            get => _specification;
            set
            {
                if (_specification != value)
                {
                    _specification = value;
                    OnPropertyChanged(nameof(Specification));
                }
            }
        }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit
        {
            get => _unit;
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    OnPropertyChanged(nameof(Unit));
                }
            }
        }

        /// <summary>
        /// 物料分类
        /// </summary>
        public string Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged(nameof(Category));
                }
            }
        }

        /// <summary>
        /// 供应商
        /// </summary>
        public string Supplier
        {
            get => _supplier;
            set
            {
                if (_supplier != value)
                {
                    _supplier = value;
                    OnPropertyChanged(nameof(Supplier));
                }
            }
        }

        /// <summary>
        /// 单价
        /// </summary>
        public decimal Price
        {
            get => _price;
            set
            {
                if (_price != value)
                {
                    _price = value;
                    OnPropertyChanged(nameof(Price));
                }
            }
        }

        /// <summary>
        /// 库存数量
        /// </summary>
        public int StockQuantity
        {
            get => _stockQuantity;
            set
            {
                if (_stockQuantity != value)
                {
                    _stockQuantity = value;
                    OnPropertyChanged(nameof(StockQuantity));
                }
            }
        }

        /// <summary>
        /// 最小库存
        /// </summary>
        public int MinStock
        {
            get => _minStock;
            set
            {
                if (_minStock != value)
                {
                    _minStock = value;
                    OnPropertyChanged(nameof(MinStock));
                }
            }
        }

        /// <summary>
        /// 物料图片URL
        /// </summary>
        public string ImageUrl
        {
            get => _imageUrl;
            set
            {
                if (_imageUrl != value)
                {
                    _imageUrl = value;
                    OnPropertyChanged(nameof(ImageUrl));
                }
            }
        }

        /// <summary>
        /// 状态（启用/停用）
        /// </summary>
        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime
        {
            get => _createdTime;
            set
            {
                if (_createdTime != value)
                {
                    _createdTime = value;
                    OnPropertyChanged(nameof(CreatedTime));
                }
            }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark
        {
            get => _remark;
            set
            {
                if (_remark != value)
                {
                    _remark = value;
                    OnPropertyChanged(nameof(Remark));
                }
            }
        }

        /// <summary>
        /// 是否库存不足
        /// </summary>
        public bool IsLowStock => StockQuantity <= MinStock;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}