namespace DAL.Models
{
    public class AllCompany
    {
        public int AllCompanyId { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? ContactPerson { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public int CountryId { get; set; }
        public string? Fax { get; set; }
        public string? Phone { get; set; }
        public string? CellPhone { get; set; }
        public string? Email { get; set; }
        public int CompanyId { get; set; }
        public DateTime DateOfEntry { get; set; }
        public int EnteredBy { get; set; }
        public int SisterConcern { get; set; }

    }
}
