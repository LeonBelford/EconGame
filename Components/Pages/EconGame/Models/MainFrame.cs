using System.Runtime.CompilerServices;
using ASPGame.Components.Pages.EconGame.Data;

namespace ASPGame.Components.Pages.EconGame.Models
{
    public static class Program
    {
        public static Player CalculatePlayerValues(Player p)
        {
            //calculates the employee cost
            double eCost = 0;
            double Mm = 0;
            // p.RawProfit = 0;
            p.FixCost = 0;
            foreach (var e in p.EmployeesList)
            {
                switch (e.Special)
                {
                    case Employee.Specialization.Marketing:
                        eCost += e.Selary * ((e.Level * EconGame.Data.Employee.ExpCalc(e.Exp)) * 0.80);
                        break;

                    case Employee.Specialization.Sales:
                        eCost += e.Selary * ((e.Level * EconGame.Data.Employee.ExpCalc(e.Exp)) * 0.95);
                        break;

                    case Employee.Specialization.Logistiks:
                        eCost += e.Selary * ((e.Level * EconGame.Data.Employee.ExpCalc(e.Exp)) * 0.700);
                        break;

                    case Employee.Specialization.FiBu:
                        eCost += e.Selary * ((e.Level * EconGame.Data.Employee.ExpCalc(e.Exp)) * 0.75);
                        break;
                }
                p.EmployeeCost = eCost;

                e.MoneyMaking = e.Selary * ((e.Level * EconGame.Data.Employee.ExpCalc(e.Exp)*0.90));
                Mm += e.MoneyMaking;
                p.Income = Mm;

            }
            p.EmployeeCount = p.EmployeesList.Count();
            p.FixCost = p.EmployeeCost + p.FixCost + p.SocialCost;
            p.SocialCost = p.EmployeesList.Count() * 90;
            p.RawProfit = p.Income - p.FixCost ;
            p.Money += p.RawProfit ;

            return p;
        }
    }



}