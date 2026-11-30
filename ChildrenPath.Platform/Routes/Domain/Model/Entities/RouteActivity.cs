namespace ChildrenPath.Platform.Routes.Domain.Model.Entities;

public class RouteActivity
{
    public int Id { get; set; }
    public string Time { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}