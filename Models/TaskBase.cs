using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;    
using System.Text.Json.Serialization;
using TaskPlanner.Cursovaya;
using System.Threading.Tasks;

namespace Task_Planner.Cursovaya
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(SimpleTask), typeDiscriminator: "simple")]
    [JsonDerivedType(typeof(RecurringTask), typeDiscriminator: "recurring")]
    public abstract class TaskBase
    {
        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название задачи не может быть пустым.");
                _title = value.Trim();
            }
        }

        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; } = DateTime.Today;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        [JsonInclude]public bool IsCompleted { get; protected set; }

        public abstract string TaskTypeDisplay { get; }
        public virtual string StatusDisplay => IsCompleted ? "Выполнено" : "В работе";

        public abstract void ToggleStatus();
    }
}
