using System.Data;
using Npgsql;

namespace Infrastructure.Service;

public class EnrollmentService : IEnrollmentService
{
    private const string con =
        $@"Host=localhost;Port=5432;Username=postgres;Database=adonethome2;Password=12345";

    public void EnrollStudent(int studentId, int courseId)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            string sql =
                @$"Insert into enrollments (Enrollmentid, courseid, enrolledat, ispaid)
            Values (@studentId, @courseId, @enrolledAt, @isPaid)";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("studentId", studentId);
                command.Parameters.AddWithValue("courseId", courseId);
                command.Parameters.AddWithValue("enrolledAt", DateTime.UtcNow);
                command.Parameters.AddWithValue("isPaid", false);
            }
        }
    }

    public List<Enrollment> GetAllEnrollments()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();

        var cmd = @$"select * from Enrollments";

        var adapter = new NpgsqlDataAdapter(cmd, connection);
        var dataset = new DataSet();
        adapter.Fill(dataset);
        var enrollments = dataset.Tables[0];
        var enrollmentList = new List<Enrollment>();
        foreach (DataRow row in enrollments.Rows)
        {
            enrollmentList.Add(new Enrollment { Id = row.Field<int>("id") });
        }
        return enrollmentList;
    }

    public void DeleteEnrollment(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            var cmd = new NpgsqlCommand(@$"delete from enrollments Where id=@id", connection);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }
    public void GetGroupCourse()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(@$"select c.title, Count(e.studentid) as Count from enrollments e   Left join course c on c.id=e.courseid Group by c.title Order by c.title", connection);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet);
            DataTable table = dataSet.Tables[0];
            foreach (DataRow row in table.Rows)
            {
                System.Console.WriteLine($"{row["Title"]}\t\t{row["Count"]}");
            }
        }
    }
    public void GetAverageCourse()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            using var cmd = new NpgsqlCommand("select avg(c.price) from courses c join enrollments e on c.id = e.courseid", connection);
            var a = cmd.ExecuteScalar();
            var courseavg=Convert.ToDecimal(a);
            System.Console.WriteLine(courseavg);
        }
    }
    public List<Student> GetStudentNotCourse()
    {using var connection =new NpgsqlConnection(con);
      var adapter= new NpgsqlDataAdapter(@$"select * from students Where id not in(select studentid from enrollments)",connection);
   
        var dataset = new DataSet();
        adapter.Fill(dataset);
        var notcourses = dataset.Tables[0];
        var notcourseList = new List<Student>();
        foreach (DataRow row in notcourses.Rows)
        {
            notcourseList.Add(
                new Student
                {
                    Id = row.Field<int>("id"),
                    FullName = row.Field<string>("fullname")!,
                    Email = row.Field<string>("email"),
                    BirthDate = row.Field<DateTime>("birthDate"),
                }
            );
        }
        return notcourseList;
    }
}
