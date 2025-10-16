using TrumpApi.Interfaces;

namespace TrumpApi.Models;

public class Merch : IMerch
{
    public int Id { get; set; }
    public string? ProductName { get; set; }
    public string? Category { get; set; }
    public string? Image { get; set; }
    public int Price { get; set; }
    public int InStock { get; set; }
}