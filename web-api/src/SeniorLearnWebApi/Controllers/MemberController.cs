using System;
using Microsoft.AspNetCore.Mvc;

namespace SeniorLearnWebApi.Controllers;

[ApiController]

public class MemberController : ControllerBase
{
    [HttpGet("api/members")]

    public IActionResult GetClass()
    {
        MemberRepository repo = new MemberRepository();

        var result = repo.GetAll();

        return Ok(result);
    }
}