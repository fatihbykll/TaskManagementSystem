using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

public static class DtoExtensions
{
    public static UserDto ToDto(this User source) => new()
    {
        Id = source.Id,
        Username = source.Username,
        Email = source.Email,
        FirstName = source.FirstName,
        LastName = source.LastName,
        CreatedAt = source.CreatedAt,
        IsActive = source.IsActive,
        Role = source.Role.ToString(),
    };

    public static TaskItemDto ToDto(this TaskItem source) => new()
    {
        Id = source.Id,
        Title = source.Title,
        Description = source.Description,
        Priority = source.Priority,
        Status = source.Status,
        DueDate = source.DueDate,
        CompletedAt = source.CompletedAt,
        UserId = source.UserId,
        CategoryId = source.CategoryId,
        CategoryName = source.Category?.Name,
        CreatedAt = source.CreatedAt,
        UpdatedAt = source.UpdatedAt,
        RecurringFrequency = source.RecurringFrequency,
        NextRunDate = source.NextRunDate,
        ParentTaskId = source.ParentTaskId,
    };

    public static CategoryDto ToDto(this Category source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Description = source.Description,
        Color = source.Color,
    };

    public static CommentDto ToDto(this TaskComment source) => new()
    {
        Id = source.Id,
        TaskId = source.TaskId,
        UserId = source.UserId,
        Content = source.Comment,
        CreatedAt = source.CreatedAt,
    };

    public static TaskAttachmentDto ToDto(this TaskAttachment source) => new()
    {
        Id = source.Id,
        TaskId = source.TaskId,
        FileName = source.FileName,
        FileSize = source.FileSize,
        ContentType = source.ContentType,
        UploadedAt = source.UploadedAt,
    };
}
