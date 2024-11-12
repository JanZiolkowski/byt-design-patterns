namespace DesignPattern.Adapter
{
    /**
     * The 3rd party Service, that cannot be used directly without having compatible interface.
     */
    public class BillingSystem
    {
        public void ProcessSalary(List<Employee> listEmployee)
        {
            foreach (Employee employee in listEmployee)
            {
                Console.WriteLine("Rs." + employee.Salary + " Salary Credited to " + employee.Name + " Account");
            }
        }
    }
}
