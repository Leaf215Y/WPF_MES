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
        public string Id { get; set; } = string.Empty; // 新增：后端主键
        public string BomCode { get; set; } = string.Empty; // 对应后端bomNumber
        public string Version { get; set; } = string.Empty;
        public string IsDefaultBom { get; set; } = string.Empty; // "是"/"否"，由isDefault转换
        public int Quantity { get; set; } // 对应dailyOutput，类型转换
        public bool IsSelected { get; set; }
        // 新增后端字段
        public bool IsSystemNumber { get; set; }
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal DailyOutput { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string ProcessRouteId { get; set; } = string.Empty;
        public string ProcessRouteName { get; set; } = string.Empty;
        public DateTime? CreatedTime { get; set; }
        public DateTime? LastUpdatedTime { get; set; }
        public int ItemCount { get; set; }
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