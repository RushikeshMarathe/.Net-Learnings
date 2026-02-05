using Microsoft.Data.SqlClient;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int No { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public int Age { get; set; }

        public string Address { get; set; }
    }




    public class EmpDAL
    {
        public List<Employee> getEmps()
        {
            List<Employee> emps = new List<Employee>();

            SqlConnection connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=Abhijit;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False");
            connection.Open();

            string query = "select * from Employee";

            SqlCommand cmd = new SqlCommand(query,connection);

            SqlDataReader reader = cmd.ExecuteReader();

           


            while (reader.Read())
            {
                Employee emp = new Employee();
                emp.No = Convert.ToInt32(reader["No"]);
                emp.FirstName = reader["FirstName"].ToString();
                emp.LastName = reader["LastName"].ToString();
                emp.Age = Convert.ToInt32(reader["Age"]);
                emp.Address = reader["Address"].ToString();

                emps.Add(emp);
            }

            reader.Close();
            connection.Close();

            return emps;
                
        }
    }
}
