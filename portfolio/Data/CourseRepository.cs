
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class CourseRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public CourseRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // GET ALL COURSES
    public async Task<List<Course>> GetAllAsync()
    {
        var courses = new List<Course>();

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT course_id, course_code,
                   course_name, description
            FROM portfolio.course
            ORDER BY course_id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            courses.Add(new Course
            {
                CourseId = reader.GetInt64(0),
                CourseCode = reader.GetString(1),
                CourseName = reader.GetString(2),
                Description = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3)
            });
        }

        return courses;
    }

    // GET COURSE BY ID
    public async Task<Course?> GetByIdAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT course_id, course_code,
                   course_name, description
            FROM portfolio.course
            WHERE course_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Course
        {
            CourseId = reader.GetInt64(0),
            CourseCode = reader.GetString(1),
            CourseName = reader.GetString(2),
            Description = reader.IsDBNull(3)
                ? null
                : reader.GetString(3)
        };
    }

    // ADD COURSE
    public async Task AddAsync(Course course)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            INSERT INTO portfolio.course
                (course_code, course_name, description)
            VALUES
                (@code, @name, @description);";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "code", course.CourseCode);

        command.Parameters.AddWithValue(
            "name", course.CourseName);

        command.Parameters.AddWithValue(
            "description",
            (object?)course.Description ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    // UPDATE COURSE
    public async Task UpdateAsync(Course course)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            UPDATE portfolio.course
            SET course_code = @code,
                course_name = @name,
                description = @description
            WHERE course_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "id", course.CourseId);

        command.Parameters.AddWithValue(
            "code", course.CourseCode);

        command.Parameters.AddWithValue(
            "name", course.CourseName);

        command.Parameters.AddWithValue(
            "description",
            (object?)course.Description ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    // DELETE COURSE
    public async Task DeleteAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            DELETE FROM portfolio.course
            WHERE course_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await command.ExecuteNonQueryAsync();
    }
}
