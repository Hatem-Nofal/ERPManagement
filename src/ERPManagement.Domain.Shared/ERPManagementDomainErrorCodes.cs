namespace ERPManagement;

public static class ERPManagementDomainErrorCodes
{
    public const string ProjectCodeAlreadyExists = "ERPManagement:ProjectCodeAlreadyExists";
    public const string ProjectPlannedEndDateBeforeStartDate = "ERPManagement:ProjectPlannedEndDateBeforeStartDate";
    public const string ProjectMemberAlreadyExists = "ERPManagement:ProjectMemberAlreadyExists";
    public const string ActivityCodeAlreadyExists = "ERPManagement:ActivityCodeAlreadyExists";
    public const string ActivityProjectIsClosed = "ERPManagement:ActivityProjectIsClosed";
    public const string ActivityInvalidDuration = "ERPManagement:ActivityInvalidDuration";
    public const string ActivityInvalidProgress = "ERPManagement:ActivityInvalidProgress";
    public const string ActivityCannotBeCompleted = "ERPManagement:ActivityCannotBeCompleted";
    public const string ActivityAssignmentAlreadyExists = "ERPManagement:ActivityAssignmentAlreadyExists";
    public const string SlaPolicyCodeAlreadyExists = "ERPManagement:SlaPolicyCodeAlreadyExists";
    public const string SlaTriggerValueInvalid = "ERPManagement:SlaTriggerValueInvalid";
}
