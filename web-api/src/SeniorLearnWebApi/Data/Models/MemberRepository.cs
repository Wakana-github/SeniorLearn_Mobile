using System;
using System.Collections.Generic;
using SeniorLearnWebApi.Data.Models;

public class MemberRepository
{

    public List<Member> GetAll()
    {
        List<Member> members = 
        [
            new Member()
            {
                RegistrationStatus = Member.RegistrationStatuses.Active,
                UserId ="",
                FirstName = "Test1",
                LastName = "Data1",
                Email = "D@gmail.com",
                Role = Member.Roles.Standard,
                RegistrationDate = DateTime.Now,
                RenewalDate = DateTime.Now.AddMonths(12),
                IsProfessionalRoleActive = false
            },
            new Member()
            {
                RegistrationStatus = Member.RegistrationStatuses.Active,
                UserId ="",
                FirstName = "Test2",
                LastName = "Data2",
                Email = "D@gmail.com",
                Role = Member.Roles.Standard,
                RegistrationDate = DateTime.Now,
                RenewalDate = DateTime.Now.AddMonths(12),
                IsProfessionalRoleActive = false
            }
        ];
        return members;
    }
    
}