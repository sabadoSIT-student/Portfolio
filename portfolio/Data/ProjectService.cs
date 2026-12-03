
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectService
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectService(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<long> CreateWithImagesAsync(
        Project project,
        List<string> imageUrls)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            const string projectSql = @"
                INSERT INTO portfolio.project
                    (course_id, title, description, video_url)
                VALUES
                    (@course_id, @title, @description, @video_url)
                RETURNING project_id;";

            await using var projectCommand =
                new NpgsqlCommand(projectSql, connection, transaction);

            projectCommand.Parameters.AddWithValue(
                "course_id", project.CourseId);

            projectCommand.Parameters.AddWithValue(
                "title", project.Title);

            projectCommand.Parameters.AddWithValue(
                "description", (object?)project.Description ?? DBNull.Value);

            projectCommand.Parameters.AddWithValue(
                "video_url", (object?)project.VideoUrl ?? DBNull.Value);

            long projectId = (long)(
                await projectCommand.ExecuteScalarAsync()
                ?? throw new InvalidOperationException(
                    "Project could not be created."));

            foreach (string imageUrl in imageUrls)
            {
                const string imageSql = @"
                    INSERT INTO portfolio.project_image
                        (project_id, image_url)
                    VALUES
                        (@project_id, @image_url);";

                await using var imageCommand =
                    new NpgsqlCommand(imageSql, connection, transaction);

                imageCommand.Parameters.AddWithValue(
                    "project_id", projectId);

                imageCommand.Parameters.AddWithValue(
                    "image_url", imageUrl);

                await imageCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            return projectId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateWithImagesAsync(
        Project project,
        List<string> imageUrls)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            const string updateSql = @"
                UPDATE portfolio.project
                SET course_id = @course_id,
                    title = @title,
                    description = @description,
                    video_url = @video_url
                WHERE project_id = @project_id;";

            await using var updateCommand =
                new NpgsqlCommand(updateSql, connection, transaction);

            updateCommand.Parameters.AddWithValue(
                "course_id", project.CourseId);

            updateCommand.Parameters.AddWithValue(
                "title", project.Title);

            updateCommand.Parameters.AddWithValue(
                "description", (object?)project.Description ?? DBNull.Value);

            updateCommand.Parameters.AddWithValue(
                "video_url", (object?)project.VideoUrl ?? DBNull.Value);

            updateCommand.Parameters.AddWithValue(
                "project_id", project.ProjectId);

            int rowsUpdated = await updateCommand.ExecuteNonQueryAsync();

            if (rowsUpdated == 0)
                throw new KeyNotFoundException("Project not found.");

            const string deleteImagesSql = @"
                DELETE FROM portfolio.project_image
                WHERE project_id = @project_id;";

            await using var deleteCommand =
                new NpgsqlCommand(deleteImagesSql, connection, transaction);

            deleteCommand.Parameters.AddWithValue(
                "project_id", project.ProjectId);

            await deleteCommand.ExecuteNonQueryAsync();

            foreach (string imageUrl in imageUrls)
            {
                const string insertImageSql = @"
                    INSERT INTO portfolio.project_image
                        (project_id, image_url)
                    VALUES
                        (@project_id, @image_url);";

                await using var imageCommand =
                    new NpgsqlCommand(insertImageSql, connection, transaction);

                imageCommand.Parameters.AddWithValue(
                    "project_id", project.ProjectId);

                imageCommand.Parameters.AddWithValue(
                    "image_url", imageUrl);

                await imageCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
