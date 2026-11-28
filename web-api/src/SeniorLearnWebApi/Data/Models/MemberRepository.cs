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
                RegistrationStatus = "inActive",
                UserId ="",
                FirstName = "Dummy1",
                LastName = "Data1",
                Email = "D@gmail.com",
                Role = "Standard",
                RegistrationDate = DateTime.Now,
                RenewalDate = DateTime.Now.AddMonths(3),
                IsProfessionalRoleActive = false
            },
            new Member()
            {
                RegistrationStatus = "inActive",
                UserId ="",
                FirstName = "Dummy2",
                LastName = "Data2",
                Email = "D@gmail.com",
                Role = "Standard",
                RegistrationDate = DateTime.Now,
                RenewalDate = DateTime.Now.AddMonths(3),
                IsProfessionalRoleActive = false
            }
        ];
        return members;
    }
    
}