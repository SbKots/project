using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace tasklists.Models
{
    // TaskItem ПРЕДСТАВЛЯЕТ ОДНУ ЗАДАЧУ
    public class TaskItem : INotifyPropertyChanged
    {
        // ПРИВАТНЫЕ ПОЛЯ для хранения значений
        private string? _title;
        private string? _description;
        private bool _isCompleted;

        // 1. НАЗВАНИЕ ЗАДАЧИ - публичное свойство
        public string? Title
        {
            get => _title;                    // Прочитать значение
            set
            {
                if (_title != value)          // Если значение изменилось
                {
                    _title = value;           // Сохранить новое значение
                    OnPropertyChanged();      // Сообщить UI об изменении
                }
            }
        }

        // 2. ОПИСАНИЕ ЗАДАЧИ
        public string? Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }
        
        // 3. СТАТУС ВЫПОЛНЕНИЯ (ГАЛОЧКА)
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                }
            }
        }

        // КОНСТРУКТОР - создает новую задачу
        public TaskItem(string title = "", string description = "")
        {
            Title = title;          // Устанавливаем название
            Description = description; // Устанавливаем описание
            IsCompleted = false;    // По умолчанию не выполнена

        }

        // Для отображения в списке (опционально)
        public override string? ToString() => Title;

        // === КРИТИЧЕСКО ВАЖНАЯ ЧАСТЬ ===

        // СОБЫТИЕ - UI подписывается на него, чтобы знать об изменениях
        public event PropertyChangedEventHandler? PropertyChanged;

        // МЕТОД для вызова события
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}