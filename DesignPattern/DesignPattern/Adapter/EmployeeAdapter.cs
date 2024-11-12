// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    /*
     * The Adapter class, that is able to work with both the client and the third party service.
     */
    public class EmployeeAdapter : ITarget
    {
        /*
         * Adaptee -> reference to service
         */
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesDataAs2DimentionalArray)
        {
            List<Employee> employees = new List<Employee>();
            for (int i = 0; i < employeesDataAs2DimentionalArray.GetLength(0); i++)
            {
                Employee employee = new Employee(int.Parse(employeesDataAs2DimentionalArray[i, 0]),
                    employeesDataAs2DimentionalArray[i, 1], employeesDataAs2DimentionalArray[i, 2],
                    decimal.Parse(employeesDataAs2DimentionalArray[i, 3]));
                employees.Add(employee);
            }
            thirdPartyBillingSystem.ProcessSalary(employees);
        }
    }
}
