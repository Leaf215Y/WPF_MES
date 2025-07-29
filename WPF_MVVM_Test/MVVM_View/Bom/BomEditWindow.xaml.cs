using System.Windows;
using WPF_MVVM_Test.MVVM_Model.Bom;
using WPF_MVVM_Test.MVVM_Model.Bom.Bom;

namespace WPF_MVVM_Test.MVVM_View.Bom
{
    /// <summary>
    /// BomEditWindow.xaml 的交互逻辑
    /// </summary>
    public partial class BomEditWindow : Window
    {
        private BomItem _originalBomItem;
        private BomItem _editingBomItem;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="bomItem">要编辑的BOM项目</param>
        public BomEditWindow(BomItem bomItem)
        {
            InitializeComponent();
            
            _originalBomItem = bomItem;
            
            // 创建一个副本用于编辑，避免直接修改原对象
            _editingBomItem = new BomItem
            {
                Id = bomItem.Id,
                BomNumber = bomItem.BomNumber,
                IsSystemNumber = bomItem.IsSystemNumber,
                IsDefault = bomItem.IsDefault,
                Version = bomItem.Version,
                ProductId = bomItem.ProductId,
                ProductName = bomItem.ProductName,
                ColorCode = bomItem.ColorCode,
                Unit = bomItem.Unit,
                DailyOutput = bomItem.DailyOutput,
                Remark = bomItem.Remark,
                ProcessRouteId = bomItem.ProcessRouteId,
                ProcessRouteName = bomItem.ProcessRouteName,
                CreatedTime = bomItem.CreatedTime,
                LastUpdatedTime = bomItem.LastUpdatedTime,
                ItemCount = bomItem.ItemCount
            };
            
            // 设置数据上下文
            DataContext = _editingBomItem;
        }

        /// <summary>
        /// 保存按钮点击事件
        /// </summary>
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 验证输入
                if (string.IsNullOrWhiteSpace(_editingBomItem.BomNumber))
                {
                    MessageBox.Show("BOM编号不能为空！", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_editingBomItem.ProductName))
                {
                    MessageBox.Show("产品名称不能为空！", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // TODO: 这里应该调用API保存数据
                // 示例：await bomService.UpdateBomAsync(_editingBomItem);
                
                // 暂时显示保存成功的消息
                var result = MessageBox.Show(
                    $"确定要保存以下BOM信息的修改吗？\n\n" +
                    $"BOM编号: {_editingBomItem.BomNumber}\n" +
                    $"产品名称: {_editingBomItem.ProductName}\n" +
                    $"版本: {_editingBomItem.Version}\n" +
                    $"备注: {_editingBomItem.Remark}",
                    "确认保存",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // 将编辑的数据复制回原对象
                    CopyBomItemProperties(_editingBomItem, _originalBomItem);
                    
                    MessageBox.Show("BOM信息保存成功！", "保存成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // 设置对话框结果为成功
                    DialogResult = true;
                    Close();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 取消按钮点击事件
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("确定要取消编辑吗？未保存的修改将丢失。", "确认取消", 
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        /// <summary>
        /// 复制BOM项目属性
        /// </summary>
        private void CopyBomItemProperties(BomItem source, BomItem target)
        {
            target.BomNumber = source.BomNumber;
            target.IsSystemNumber = source.IsSystemNumber;
            target.IsDefault = source.IsDefault;
            target.Version = source.Version;
            target.ProductName = source.ProductName;
            target.ColorCode = source.ColorCode;
            target.Unit = source.Unit;
            target.DailyOutput = source.DailyOutput;
            target.Remark = source.Remark;
            target.ProcessRouteName = source.ProcessRouteName;
            target.ItemCount = source.ItemCount;
            target.LastUpdatedTime = System.DateTime.Now; // 更新最后修改时间
        }
    }
}