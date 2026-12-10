
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectImageRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // GET ALL IMAGES FOR A PROJECT
    public async Task<List<ProjectImage>> GetByProjectIdAsync(long projectId)
    {
        var images = new List<ProjectImage>();

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT image_id, project_id, image_url
            FROM portfolio.project_image
            WHERE project_id = @project_id
            ORDER BY image_id;";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("project_id", projectId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            images.Add(new ProjectImage
            {
                ImageId = reader.GetInt64(0),
                ProjectId = reader.GetInt64(1),
                ImageUrl = reader.GetString(2)
            });
        }

        return images;
    }

    // GET ONE IMAGE BY ID
    public async Task<ProjectImage?> GetByIdAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            SELECT image_id, project_id, image_url
            FROM portfolio.project_image
            WHERE image_id = @id;";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ProjectImage
        {
            ImageId = reader.GetInt64(0),
            ProjectId = reader.GetInt64(1),
            ImageUrl = reader.GetString(2)
        };
    }

    // ADD IMAGE
    public async Task AddAsync(ProjectImage image)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            INSERT INTO portfolio.project_image
                (project_id, image_url)
            VALUES
                (@project_id, @image_url);";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("project_id", image.ProjectId);
        command.Parameters.AddWithValue("image_url", image.ImageUrl);

        await command.ExecuteNonQueryAsync();
    }

    // UPDATE IMAGE
    public async Task UpdateAsync(ProjectImage image)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            UPDATE portfolio.project_image
            SET image_url = @image_url
            WHERE image_id = @image_id;";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("image_url", image.ImageUrl);
        command.Parameters.AddWithValue("image_id", image.ImageId);

        await command.ExecuteNonQueryAsync();
    }

    // DELETE IMAGE
    public async Task DeleteAsync(long id)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        const string sql = @"
            DELETE FROM portfolio.project_image
            WHERE image_id = @id;";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await command.ExecuteNonQueryAsync();
    }
}
