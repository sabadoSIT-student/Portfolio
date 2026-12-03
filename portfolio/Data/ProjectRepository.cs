
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // GET ALL PROJECTS
    public async Task<List<Project>> GetAllAsync()
    {
        var projects = new List<Project>();

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT project_id, course_id,
                   title, description, video_url
            FROM portfolio.project
            ORDER BY project_id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            projects.Add(new Project
            {
                ProjectId = reader.GetInt64(0),
                CourseId = reader.GetInt64(1),
                Title = reader.GetString(2),
                Description = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),
                VideoUrl = reader.IsDBNull(4)
                    ? null
                    : reader.GetString(4)
            });
        }

        return projects;
    }

    // GET PROJECT BY ID
    public async Task<Project?> GetByIdAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT project_id, course_id,
                   title, description, video_url
            FROM portfolio.project
            WHERE project_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Project
        {
            ProjectId = reader.GetInt64(0),
            CourseId = reader.GetInt64(1),
            Title = reader.GetString(2),
            Description = reader.IsDBNull(3)
                ? null
                : reader.GetString(3),
            VideoUrl = reader.IsDBNull(4)
                ? null
                : reader.GetString(4)
        };
    }

    // ADD PROJECT
    public async Task AddAsync(Project project)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            INSERT INTO portfolio.project
                (course_id, title, description, video_url)
            VALUES
                (@courseId, @title, @description, @videoUrl);";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "courseId", project.CourseId);

        command.Parameters.AddWithValue(
            "title", project.Title);

        command.Parameters.AddWithValue(
            "description",
            (object?)project.Description ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "videoUrl",
            (object?)project.VideoUrl ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    // UPDATE PROJECT
    public async Task UpdateAsync(Project project)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            UPDATE portfolio.project
            SET course_id = @courseId,
                title = @title,
                description = @description,
                video_url = @videoUrl
            WHERE project_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "id", project.ProjectId);

        command.Parameters.AddWithValue(
            "courseId", project.CourseId);

        command.Parameters.AddWithValue(
            "title", project.Title);

        command.Parameters.AddWithValue(
            "description",
            (object?)project.Description ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "videoUrl",
            (object?)project.VideoUrl ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    // DELETE PROJECT
    public async Task DeleteAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            DELETE FROM portfolio.project
            WHERE project_id = @id;";

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await command.ExecuteNonQueryAsync();
    }
}
