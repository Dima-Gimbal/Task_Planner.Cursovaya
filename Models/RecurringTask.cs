using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_Planner.Cursovaya;

namespace TaskPlanner.Cursovaya;

public class RecurringTask : TaskBase
{
    public int IntervalDays { get; set; } = 7;

    public override string TaskTypeDisplay => "Повторяющаяся";

    public override void ToggleStatus()
    {
        DueDate = DueDate.AddDays(IntervalDays);
    }
}

