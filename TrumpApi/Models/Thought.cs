using TrumpApi.Interfaces;

namespace TrumpApi.Models;

public class Thought : IThought
{
    public int Id { get; set; }
    public string? Quote { get; set; }
}