
using System;
using MongoDB.Bson;

namespace SeniorLearnWebApi.Data.Models;

public class Class
{

public enum LessonStatuses { Draft, Scheduled, Closed, Completed, Cancelled }
    public Class()
    {
        Title = "UNDEFINED";
        Description = "UNDEFINED";
        Status = LessonStatuses.Draft;
    }

 public ObjectId Id { get; set; }
 public ObjectId CourseId { get; set; }
public LessonStatuses Status { get; set; } 
public string Title { get; set; } = default!;
public string Description { get; set; } = default!;

public DateOnly Date { get; set; } 
public TimeOnly StartTime { get; set; }
public int DurationInMinutes { get; set; }
public int? Sequence { get; set; }  


}