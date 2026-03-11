using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mission10.Models;

namespace mission10.Controllers;


[Route("[controller]")]
[ApiController]
public class BowlerController : ControllerBase
{
    private BowlingDbContext _context;
    
    public BowlerController(BowlingDbContext temp)
    {
        _context = temp;
    }

    [HttpGet]
    public IEnumerable<Bowler> Get()
    {
        var bowlerData = _context.Bowlers
            .Include(b => b.Team) //joins team table
            .Where(b => b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks") // filters data
            .ToArray();
        
        return (bowlerData);
    }
}