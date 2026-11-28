using System;

namespace SeniorLearnWebApi.Data.Models;

public class Member
{

    public Member()
    {
        RegistrationStatus = "inActive";
        FirstName = "UNDEFINED";
        LastName = "UNDEFINED";
        Email = "UNDEFINED";
        Role = "UNDEFINED";
    }


  public string RegistrationStatus { get; set; } 

  public string? UserId { get; set; } = default!;
  public string FirstName { get; set; } = default!;
  public string LastName { get; set; } = default!;
  public string Email { get; set; } = default!;
  public string Role { get; set; }
  public DateTime RegistrationDate { get; set; }
  public DateTime RenewalDate { get; set; }
  public bool IsProfessionalRoleActive { get; set; } = false;

}