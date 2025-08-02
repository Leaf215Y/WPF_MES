using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model;
using WPF_MVVM_Test.Services;

namespace WPF_MVVM_Test.MVVM_ViewModel
{
    public class MesAiChatViewModel : BaseViewModel
    {
        private readonly MesAiService _mesAiService;
        private string _currentMessage = string.Empty;
        private bool _isAiTyping = false;
        private ChatMessage? _currentAiMessage;

        public MesAiChatViewModel()
        {
            _mesAiService = new MesAiService();
            ChatMessages = new ObservableCollection<ChatMessage>();
            
            SendMessageCommand = CreateCommand(ExecuteSendMessage, () => CanSendMessage);
            ClearChatCommand = CreateCommand(ExecuteClearChat);

            AddWelcomeMessage();
        }

        public ObservableCollection<ChatMessage> ChatMessages { get; }

        public string CurrentMessage
        {
            get => _currentMessage;
            set 
            { 
                SetProperty(ref _currentMessage, value);
                OnPropertyChanged(nameof(CanSendMessage));
            }
        }

        public bool IsAiTyping
        {
            get => _isAiTyping;
            set 
            { 
                SetProperty(ref _isAiTyping, value);
                OnPropertyChanged(nameof(CanSendMessage));
            }
        }

        public bool CanSendMessage => !string.IsNullOrWhiteSpace(CurrentMessage) && !IsAiTyping;

        public ICommand SendMessageCommand { get; }
        public ICommand ClearChatCommand { get; }

        private void AddWelcomeMessage()
        {
            ChatMessages.Add(new ChatMessage
            {
                Content = "您好！我是MES智能助手，专门为您的制造执行系统提供智能支持。有什么可以帮助您的吗？",
                IsUser = false,
                Timestamp = DateTime.Now
            });
        }

        private void ExecuteClearChat()
        {
            ChatMessages.Clear();
            AddWelcomeMessage();
        }

        private async void ExecuteSendMessage()
        {
            if (string.IsNullOrWhiteSpace(CurrentMessage) || IsAiTyping)
                return;

            var userMessage = CurrentMessage.Trim();
            CurrentMessage = string.Empty;

            // 添加用户消息
            ChatMessages.Add(new ChatMessage
            {
                Content = userMessage,
                IsUser = true,
                Timestamp = DateTime.Now
            });

            // 设置AI正在输入状态
            IsAiTyping = true;

            // 创建AI消息占位符
            _currentAiMessage = new ChatMessage
            {
                Content = "正在思考中...",
                IsUser = false,
                Timestamp = DateTime.Now
            };

            ChatMessages.Add(_currentAiMessage);
            
            // 强制更新UI
            OnPropertyChanged(nameof(ChatMessages));

            try
            {
                System.Diagnostics.Debug.WriteLine($"发送MES AI消息: {userMessage}");
                
                var request = new MesAiRequest
                {
                    Content = userMessage
                };

                // 设置超时 - 增加到10分钟
                var timeoutTask = Task.Delay(600000); // 10分钟 = 600000毫秒
                var requestTask = _mesAiService.SendMessageAsync(
                    request,
                    OnDataReceived,
                    OnCompleted,
                    OnError
                );
                
                // 等待请求完成或超时
                if (await Task.WhenAny(requestTask, timeoutTask) == timeoutTask)
                {
                    // 请求超时
                    System.Diagnostics.Debug.WriteLine("MES AI请求超时");
                    OnError(new TimeoutException("请求超时，服务器响应时间过长。"));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"发送MES AI消息异常: {ex}");
                OnError(ex);
            }
        }

        private void OnDataReceived(string data)
        {
            // 确保在UI线程上执行
            Application.Current.Dispatcher.Invoke(() =>
            {
                System.Diagnostics.Debug.WriteLine($"收到MES AI回复: '{data}'");
                
                if (_currentAiMessage != null)
                {
                    if (!string.IsNullOrWhiteSpace(data))
                    {
                        // 直接更新当前消息内容
                        _currentAiMessage.Content = data;
                        
                        // 强制通知UI更新
                        OnPropertyChanged(nameof(ChatMessages));
                        
                        System.Diagnostics.Debug.WriteLine("MES AI消息已更新");
                    }
                    else
                    {
                        _currentAiMessage.Content = "抱歉，我暂时无法回答这个问题。";
                        OnPropertyChanged(nameof(ChatMessages));
                    }
                }
            });
        }

        private void OnCompleted()
        {
            // 确保在UI线程上执行
            Application.Current.Dispatcher.Invoke(() =>
            {
                IsAiTyping = false;
                System.Diagnostics.Debug.WriteLine("MES AI响应完成");
            });
        }

        private void OnError(Exception ex)
        {
            // 确保在UI线程上执行
            Application.Current.Dispatcher.Invoke(() =>
            {
                IsAiTyping = false;
                
                if (_currentAiMessage != null)
                {
                    _currentAiMessage.Content = $"抱歉，发生了错误：{ex.Message}";
                    OnPropertyChanged(nameof(ChatMessages));
                }
                
                System.Diagnostics.Debug.WriteLine($"MES AI错误: {ex.Message}");
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _mesAiService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
