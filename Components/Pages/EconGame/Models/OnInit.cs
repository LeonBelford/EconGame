using ASPGame.Components.Pages.EconGame.Data;
namespace ASPGame.Components.Pages.EconGame.Models
{
    public static class InitGameValues
    {
        public static Player OnInit(Player p)
        {
            if (p.Money < 0)
            {
                //intits some game values for game to start. 
                // further calculations will be done in coming Methods
                p.Id = 1;
                p.Money = 15000;
                p.FixCost = 250;

                p.EmployeesList.Add(new Employee
                {
                    Special = Employee.Specialization.Sales,
                    Level = 2,
                    Exp = Employee.Expirience.Junior,
                    Selary = 300
                });
                p.EmployeesList.Add(new Employee
                {
                    Special = Employee.Specialization.Logistiks,
                    Level = 1,
                    Exp = Employee.Expirience.Junior,
                    Selary = 150
                });
                p.EmployeesList.Add(new Employee
                {
                    Special = Employee.Specialization.FiBu,
                    Level = 2,
                    Exp = Employee.Expirience.Manager,
                    Selary = 350
                });
                p.EmployeeCount = p.EmployeesList.Count();
                p.Income = 1500;
            }
            return p;
        }
    }
}