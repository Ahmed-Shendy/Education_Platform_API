namespace Education_Platform.Entity.User;

public static class DefaultRoles
{
    public const string Teacher = nameof(Teacher);
    public const string TeacherRoleId = "92b75286-d8f8-4061-9995-e6e23ccdee94";
    public const string TeacherRoleConcurrencyStamp = "f51e5a91-bced-49c2-8b86-c2e170c0846c";

    public const string Admin = nameof(Admin);
    public const string AdminRoleId = "08badfdc-a143-404f-81b4-255154b3c487";
    public const string AdminRoleConcurrencyStamp = "c1509b59-0c3e-44a0-b19e-a572797819cd";

    public const string Parent = nameof(Parent);
    public const string ParentId = "f78b99da-c771-4b4a-8c85-e83079dc228c";
    public const string ParentRoleConcurrencyStamp = "4f98002a-a963-4043-a4e5-100592050714";


    public const string Student = nameof(Student);
    public const string StudentRoleId = "9eaa03df-8e4f-4161-85de-0f6e5e30bfd4";
    public const string StudentRoleConcurrencyStamp = "5ee6bc12-5cb0-4304-91e7-6a00744e042a";
}