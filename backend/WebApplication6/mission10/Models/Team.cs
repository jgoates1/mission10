namespace mission10.Models;

using System.ComponentModel.DataAnnotations;

public class Team
{
    [Key]
    public int TeamID { get; set; }
    public string TeamName { get; set; }
    // You can leave out other columns like CaptainID if you don't need them for the UI
}