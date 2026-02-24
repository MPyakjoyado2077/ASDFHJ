using System.Data;
using Npgsql;

public class StudentService : IStudentService
{
    private const string con =
        $@"Host=localhost;Port=5432;Username=postgres;Database=adonethome2;Password=12345";

    public void AddStudent(Student student)
    {
        using var connection = new NpgsqlConnection(con);
        {
            connection.Open();
            var cmd = new NpgsqlCommand(
                @$"insert into students (fullname,email,birthdate) values(@fullname,@email,@birthdate)",
                connection
            );
            cmd.Parameters.AddWithValue("fullname", student.FullName);
            cmd.Parameters.AddWithValue("email", student.Email);
            cmd.Parameters.AddWithValue("birthdate", student.BirthDate);

            cmd.ExecuteNonQuery();
        }
    }

    public List<Student> GetAllStudents()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();

        var cmd = @$"select * from students";

        var adapter = new NpgsqlDataAdapter(cmd, connection);
        var dataset = new DataSet();
        adapter.Fill(dataset);
        var students = dataset.Tables[0];
        var studentList = new List<Student>();
        foreach (DataRow row in students.Rows)
        {
            studentList.Add(
                new Student
                {
                    Id = row.Field<int>("id"),
                    FullName = row.Field<string>("fullname")!,
                    Email = row.Field<string>("email"),
                    BirthDate = row.Field<DateTime>("birthDate"),
                }
            );
        }
        return studentList;
    }

    public void UpdateStudent(Student student)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            var cmd = new NpgsqlCommand(
                @$"Update students Set fullname=@fullname,email=@email,birthdate=@birthdate Where id=@id",
                connection
            );
            cmd.Parameters.AddWithValue("fullname", student.FullName);
            cmd.Parameters.AddWithValue("email", student.Email);
            cmd.Parameters.AddWithValue("birthdate", student.BirthDate);
            cmd.ExecuteNonQuery();
        }
    }

    public void DeleteStudent(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            var cmd = new NpgsqlCommand(@$"delete from students Where id=@id", connection);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public Student GetStudentById(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();

        var cmd = $"Select * from students Where id = {id}";
        var adapter = new NpgsqlDataAdapter(cmd, connection);
        var dataset = new DataSet();

        adapter.Fill(dataset);

        if (dataset.Tables[0].Rows.Count == 0)
            return null;

        var row = dataset.Tables[0].Rows[0];

        return new Student
        {
            Id = row.Field<int>("id"),
            FullName = row.Field<string>("fullname")!,
            Email = row.Field<string>("email"),
            BirthDate = row.Field<DateTime>("birthdate"),
        };
    }
}
