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

    public static class Activities
    {
        public const string Default = GroupName + ".Activities";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Assign = Default + ".Assign";
        public const string UpdateProgress = Default + ".UpdateProgress";
        public const string Complete = Default + ".Complete";
        public const string ViewAll = Default + ".ViewAll";
    }
    public static class SlaPolicies
    {
        public const string Default = GroupName + ".SlaPolicies";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Manage = Default + ".Manage";
    }
}
