using System.ComponentModel.DataAnnotations;
using ASPGame.Components.Pages.EconGame.Data;
namespace ASPGame.Components.Pages.EconGame.Data
{
    public class Player
    {
        [Key]
        public int Id { get; set; }
        public string CompanyName { get; set; } = "Antifa GmbH & Co. KG";  
        public double Money { get; set; }
        public double Income { get; set; }
        public double RawProfit { get; set; }
        public double FixCost { get; set; }
        public double SocialCost { get; set; }
        public double EmployeeCost { get; set; }
        public int EmployeeCount { get; set; }
        public List<Employee> EmployeesList { get; set; } = new();
    }
}