using System;
using System.Collections.Generic;

namespace WPF_MVVM_Test.MVVM_Model.Plan
{
    /// <summary>
    /// BOM模型
    /// </summary>
    public class BomModel
    {
        public int Index { get; set; }
        public string BomCode { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string IsDefaultBom { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsSelected { get; set; }
    }

    /// <summary>
    /// 产品BOM信息
    /// </summary>
    public class ProductBomInfo
    {
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
    }
}