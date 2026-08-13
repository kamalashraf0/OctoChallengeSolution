using System.Text.Json.Serialization;

namespace OctoChallenge.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(StepNode), typeDiscriminator: "step")]
[JsonDerivedType(typeof(GroupNode), typeDiscriminator: "group")]
public abstract class Node
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? PrerequisiteId { get; set; }
}

public class StepNode : Node { }

public class GroupNode : Node
{
    public string GroupType { get; set; } = string.Empty;
    public int? ChoiceCount { get; set; }
    public List<Node> Children { get; set; } = new();
}