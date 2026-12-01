using MongoDB.Bson;
using System;

namespace SeniorLearnWebApi.Data.Models;

public class Course
{

    public enum Modes { Online, OnPremises }
    public enum CourseTypes  { Single, Series }

   public enum Frequencies { Daily, Weekly, BiWeekly, Monthly }


    public Course()
    {
        Frequency  = Frequencies.Weekly;
        Title = "UNDEFINED";
        Description = "UNDEFINED";
        Capacity = 10;
    }

  public ObjectId Id { get; set; }
  public Modes Mode { get; set; }
  public CourseTypes CourseType { get; set; } = default!;

  public Frequencies Frequency { get; set; } 
  public string Title { get; set; } = default!;
  public string Description { get; set; } = default!;
  public bool IsRecurring { get; set; } = false;
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }
  public TimeOnly StartTime { get; set; }
  public int DurationInMinutes { get; set; }
  public int Capacity { get; set; } 

public List<string> Prerequisites { get; set; } = new();
public List<string> Materials  { get; set; } = new();

}