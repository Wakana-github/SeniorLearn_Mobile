using MongoDB.Bson;
using System;

namespace SeniorLearnWebApi.Data.Models;

public class Member
{

   public enum Roles { Standard, Professional, Honorary }

  public enum RegistrationStatuses { Active, InActive }

    public Member()
    {
        RegistrationStatus = RegistrationStatuses.InActive;
        FirstName = "UNDEFINED";
        LastName = "UNDEFINED";
        Email = "UNDEFINED";
        Role = Roles.Standard;

    }


 public ObjectId Id { get; set; }
  public string? UserId { get; set; } = default!;
  public string FirstName { get; set; } 
  public string LastName { get; set; } 
  public string Email { get; set; } 
  public Roles Role { get; set; }
  public RegistrationStatuses RegistrationStatus { get; set; } 
  public DateTime RegistrationDate { get; set; }
  public DateTime RenewalDate { get; set; }
  public bool IsProfessionalRoleActive { get; set; } = false;
  public List<Class> classes { get; set; } = new();

}