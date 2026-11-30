using System;
using ERPManagement.Activities;
using Shouldly;
using Xunit;

namespace ERPManagement.Activities;

public class ProjectActivityTests
{
    [Fact]
    public void Should_skip_friday_and_saturday_when_calculating_working_days()
    {
        ProjectActivity.CalculateDueDate(new DateTime(2026, 12, 3, 9, 0, 0), 1, ActivityDurationUnit.WorkingDays)
            .ShouldBe(new DateTime(2026, 12, 6, 9, 0, 0));
    }
}
