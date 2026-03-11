namespace mission10.Models;

using System.ComponentModel.DataAnnotations;

// same as the bowler table but just for the team table

public class Team
{
    [Key]
    public int TeamID { get; set; }
    public string TeamName { get; set; }
    // You can leave out other columns like CaptainID if you don't need them for the UI
}