using System.Security.Cryptography.X509Certificates;

namespace  ASPGame.Components.Pages.EconGame.Data
{
    public class Employee
    {
        public Specialization Special { get; set; }
        public Expirience Exp { get; set; }
        public int Level { get; set; }
        public double Selary { get; set; }

        public enum Specialization
        {
            Marketing,
            Sales,
            Logistiks,
            FiBu,
        }
        public enum Expirience
        {
            Junior,
            Manager,
            Senior, 
            Spitzi
        }
    }
}