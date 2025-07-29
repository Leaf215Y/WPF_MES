using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace WPF_MVVM_Test.MVVM_Model.Material
{
    /// <summary>
    /// 物料分类模型（树形结构）
    /// </summary>
    public class MaterialCategory : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _categoryName = string.Empty;
        private string _parentId = string.Empty;
        private int _level = 0;
        private bool _isExpanded = false;
        private bool _isSelected = false;
        private List<MaterialCategory> _children = new List<MaterialCategory>();

        /// <summary>
        /// 分类ID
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
        /// 分类名称
        /// </summary>
        public string CategoryName
        {
            get => _categoryName;
            set
            {
                if (_categoryName != value)
                {
                    _categoryName = value;
                    OnPropertyChanged(nameof(CategoryName));
                }
            }
        }

        /// <summary>
        /// 父级分类ID
        /// </summary>
        public string ParentId
        {
            get => _parentId;
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged(nameof(ParentId));
                }
            }
        }

        /// <summary>
        /// 层级
        /// </summary>
        public int Level
        {
            get => _level;
            set
            {
                if (_level != value)
                {
                    _level = value;
                    OnPropertyChanged(nameof(Level));
                }
            }
        }

        /// <summary>
        /// 是否展开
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
        /// 是否选中
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        /// <summary>
        /// 子分类列表
        /// </summary>
        public List<MaterialCategory> Children
        {
            get => _children;
            set
            {
                if (_children != value)
                {
                    _children = value;
                    OnPropertyChanged(nameof(Children));
                }
            }
        }

        /// <summary>
        /// 是否有子节点
        /// </summary>
        public bool HasChildren => Children != null && Children.Count > 0;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 获取模拟数据
        /// </summary>
        /// <returns></returns>
        public static List<MaterialCategory> GetMockData()
        {
            return new List<MaterialCategory>
            {
                new MaterialCategory
                {
                    Id = "3d91bbf6-5a50-49e8-8bde-49908d92e804",
                    CategoryName = "汽车用硬 PVC",
                    ParentId = "",
                    Level = 0,
                    Children = new List<MaterialCategory>
                    {
                        new MaterialCategory
                        {
                            Id = "3d91bbf6-5a50-49e8-8bde-49908d92e805",
                            CategoryName = "汽车内饰PVC",
                            ParentId = "3d91bbf6-5a50-49e8-8bde-49908d92e804",
                            Level = 1
                        },
                        new MaterialCategory
                        {
                            Id = "3d91bbf6-5a50-49e8-8bde-49908d92e806",
                            CategoryName = "汽车外饰PVC",
                            ParentId = "3d91bbf6-5a50-49e8-8bde-49908d92e804",
                            Level = 1
                        }
                    }
                },
                new MaterialCategory
                {
                    Id = "b928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                    CategoryName = "电气用硬 PVC",
                    ParentId = "",
                    Level = 0,
                    Children = new List<MaterialCategory>
                    {
                        new MaterialCategory
                        {
                            Id = "b928523c-5a6a-41ed-88fa-287dd3ca5ba1",
                            CategoryName = "电气管材",
                            ParentId = "b928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                            Level = 1
                        },
                        new MaterialCategory
                        {
                            Id = "b928523c-5a6a-41ed-88fa-287dd3ca5ba2",
                            CategoryName = "电气配件",
                            ParentId = "b928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                            Level = 1
                        }
                    }
                },
                new MaterialCategory
                {
                    Id = "c928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                    CategoryName = "建筑材料",
                    ParentId = "",
                    Level = 0,
                    Children = new List<MaterialCategory>
                    {
                        new MaterialCategory
                        {
                            Id = "c928523c-5a6a-41ed-88fa-287dd3ca5ba1",
                            CategoryName = "水泥制品",
                            ParentId = "c928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                            Level = 1
                        },
                        new MaterialCategory
                        {
                            Id = "c928523c-5a6a-41ed-88fa-287dd3ca5ba2",
                            CategoryName = "钢材制品",
                            ParentId = "c928523c-5a6a-41ed-88fa-287dd3ca5ba0",
                            Level = 1
                        }
                    }
                }
            };
        }
    }
}