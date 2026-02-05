using Microsoft.Data.SqlClient;
using MVCDemo.Models;
namespace MVCDemo.Models
{
    public class StudentViewModel
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=LabDB;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False";


        //get all student data
        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>();




            SqlConnection connection =
                new SqlConnection(connectionString);
            connection.Open();




            SqlCommand command =
                new SqlCommand("select * from Student", connection);



            SqlDataReader reader = command.ExecuteReader();



            while(reader.Read())
            {
                Student student = new Student();

                student.No = Convert.ToInt32(reader["No"]);
                student.Name = reader["Name"].ToString();
                student.Address = reader["Address"].ToString();
                student.Email = reader["Email"].ToString();
                student.Age = Convert.ToInt32(reader["Age"]);

                students.Add(student);
           }
            connection.Close();

            return students;
        }


        //get student by particular id
        public Student GetStudent(int No)
        {
            List<Student> students = GetStudents();

            Student filteredStudent = (from student in students
                                       where student.No == No
                                       select student).First();


            return filteredStudent;
        }



        //add student to db
        public int  AddStudent(Student student)
        {
            SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();


            string queryFormat = "insert into Student(Name, Address, Age, Email,IsEmailValidated) values('{0}','{1}',{2},'{3}','{4}')";

            string query = string.Format(queryFormat,
                                                student.Name,
                                                student.Address,
                                                student.Age,
                                                student.Email,
                                                false);

            SqlCommand command = new SqlCommand(query, connection);
            int rowsAffected = command.ExecuteNonQuery();
            connection.Close();
            return rowsAffected;
        }


        //update student data
        public int UpdateStudent(Student student)
        {
            SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();


            string queryFormat = "update Student set Name ='{0}',Address= '{1}', Age={2},Email='{3}' where No = {4}";

            string query = string.Format(queryFormat,
                                                student.Name,
                                                student.Address,
                                                student.Age,
                                                student.Email,
                                                student.No);

            SqlCommand command = new SqlCommand(query, connection);
            int rowsAffected = command.ExecuteNonQuery();
            connection.Close();
            return rowsAffected;
        }


        //remove student from DB
        public int RemoveStudent(int No)
        {
            SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();


            string queryFormat = "delete from Student where No = {0}";

            string query = string.Format(queryFormat,No);

            SqlCommand command = new SqlCommand(query, connection);
            int rowsAffected = command.ExecuteNonQuery();

            connection.Close();
            return rowsAffected;
        }

    }






}
