
using System;
using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using SeniorLearnWebApi.Data.Models;


namespace SeniorLearnWebApi.Services;




public class CourseService
{
        private readonly IMongoCollection<Course> _coursesCollection;
        private readonly IMongoCollection<Class> _classesCollection;

        public CourseService(IMongoDatabase database)
    {
        _coursesCollection = database.GetCollection<Course>("Courses");
        _classesCollection = database.GetCollection<Class>("Classes");
    }

    // Create a new Course
    public async Task<Course> CreateCourseAsync(Course course)
    {
        if (course.StartDate > course.EndDate)
        {
            throw new ArgumentException(
                "Start date cannot be later than end date.");
        }

        if (course.DurationInMinutes <= 0)
        {
            throw new ArgumentException(
                "Duration must be greater than zero.");
        }

        // Series courses cannot be recurring
        if (course.CourseType == Course.CourseTypes.Series)
        {
            course.IsRecurring = false;
        }

        await _coursesCollection.InsertOneAsync(course);

        return course;
    }

    // Get all Courses
    public async Task<List<Course>> GetCoursesAsync()
    {
        return await _coursesCollection
            .Find(_ => true)
            .ToListAsync();
    }
    // Get a Course by ID
    public async Task<Course?> GetCourseByIdAsync(ObjectId courseId)
    {
        return await _coursesCollection
            .Find(c => c.Id == courseId)
            .FirstOrDefaultAsync();
    }

    // Update a Course
    public async Task<Course?> UpdateCourseAsync(
        ObjectId courseId,
        Course updatedCourse)
    {
        var existingCourse = await GetCourseByIdAsync(courseId);

        //check if the course exists
        if (existingCourse == null)
            return null;

        //check  date
        if (updatedCourse.StartDate > updatedCourse.EndDate)
            throw new ArgumentException(
                "Start date cannot be later than end date.");

        //Check duration
        if (updatedCourse.DurationInMinutes <= 0)
            throw new ArgumentException(
                "Duration must be greater than zero.");

        // Series Courses cannot be recurring
        if (updatedCourse.CourseType == Course.CourseTypes.Series)
            updatedCourse.IsRecurring = false;

        // Preserve the original MongoDB ID
        updatedCourse.Id = existingCourse.Id;

        //update data
        await _coursesCollection.ReplaceOneAsync(
            c => c.Id == courseId,
            updatedCourse);

        return updatedCourse;
    }


    // Delete a Course and its Classes
    public async Task<bool> DeleteCourseAsync(ObjectId courseId)
    {
        var existingCourse = await GetCourseByIdAsync(courseId);

        if (existingCourse == null)
            return false;

        // Delete Classes belonging to this Course
        await _classesCollection.DeleteManyAsync(
            c => c.CourseId == courseId);

        // Delete the Course
        var result = await _coursesCollection.DeleteOneAsync(
            c => c.Id == courseId);

        return result.DeletedCount > 0;
    }


    // Generate Classes from a Course
    public async Task<List<Class>> GenerateClassesAsync(ObjectId courseId)
    {
        var course = await GetCourseByIdAsync(courseId);

        if (course == null)
        {
            throw new KeyNotFoundException("Course not found.");
        }

        // Prevent generating duplicate Classes
        var existingClasses = await _classesCollection
            .Find(c => c.CourseId == course.Id)
            .AnyAsync();

        if (existingClasses)
        {
            throw new InvalidOperationException(
                "Classes exist for this Course.");
        }

        var classes = new List<Class>();
        var classDate = course.StartDate;
        var sequence = 1;

        while (classDate <= course.EndDate)
        {
            var title = course.CourseType == Course.CourseTypes.Series
                ? $"{course.Title} {sequence}"
                : course.Title;

            int? classSequence =
                course.CourseType == Course.CourseTypes.Series
                    ? sequence
                    : null;

            var newClass = new Class
            {
                CourseId = course.Id,
                Title = title,
                Description = course.Description,
                Date = classDate,
                StartTime = course.StartTime,
                DurationInMinutes = course.DurationInMinutes,
                Sequence = classSequence,
                Status = Class.LessonStatuses.Draft
            };

            classes.Add(newClass);

            // Single and not recurring: create only one Class
            if (course.CourseType == Course.CourseTypes.Single
                && !course.IsRecurring)
            {
                break;
            }

            sequence++;

            // Calculate the next Class date
            switch (course.Frequency)
            {
                case Course.Frequencies.Daily:
                    classDate = classDate.AddDays(1);
                    break;

                case Course.Frequencies.Weekly:
                    classDate = classDate.AddDays(7);
                    break;

                case Course.Frequencies.BiWeekly:
                    classDate = classDate.AddDays(14);
                    break;

                case Course.Frequencies.Monthly:
                    classDate = classDate.AddMonths(1);
                    break;

                default:
                    throw new ArgumentException(
                        "Invalid Course frequency.");
            }
        }

        // Save generated Classes to MongoDB
        if (classes.Count > 0)
        {
            await _classesCollection.InsertManyAsync(classes);
        }

        return classes;
    }



  

}