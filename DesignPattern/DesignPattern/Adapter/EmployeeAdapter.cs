// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
            List<Employee> listEmployee = new List<Employee>();
            for (int i = 0; i < employeesArray.GetLength(0); i++)
            {
                int id = Int32.Parse(employeesArray[i, 0]);
                string name = employeesArray[i, 1];
                string designation = employeesArray[i, 2];
                decimal salary = Decimal.Parse(employeesArray[i, 3]);
                Employee employee = new(id, name, designation, salary);
                listEmployee.Add(employee);
            }
            thirdPartyBillingSystem.ProcessSalary(listEmployee);
        }
    }
}
