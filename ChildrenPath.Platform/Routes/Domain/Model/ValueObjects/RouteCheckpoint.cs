namespace ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;

public class RouteCheckpoint
{
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Type { get; set; } = string.Empty; // pickup, school, checkpoint
}