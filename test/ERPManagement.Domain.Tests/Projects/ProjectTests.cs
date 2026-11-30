using System;
using ERPManagement.Projects;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace ERPManagement.Projects;

public class ProjectTests
{
    [Fact]
    public void Should_normalize_the_project_code_and_dates()
    {
        var project = new Project(Guid.NewGuid(), " prj-001 ", "Implementation", new DateTime(2026, 12, 1, 14, 0, 0), new DateTime(2026, 12, 2, 7, 0, 0), Guid.NewGuid(), ProjectPriority.High, ProjectStatus.Draft);

        project.Code.ShouldBe("PRJ-001");
        project.StartDate.ShouldBe(new DateTime(2026, 12, 1));
        project.PlannedEndDate.ShouldBe(new DateTime(2026, 12, 2));
    }

    [Fact]
    public void Should_reject_an_end_date_before_the_start_date()
    {
        Should.Throw<BusinessException>(() => new Project(Guid.NewGuid(), "PRJ-001", "Implementation", new DateTime(2026, 12, 2), new DateTime(2026, 12, 1), Guid.NewGuid(), ProjectPriority.High, ProjectStatus.Draft))
            .Code.ShouldBe(ERPManagementDomainErrorCodes.ProjectPlannedEndDateBeforeStartDate);
    }
}
