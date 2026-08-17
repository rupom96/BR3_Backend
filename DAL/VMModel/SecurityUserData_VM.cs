namespace DAL.VMModel
{
    public class SecurityUserData_VM
    {
        public int SecurityUserId { get; set; }
        public long DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public long LevelId { get; set; }
        public string? LevelName { get; set; }
        public string? UserName { get; set; }
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? EmailAddress { get; set; }
        public string? Active { get; set; }
        public DateTime InitiationDate { get; set; }
        public DateTime DateOfEntry { get; set; }
        public double? PasswordResetDays { get; set; }
        public DateTime? LastPasswordChangeDate { get; set; }
        public string? FirstLogin { get; set; }
        public long? SecretQuestionId { get; set; }
        public string? SecretAnswer { get; set; }
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public long? EntryBy { get; set; }
        public int EmployeeId { get; set; }
        public int BuyerId { get; set; }
        public bool? UserSpecificPermission { get; set; }
        public bool IsAllowed { get; set; }
        public string? Message { get; set; }
        public long? LanguageId { get; set; }

        public int JobType_PageId { get; set; }
        public string? JobType_PageName { get; set; }

        public string? Phone { get; set; }
        public string? Phone2 { get; set; }
        public string? UserToken { get; set; }
 




    }
}
