using MongoDB.Bson;
using MongoDB.Driver;
using SeniorLearnWebApi.Data.Models;

namespace SeniorLearnWebApi.Services;

public class ClassService
{
    private readonly IMongoCollection<Class> _classesCollection;

    public ClassService(IMongoDatabase database)
    {
        _classesCollection =
            database.GetCollection<Class>("Classes");
    }

    // Get all Classes
    public async Task<List<Class>> GetClassesAsync()
    {
        return await _classesCollection
            .Find(_ => true)
            .ToListAsync();
    }

    // Get Classes belonging to a Course
    public async Task<List<Class>> GetClassesByCourseIdAsync(
        ObjectId courseId)
    {
        return await _classesCollection
            .Find(c => c.CourseId == courseId)
            .ToListAsync();
    }

    // Get a Class by ID
    public async Task<Class?> GetClassByIdAsync(ObjectId classId)
    {
        return await _classesCollection
            .Find(c => c.Id == classId)
            .FirstOrDefaultAsync();
    }

    // Update a Class
    public async Task<Class?> UpdateClassAsync(
        ObjectId classId,
        Class updatedClass)
    {
        var existingClass = await GetClassByIdAsync(classId);
        //Check if class exists
        if (existingClass == null)
            return null;
        //Check duration is greater than 0
        if (updatedClass.DurationInMinutes <= 0)
            throw new ArgumentException(
                "Duration must be greater than zero.");

        // Preserve the original ID and Course relationship
        updatedClass.Id = existingClass.Id;
        updatedClass.CourseId = existingClass.CourseId;

        //UPdate data
        await _classesCollection.ReplaceOneAsync(
            c => c.Id == classId,
            updatedClass);

        return updatedClass;
    }


    // Delete a Class by ID
    public async Task<bool> DeleteClassAsync(ObjectId classId)
    {
        var result = await _classesCollection.DeleteOneAsync(
            c => c.Id == classId);

        return result.DeletedCount > 0;
    }
}