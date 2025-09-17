using System;
using API.DTOs;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class BuggyController : BaseApiController
{
    [HttpGet("Unauthorized")]
    public ActionResult GetUnauthorized()
    {
        return Unauthorized();
    }
    [HttpGet("BadRequest")]
    public ActionResult GetBadRequest()
    {
        return BadRequest();
    }
    [HttpGet("notFound")]
    public IActionResult GetNotFound()
    {
        return NotFound();
    }
    [HttpGet("InternalError")]
    public IActionResult GetInternlError()
    {
        throw new NotImplementedException("This is a test exception");
    }
    [HttpPost("validationerror")]
    public IActionResult GetValidatonError(CreateProductDto product)
    {
        return Ok();
    }
}
