namespace Fabsenet.EdiEnergyViewer.Models;

public class CheckIdentifier
{
    public int Identifier { get; set; }
    public required List<string> EdiDocIds { get; set; }
}
