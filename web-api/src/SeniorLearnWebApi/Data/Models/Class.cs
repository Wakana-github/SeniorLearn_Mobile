
using System;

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


public LessonStatuses Status { get; set; } 
public string Title { get; set; } = default!;
public string Description { get; set; } = default!;
public int DeliveryPatternId { get; set; }
public DateOnly Date { get; set; } = default!;  
public TimeOnly StartTime { get; set; }
public int DurationInMinutes { get; set; }
public int? Sequence { get; set; }  


}