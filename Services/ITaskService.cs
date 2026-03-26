using TaskTrackerApi.DTOs;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

// This interface defines the methods a class must implement
// Name starts with I to tell its an interface (not needed just common)
public interface ITaskService
{

    Task<List<TaskItem>> GetAllAsync(); //Method runs asyncronously and returns type List<TaskItem>
    Task<TaskItem?> GetByIdAsync(int id); //Result may be null; Runs Async and return task with a certain id
    Task<TaskItem> CreateAsync(CreateTaskDto dto); //take in a CreateTaskDto object, convert to TaskItem, save to db, and return Task
    Task<bool> UpdateAsync(int id, UpdateTaskDto dto); //take in a id and an UpdateTaskDto and update (return whether successful or not)
    Task<bool> DeleteAsync(int id); //Return true if id was deleted successfully
}