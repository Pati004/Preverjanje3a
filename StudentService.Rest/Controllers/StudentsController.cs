using Microsoft.AspNetCore.Mvc;
using Core.Data;
using Core.Models;

namespace StudentService.Rest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    public ActionResult<List<Student>> GetAll()
    {
        // TODO: vrni vse študente
        throw new NotImplementedException();
    }

    [HttpGet("{vpisna}")]
    public ActionResult<Student> GetById(string vpisna)
    {
        // TODO: najdi po vpisni, če ne obstaja -> 404

        //return Ok(student);
        throw new NotImplementedException();
    }

    [HttpGet("{vpisna}/predmeti")]
    public ActionResult<List<Predmet>> GetPredmeti(string vpisna)
    {
        // TODO: vrni predmete študenta
        
        //return Ok(predmeti);

        throw new NotImplementedException();
    }
}