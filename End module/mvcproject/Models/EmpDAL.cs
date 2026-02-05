using static System.Runtime.InteropServices.JavaScript.JSType;

using Microsoft.Data.SqlClient;
namespace mvcproject.Models
{
    public class EmpDAL
    {

        string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog = IACSDDB; Integrated Security = True;";

        public List<Employee> getAllemp()
        {
            List<Employee> employees = new List<Employee>();

            SqlConnection connection=new SqlConnection(connectionstring);
            connection.Open();
           SqlCommand command=new SqlCommand("select * from employee", connection);
            SqlDataReader reader=command.ExecuteReader();
            while (reader.Read())
            {
                Employee employee = new Employee();
                employee.empid = Convert.ToInt32(reader["empid"]);
                employee.name = reader["name"].ToString();
                employee.age = Convert.ToInt32(reader["age"]);
                employee.address = reader["address"].ToString();

                employees.Add(employee);
            }
            return employees;

             

        }


   }
}
