using System;
using System.ComponentModel;

namespace WPF_MVVM_Test.MVVM_Model.Material
{
    /// <summary>
    /// 物料信息模型
    /// </summary>
    public class Material : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _materialNumber = string.Empty;
        private string _materialName = string.Empty;
        private string _specificationModel = string.Empty;
        private string _unit = string.Empty;
        private int _materialType;
        private string _materialProperty = string.Empty;
        private string _materialCategoryId = string.Empty;
        private string _materialCategoryName = string.Empty;
        private string _status = string.Empty;

        /// <summary>
        /// 物料ID
        /// </summary>
        public string Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }

        /// <summary>
        /// 物料编号
        /// </summary>
        public string MaterialNumber
        {
            get => _materialNumber;
            set
            {
                if (_materialNumber != value)
                {
                    _materialNumber = value;
                    OnPropertyChanged(nameof(MaterialNumber));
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
        public string SpecificationModel
        {
            get => _specificationModel;
            set
            {
                if (_specificationModel != value)
                {
                    _specificationModel = value;
                    OnPropertyChanged(nameof(SpecificationModel));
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
        /// 物料类型
        /// </summary>
        public int MaterialType
        {
            get => _materialType;
            set
            {
                if (_materialType != value)
                {
                    _materialType = value;
                    OnPropertyChanged(nameof(MaterialType));
                }
            }
        }

        /// <summary>
        /// 物料属性
        /// </summary>
        public string MaterialProperty
        {
            get => _materialProperty;
            set
            {
                if (_materialProperty != value)
                {
                    _materialProperty = value;
                    OnPropertyChanged(nameof(MaterialProperty));
                }
            }
        }

        /// <summary>
        /// 物料分类ID
        /// </summary>
        public string MaterialCategoryId
        {
            get => _materialCategoryId;
            set
            {
                if (_materialCategoryId != value)
                {
                    _materialCategoryId = value;
                    OnPropertyChanged(nameof(MaterialCategoryId));
                }
            }
        }

        /// <summary>
        /// 物料分类名称
        /// </summary>
        public string MaterialCategoryName
        {
            get => _materialCategoryName;
            set
            {
                if (_materialCategoryName != value)
                {
                    _materialCategoryName = value;
                    OnPropertyChanged(nameof(MaterialCategoryName));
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}