using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    /// <summary>
    /// MVVM模式中的ViewModel基类 - 所有ViewModel的"爸爸"类
    ///
    /// 🎯 什么是MVVM？（初学者必读）
    /// M = Model（数据模型）    - 就像数据库里的一条记录，比如用户信息
    /// V = View（界面视图）     - 就是用户看到的窗口、按钮、文本框
    /// VM = ViewModel（视图模型）- 连接界面和数据的"桥梁"，处理业务逻辑
    ///
    /// 🤔 为什么需要这个基类？（用生活例子理解）
    /// 想象你要开很多家店（不同的ViewModel），每家店都需要：
    /// 1. 收银系统（属性变更通知） - 当商品价格变了，收银台要知道
    /// 2. 库存管理（属性设置方法） - 统一的进货出货流程
    /// 3. 员工培训（命令创建方法） - 标准化的服务流程
    ///
    /// 与其每家店都重新建设这些，不如建一个"连锁店总部"（BaseViewModel），
    /// 所有分店（具体的ViewModel）都继承总部的标准化管理方式！
    ///
    /// 🔧 具体技术作用：
    /// 1. 实现INotifyPropertyChanged接口 - 这是WPF数据绑定的"心脏"
    /// 2. 当ViewModel中的数据变化时，自动通知界面更新 - 就像自动广播系统
    /// 3. 避免每个ViewModel都写重复代码 - 提高开发效率，减少bug
    /// 4. 提供统一的标准 - 确保所有ViewModel行为一致
    /// 5. 提供便利工具方法 - 让子类使用更简单，代码更优雅
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged, IDisposable
    {
        /// <summary>
        /// 属性变更事件 - 这是WPF数据绑定的"通知员"
        ///
        /// 🎯 作用（用生活例子理解）：
        /// 就像微信群里的@所有人功能：
        /// - 当ViewModel中的数据变了（比如用户名从"张三"改成"李四"）
        /// - 这个事件就会@所有相关的界面控件
        /// - 告诉它们："嘿！数据更新了，你们也要刷新显示！"
        ///
        /// 🔧 技术原理：
        /// WPF的数据绑定机制完全依赖这个事件来工作
        /// 没有它，界面就不知道数据什么时候变了，显示就会过时
        ///
        /// 📝 实际效果：
        /// 用户在文本框输入 → ViewModel属性改变 → 触发这个事件 → 界面自动更新
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 触发属性变更通知的方法 - 这是"通知员"发送通知的具体方法
        /// </summary>
        /// <param name="propertyName">发生变更的属性名称，使用CallerMemberName自动获取</param>
        ///
        /// 🎯 这个方法的作用（用快递例子理解）：
        /// 想象这个方法是个快递员：
        /// 1. 收到包裹（属性值变了）
        /// 2. 看包裹上的地址（propertyName - 哪个属性变了）
        /// 3. 挨家挨户送达（通知所有绑定的UI控件）
        /// 4. 收件人签收（UI控件收到通知并更新显示）
        ///
        /// 🔧 [CallerMemberName] 特性的神奇之处：
        /// 这是C#的"黑科技"！不用手动写属性名，编译器自动帮你填写
        ///
        /// 举例：在UserName属性的set方法中调用 OnPropertyChanged()
        /// 编译器自动知道是UserName属性调用的，自动传入"UserName"字符串
        ///
        /// 🎉 好处：
        /// 1. 防止写错属性名（比如手误写成"UserNam"）
        /// 2. 重构时自动更新（属性改名时不用手动改字符串）
        /// 3. 代码更简洁（不用每次都写属性名）
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            // ?. 是空值条件运算符，如果PropertyChanged为null就不执行
            // 相当于：if (PropertyChanged != null) PropertyChanged.Invoke(...)
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 设置属性值的通用方法 - 这是属性设置的"万能工具"
        /// </summary>
        /// <typeparam name="T">属性类型（可以是string、int、bool等任何类型）</typeparam>
        /// <param name="field">要设置的字段引用（用ref传递，可以直接修改原变量）</param>
        /// <param name="value">新值</param>
        /// <param name="propertyName">属性名称，自动获取</param>
        /// <returns>如果值发生变化返回true，否则返回false</returns>
        ///
        /// 🎯 这个方法的作用（用银行转账例子理解）：
        /// 就像银行的转账系统，每次转账都要：
        /// 1. 检查余额是否足够（比较新旧值是否相同）
        /// 2. 如果余额不够，直接拒绝（值相同就不处理）
        /// 3. 如果可以转账，执行转账（更新字段值）
        /// 4. 发送转账成功通知（调用OnPropertyChanged）
        /// 5. 返回转账结果（true表示成功，false表示没有变化）
        ///
        /// 🔧 技术细节解释：
        /// - EqualityComparer<T>.Default.Equals：这是比较两个值是否相等的"专业工具"
        ///   比直接用 == 更安全，可以处理null值和各种数据类型
        /// - ref T field：ref关键字让我们可以直接修改传入的变量
        /// - 返回bool：让调用者知道是否真的发生了变化
        ///
        /// 🎉 使用这个方法的好处：
        /// 1. 性能优化：相同值不会触发不必要的UI更新
        /// 2. 代码简洁：一行代码搞定属性设置的所有逻辑
        /// 3. 统一标准：所有属性都用同样的方式处理
        /// 4. 减少bug：不会忘记调用OnPropertyChanged
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            // 先比较新旧值，如果相同就直接返回false（表示没有变化）
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            // 值不同，更新字段
            field = value;
            // 通知UI更新
            OnPropertyChanged(propertyName);
            // 返回true表示值确实发生了变化
            return true;
        }

        /// <summary>
        /// 创建RelayCommand的辅助方法 - 命令创建的"工厂"
        /// </summary>
        /// <param name="execute">命令执行的方法（按钮被点击时要做什么）</param>
        /// <param name="canExecute">判断命令是否可执行的方法（按钮是否应该启用，可选）</param>
        /// <returns>RelayCommand实例</returns>
        ///
        /// 🎯 这个方法的作用（用遥控器例子理解）：
        /// 就像给电视配遥控器：
        /// - execute参数：按下按钮后电视要做什么（换台、调音量等）
        /// - canExecute参数：什么时候按钮可以按（电视开着才能换台）
        ///
        /// 📝 使用示例：
        /// LoginCommand = CreateCommand(DoLogin, CanLogin);
        /// - DoLogin：登录的具体逻辑
        /// - CanLogin：检查用户名密码是否都填了
        ///
        /// 🎉 好处：
        /// 1. 统一创建方式：所有命令都用同样的方法创建
        /// 2. 代码简洁：一行代码创建完整的命令
        /// 3. 便于维护：修改命令逻辑只需要改一个地方
        protected RelayCommand CreateCommand(Action execute, Func<bool> canExecute = null)
        {
            return new RelayCommand(execute, canExecute);
        }

        /// <summary>
        /// 创建带参数的RelayCommand的辅助方法 - 需要传递数据的命令工厂
        /// </summary>
        /// <param name="execute">命令执行的方法（会接收一个参数）</param>
        /// <param name="canExecute">判断命令是否可执行的方法（也会接收参数，可选）</param>
        /// <returns>RelayCommand实例</returns>
        ///
        /// 🎯 什么时候用这个方法？
        /// 当你需要从界面传递数据给命令时，比如：
        /// - 删除按钮需要知道删除哪一行数据
        /// - 编辑按钮需要知道编辑哪个用户
        /// - 选择按钮需要知道选择了什么选项
        ///
        /// 📝 使用示例：
        /// DeleteCommand = CreateCommand<User>(DeleteUser, CanDeleteUser);
        /// - DeleteUser方法会接收一个User参数
        /// - CanDeleteUser方法也会接收User参数来判断是否可删除
        protected RelayCommand<T> CreateCommand<T>(Action<T> execute, Func<T, bool> canExecute = null)
        {
            return new RelayCommand<T>(execute, canExecute);
        }

        /// <summary>
        /// 创建异步RelayCommand的辅助方法 - 支持async/await的命令
        /// </summary>
        /// <param name="execute">异步执行的方法</param>
        /// <param name="canExecute">判断命令是否可执行的方法（可选）</param>
        /// <returns>RelayCommand实例</returns>
        protected RelayCommand CreateAsyncCommand(Func<Task> execute, Func<bool> canExecute = null)
        {
            return new RelayCommand(() => _ = execute(), canExecute);
        }

        #region IDisposable Support

        private bool _disposed = false;

        /// <summary>
        /// 释放资源的虚方法，子类可以重写来释放自己的资源
        /// </summary>
        /// <param name="disposing">是否正在释放托管资源</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    // 子类在这里释放自己的资源
                }

                _disposed = true;
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }

    /// <summary>
    /// RelayCommand类 - ICommand接口的简单实现，WPF命令系统的"万能适配器"
    ///
    /// 🤔 为什么需要这个类？（初学者必读）
    /// WPF设计了一个很棒的命令系统，但是有个问题：
    /// - 定义了ICommand接口（规定了命令应该有什么功能）
    /// - 但没有提供现成的实现类（就像给了你图纸但没给你成品）
    ///
    /// 所以我们需要自己实现一个，这就是RelayCommand的作用！
    ///
    /// 🎯 这个类的作用（用电器例子理解）：
    /// 就像万能插座转换器：
    /// - 你有各种电器（不同的方法：登录、保存、删除等）
    /// - 但它们的插头不一样（方法签名不同）
    /// - RelayCommand就是转换器，让所有方法都能"插"到WPF的命令系统上
    ///
    /// 🔧 具体功能：
    /// 1. 包装普通方法，让它们变成WPF命令
    /// 2. 支持启用/禁用控制（按钮什么时候可以点击）
    /// 3. 自动处理命令的生命周期
    /// 4. 与WPF的数据绑定系统完美配合
    /// </summary>
    public class RelayCommand : ICommand
    {
        // 存储要执行的方法（按钮点击时要做什么）
        private readonly Action _execute;
        // 存储判断是否可执行的方法（按钮是否应该启用）
        private readonly Func<bool> _canExecute;

        /// <summary>
        /// 构造函数 - 创建一个新的RelayCommand
        /// </summary>
        /// <param name="execute">必须提供：按钮点击时要执行的方法</param>
        /// <param name="canExecute">可选：判断按钮是否应该启用的方法</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            // ?? 是空值合并运算符，如果execute为null就抛出异常
            // 因为没有执行方法的命令是没有意义的
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// 判断命令是否可以执行 - ICommand接口要求的方法
        /// </summary>
        /// <param name="parameter">命令参数（这个版本不使用参数）</param>
        /// <returns>true表示可以执行，false表示不能执行</returns>
        ///
        /// 🎯 这个方法的作用：
        /// WPF会调用这个方法来决定绑定的控件（如按钮）是否应该启用
        ///
        /// 🔧 代码解释：
        /// _canExecute?.Invoke() ?? true
        /// - _canExecute?.Invoke()：如果有判断方法就调用它
        /// - ?? true：如果没有判断方法，默认返回true（总是可执行）
        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        /// <summary>
        /// 执行命令 - ICommand接口要求的方法
        /// </summary>
        /// <param name="parameter">命令参数（这个版本不使用参数）</param>
        ///
        /// 🎯 这个方法的作用：
        /// 当用户点击按钮时，WPF会调用这个方法来执行实际的业务逻辑
        ///
        /// 🔧 代码解释：
        /// _execute()：直接调用构造函数中传入的执行方法
        public void Execute(object parameter) => _execute();

        /// <summary>
        /// 命令可执行状态变更事件 - ICommand接口要求的事件
        ///
        /// 🎯 这个事件的作用（用交通灯例子理解）：
        /// 就像交通灯的变化通知：
        /// - 当交通状况变化时（比如用户名输入了内容）
        /// - 交通灯状态可能需要更新（按钮从灰色变为可点击）
        /// - 这个事件就是通知系统"该检查交通灯状态了"
        ///
        /// 🔧 CommandManager.RequerySuggested的作用：
        /// 这是WPF提供的全局事件，当界面状态可能发生变化时会触发
        /// 我们把自己的事件"挂靠"到这个全局事件上，实现自动更新
        ///
        /// 📝 实际效果：
        /// 当用户在文本框输入内容时，按钮的启用状态会自动更新
        /// 不需要手动调用任何方法，WPF自动处理一切！
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            // 当有人订阅这个事件时，同时订阅WPF的全局重查询事件
            add => CommandManager.RequerySuggested += value;
            // 当有人取消订阅时，也从全局事件中移除
            remove => CommandManager.RequerySuggested -= value;
        }
    }

    /// <summary>
    /// 带参数的RelayCommand类 - 需要传递数据的命令版本
    ///
    /// 🎯 什么时候需要带参数的命令？（用购物车例子理解）
    /// 想象一个购物网站：
    /// - 普通命令：点击"清空购物车"按钮，不需要知道具体信息
    /// - 带参数命令：点击"删除商品"按钮，需要知道删除哪个商品
    ///
    /// 🔧 与普通RelayCommand的区别：
    /// - RelayCommand：Action execute（不接收参数的方法）
    /// - RelayCommand<T>：Action<T> execute（接收T类型参数的方法）
    ///
    /// 📝 使用场景举例：
    /// - 删除用户：需要知道删除哪个用户ID
    /// - 编辑商品：需要知道编辑哪个商品对象
    /// - 选择选项：需要知道选择了什么值
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        // 存储要执行的方法（接收T类型参数）
        private readonly Action<T> _execute;
        // 存储判断是否可执行的方法（也接收T类型参数）
        private readonly Func<T, bool> _canExecute;

        /// <summary>
        /// 构造函数 - 创建带参数的命令
        /// </summary>
        /// <param name="execute">要执行的方法，会接收一个T类型的参数</param>
        /// <param name="canExecute">判断是否可执行的方法，也会接收T类型参数</param>
        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// 判断命令是否可执行 - 带参数版本
        /// </summary>
        /// <param name="parameter">从界面传递过来的参数</param>
        /// <returns>是否可以执行</returns>
        ///
        /// 🔧 代码解释：
        /// (T)parameter：将object类型的参数转换为T类型
        /// _canExecute?.Invoke((T)parameter)：调用判断方法，传入转换后的参数
        public bool CanExecute(object parameter) => _canExecute?.Invoke((T)parameter) ?? true;

        /// <summary>
        /// 执行命令 - 带参数版本
        /// </summary>
        /// <param name="parameter">从界面传递过来的参数</param>
        ///
        /// 🔧 代码解释：
        /// _execute((T)parameter)：调用执行方法，传入转换后的参数
        public void Execute(object parameter) => _execute((T)parameter);

        /// <summary>
        /// 命令可执行状态变更事件 - 与普通版本完全相同
        ///
        /// 🎯 为什么和普通版本一样？
        /// 因为状态变更的通知机制是相同的，不管是否带参数
        /// 都需要在适当的时候通知WPF重新检查命令状态
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
