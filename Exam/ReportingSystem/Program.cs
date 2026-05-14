using Microsoft.Data.SqlClient;
using System.Data;

namespace ReportingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SqlConnection sqlConnection = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=ReportingSystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

            SqlCommand allStudentsCommand = new SqlCommand("SELECT * FROM Students", sqlConnection);
            allStudentsCommand.CommandType = CommandType.Text;

            SqlCommand greaterThan3GPAStudentsCommand = new SqlCommand("SELECT * FROM Students WHERE gpa > @gpa", sqlConnection);
            greaterThan3GPAStudentsCommand.CommandType = CommandType.Text;

            SqlParameter gpaParameter = new SqlParameter()
            {
                ParameterName = "@gpa",
                SqlDbType = SqlDbType.Float,
                Value = 3.0
            };

            greaterThan3GPAStudentsCommand.Parameters.Add(gpaParameter);

            sqlConnection.Open();

            int totalStudents = 0;

            SqlDataReader reader = allStudentsCommand.ExecuteReader();
            while (reader.Read())
            {
                totalStudents += 1;
                Console.WriteLine($"ID: {reader["id"]}, Name: {reader["name"]}, GPA: {reader["gpa"]}, Department: {reader["department"]}");
            }

            sqlConnection.Close();


            sqlConnection.Open();

            SqlDataReader reader2 = greaterThan3GPAStudentsCommand.ExecuteReader();
            
            Console.WriteLine("\nStudents have gpa grater than 3.0");

            while (reader2.Read())
            {
                Console.WriteLine($"ID: {reader2["id"]}, Name: {reader2["name"]}");
            }

            sqlConnection.Close();

            Console.WriteLine($"\nTotal Students: {totalStudents}");
        }
    }
}
