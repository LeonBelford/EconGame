using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace ASPGame.Components.Pages.EconGame.Data
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public Specialization Special { get; set; }
        public Expirience Exp { get; set; }
        public int Level { get; set; }
        public double Selary { get; set; }
        public double MoneyMaking { get; set; }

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

        public static int ExpCalc(Expirience e)
        {
            int eVal;

            switch (e)
            {
                case Expirience.Junior:
                    eVal = 10;
                    break;

                case Expirience.Manager:
                    eVal = 18;
                    break;

                case Expirience.Senior:
                    eVal = 25;
                    break;

                case Expirience.Spitzi:
                    eVal = 32;
                    break;
                default:
                    eVal = 5;
                    break;
            }
            return eVal;
        }
    }
}