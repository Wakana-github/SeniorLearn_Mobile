using MongoDB.Bson;
using System;

namespace SeniorLearnWebApi.Data.Models;


public class Enrollment
{
    public enum EnrollmentStatuses { Active, Completed, Withdrawn }
    public ObjectId Id { get; set; }
    
    public EnrollmentStatuses Status { get; set; }
    public DateTime DateTime { get; set; } = DateTime.UtcNow;
    public Class Class { get; set; } = default!;
    public int LessonId { get; set; }
    public Member Member { get; set; } = default!;
    public int MemberId { get; set; }

}