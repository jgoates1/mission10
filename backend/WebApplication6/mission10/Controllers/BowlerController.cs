using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mission10.Models;

namespace mission10.Controllers;

// this is an api controller that identifies the route to the data we need to get 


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
    // ienumerable puts it in the json format
    public IEnumerable<Bowler> Get()
    {
        var bowlerData = _context.Bowlers
            .Include(b => b.Team) //joins team table
            .Where(b => b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks") // filters data
            .ToArray();
        
        return (bowlerData);
    }
}