using System.Data;
using System.Data.Common;
using Npgsql;

public class CourseService : ICourseService
{
    private const string con =
        $@"Host=localhost;Port=5432;Username=postgres;Database=adonethome2;Password=12345";

    public void AddCourse(Course course)
    {
        using var connection = new NpgsqlConnection(con);
        {
            connection.Open();
            var cmd = new NpgsqlCommand(
                @$"insert into courses (title,price,durationweeks) values(@title,@price,@durationweeks)",
                connection
            );
            cmd.Parameters.AddWithValue("fullname", course.Title);
            cmd.Parameters.AddWithValue("email", course.Price);
            cmd.Parameters.AddWithValue("birthdate", course.DurationWeeks);

            cmd.ExecuteNonQuery();
        }
    }

    public List<Course> GetAllCourses()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();

        var cmd = @$"select * from courses";

        var adapter = new NpgsqlDataAdapter(cmd, connection);
        var dataset = new DataSet();
        adapter.Fill(dataset);
        var courses = dataset.Tables[0];
        var courseList = new List<Course>();
        foreach (DataRow row in courses.Rows)
        {
            courseList.Add(
                new Course
                {
                    Id = row.Field<int>("id"),
                    Title = row.Field<string>("title")!,
                    Price = row.Field<decimal>("price"),
                    DurationWeeks = row.Field<int>("durationweeks"),
                }
            );
        }
        return courseList;
    }

    public void UpdateCourse(Course course)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            var cmd = new NpgsqlCommand(
                @$"Update courses Set title=@title,price=@price,durationweeks=@durationweeks Where id=@id",
                connection
            );
            cmd.Parameters.AddWithValue("fullname", course.Title);
            cmd.Parameters.AddWithValue("email", course.Price);
            cmd.Parameters.AddWithValue("birthdate", course.DurationWeeks);
            cmd.ExecuteNonQuery();
        }
    }

    public void DeleteCourse(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        {
            var cmd = new NpgsqlCommand(@$"delete from courses Where id=@id", connection);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public Course GetCourseById(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();

        var cmd = $"Select * from courses Where id = {id}";
        var adapter = new NpgsqlDataAdapter(cmd, connection);
        var dataset = new DataSet();

        adapter.Fill(dataset);

        if (dataset.Tables[0].Rows.Count == 0)
            return null;

        var row = dataset.Tables[0].Rows[0];

        return new Course
        {
            Id = row.Field<int>("id"),
            Title = row.Field<string>("title")!,
            Price = row.Field<decimal>("price"),
            DurationWeeks = row.Field<int>("durationweeks"),
        };
    }
    public Course GetMaxCoursefrompPrice()
    {
        using var connection=new NpgsqlConnection(con);
        connection.Open();
        {
            using var cmd=new NpgsqlCommand(@$"select * from courses Where price=(select Max(price) from courses)",connection);
            using var reader=cmd.ExecuteReader();
         var maxcourse= new Course {
            Id=reader.GetInt32(0),
            Title=reader.GetString(1),
            Price=reader.GetDecimal(2),
            DurationWeeks=reader.GetInt32(3)
         };
         return maxcourse;
        }
    }
    
}
