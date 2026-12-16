using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Planner.Cursovaya
{
    public class SimpleTask : TaskBase
    {
        public override string TaskTypeDisplay => "Обычная";

        public override void ToggleStatus()
        {
           IsCompleted = !IsCompleted;
        }
    }
}

