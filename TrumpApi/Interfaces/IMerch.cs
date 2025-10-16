namespace TrumpApi.Interfaces;

interface IMerch
{
    int Id { get; set; }
    string? ProductName { get; set; }
    string? Category { get; set; }
    string? Image { get; set; }
    int Price { get; set; }
    int InStock { get; set; }
}