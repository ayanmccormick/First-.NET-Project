using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Data;
using TaskTrackerApi.DTOs; // gives us access to all classes under the DTOs namespace
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _dbContext;

    //Task service constructor that takes in AppDbContext Object (with table "Tasks")
    public TaskService(AppDbContext dbContext)
    {
        _dbContext = dbContext; // most importantly stores the Tasks table
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        // Get the task table for _dbContext then order then by descending createdAt values
        // Convert the table to a list of TaskItems
        return await _dbContext.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _dbContext.Tasks.FindAsync(id);
    }


    // Takes in a CreateTaskDto object which stores the input that the users sends (title
    // and description) and creates a TaskItem from it and adds it to the Tasks table and returns
    public async Task<TaskItem> CreateAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description
        };

        _dbContext.Tasks.Add(task);

        // don't return until the changes are saved
        await _dbContext.SaveChangesAsync();

        return task;
    }

    public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        if (task is null)
        {
            return false;
        }

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.IsComplete = dto.IsComplete;
 
        await _dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        if (task is null)
        {
            return false;
        }
        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync();

        return true;
    }

}