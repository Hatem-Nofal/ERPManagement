namespace ERPManagement.Permissions;

public static class ERPManagementPermissions
{
    public const string GroupName = "ERPManagement";

    public static class Projects
    {
        public const string Default = GroupName + ".Projects";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string ManageMembers = Default + ".ManageMembers";
        public const string Complete = Default + ".Complete";
        public const string Reopen = Default + ".Reopen";
    }
}
