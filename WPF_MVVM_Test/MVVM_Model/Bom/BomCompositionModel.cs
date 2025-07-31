using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WPF_MVVM_Test.MVVM_Model.Bom
{
    /// <summary>
    /// BOM组成项模型
    /// </summary>
    public class BomCompositionItem : INotifyPropertyChanged
    {
        private int _sequence;
        private string _productName = string.Empty;
        private string _productNumber = string.Empty;
        private string _specification = string.Empty;
        private string _unit = string.Empty;
        private string _bomNumber = string.Empty;
        private string _bomVersion = string.Empty;
        private decimal _usage;
        private string _usageRatio = string.Empty;
        private bool _isExpanded;

        /// <summary>
        /// 序号
        /// </summary>
        public int Sequence
        {
            get => _sequence;
            set
            {
                if (_sequence != value)
                {
                    _sequence = value;
                    OnPropertyChanged(nameof(Sequence));
                }
            }
        }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName != value)
                {
                    _productName = value;
                    OnPropertyChanged(nameof(ProductName));
                }
            }
        }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string ProductNumber
        {
            get => _productNumber;
            set
            {
                if (_productNumber != value)
                {
                    _productNumber = value;
                    OnPropertyChanged(nameof(ProductNumber));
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
        /// BOM编号
        /// </summary>
        public string BomNumber
        {
            get => _bomNumber;
            set
            {
                if (_bomNumber != value)
                {
                    _bomNumber = value;
                    OnPropertyChanged(nameof(BomNumber));
                }
            }
        }

        /// <summary>
        /// BOM版本
        /// </summary>
        public string BomVersion
        {
            get => _bomVersion;
            set
            {
                if (_bomVersion != value)
                {
                    _bomVersion = value;
                    OnPropertyChanged(nameof(BomVersion));
                }
            }
        }

        /// <summary>
        /// 使用量
        /// </summary>
        public decimal Usage
        {
            get => _usage;
            set
            {
                if (_usage != value)
                {
                    _usage = value;
                    OnPropertyChanged(nameof(Usage));
                }
            }
        }

        /// <summary>
        /// 使用比例
        /// </summary>
        public string UsageRatio
        {
            get => _usageRatio;
            set
            {
                if (_usageRatio != value)
                {
                    _usageRatio = value;
                    OnPropertyChanged(nameof(UsageRatio));
                }
            }
        }

        /// <summary>
        /// 是否展开（用于树形结构）
        /// </summary>
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged(nameof(IsExpanded));
                }
            }
        }

        /// <summary>
        /// 是否有子BOM
        /// </summary>
        public bool HasSubBom => !string.IsNullOrEmpty(BomNumber);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 获取测试数据
        /// </summary>
        /// <returns></returns>
        public static ObservableCollection<BomCompositionItem> GetTestData()
        {
            return new ObservableCollection<BomCompositionItem>
            {
                new BomCompositionItem
                {
                    Sequence = 1,
                    ProductName = "新产品0215",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "BOM00001",
                    BomVersion = "1.0",
                    Usage = 50,
                    UsageRatio = "20%",
                    IsExpanded = true
                },
                new BomCompositionItem
                {
                    Sequence = 2,
                    ProductName = "产品二",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "BOM00002",
                    BomVersion = "1.2",
                    Usage = 50,
                    UsageRatio = "20%"
                },
                new BomCompositionItem
                {
                    Sequence = 3,
                    ProductName = "产品三",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "BOM00003",
                    BomVersion = "1.2",
                    Usage = 50,
                    UsageRatio = "20%",
                    IsExpanded = true
                },
                new BomCompositionItem
                {
                    Sequence = 4,
                    ProductName = "物料四",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "",
                    BomVersion = "",
                    Usage = 50,
                    UsageRatio = "20%"
                },
                new BomCompositionItem
                {
                    Sequence = 5,
                    ProductName = "物料五",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "",
                    BomVersion = "",
                    Usage = 50,
                    UsageRatio = "20%"
                },
                new BomCompositionItem
                {
                    Sequence = 7,
                    ProductName = "产品六",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "BOM00008",
                    BomVersion = "1.2",
                    Usage = 50,
                    UsageRatio = "20%",
                    IsExpanded = true
                },
                new BomCompositionItem
                {
                    Sequence = 7,
                    ProductName = "物料七",
                    ProductNumber = "WL025",
                    Specification = "蓝色",
                    Unit = "个",
                    BomNumber = "",
                    BomVersion = "",
                    Usage = 50,
                    UsageRatio = "20%"
                }
            };
        }
    }
}