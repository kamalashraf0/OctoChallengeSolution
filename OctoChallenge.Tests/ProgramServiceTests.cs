using OctoChallenge.Models;
using OctoChallenge.Services;

namespace OctoChallenge.Tests;

public class ProgramServiceTests
{
    private readonly ProgramService _service = new();

    [Fact]
    public void Validate_ComputerScienceScenario_ReturnsValidNoWarnings()
    {
        var program = new GroupNode
        {
            Id = "cs",
            GroupType = "in-order",
            Title = "Computer Science",
            Children = new List<Node>
            {
                new GroupNode { Id = "foundations", GroupType = "in-order", Children = new List<Node>
                {
                    new StepNode { Id = "intro-comp", Title = "Intro" },
                    new StepNode { Id = "math", Title = "Math" }
                }},
                new GroupNode { Id = "major", GroupType = "choice", ChoiceCount = 1, PrerequisiteId = "foundations", Children = new List<Node>
                {
                    new GroupNode { Id = "ai", GroupType = "in-order", Children = new List<Node>
                    {
                        new StepNode { Id = "ml", Title = "ML Basics" },
                        new GroupNode { Id = "electives", GroupType = "choice", ChoiceCount = 2, Children = new List<Node>
                        {
                            new StepNode { Id = "cv", Title = "Computer Vision" },
                            new StepNode { Id = "nlp", Title = "NLP" },
                            new StepNode { Id = "robotics", Title = "Robotics" }
                        }},
                        new StepNode { Id = "ai-cap", Title = "AI Capstone", PrerequisiteId = "electives" }
                    }},
                    new GroupNode { Id = "it", GroupType = "in-order", Children = new List<Node> { new StepNode { Id = "net", Title = "Network" } }},
                    new GroupNode { Id = "prog", GroupType = "in-order", Children = new List<Node> { new StepNode { Id = "algo", Title = "Algo" } }}
                }},
                new StepNode { Id = "final-cap", Title = "Final Capstone", PrerequisiteId = "major" }
            }
        };

        var id = _service.CreateProgram(program);
        var result = _service.ValidateProgram(id);

        Assert.True(result.IsValid);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void Validate_DirectPrerequisiteCycle_IsRejected()
    {
        var program = new GroupNode
        {
            Id = "root",
            GroupType = "in-order",
            Children = new List<Node>
            {
                new StepNode { Id = "A", PrerequisiteId = "B" },
                new StepNode { Id = "B", PrerequisiteId = "A" }
            }
        };
        var id = _service.CreateProgram(program);
        var result = _service.ValidateProgram(id);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("later in the structure") || e.Contains("Cycle"));
    }

    [Fact]
    public void Validate_ReachabilityWarning_GeneratesWarningNotRejection()
    {
        var program = new GroupNode
        {
            Id = "cs",
            GroupType = "in-order",
            Children = new List<Node>
            {
                new GroupNode { Id = "major", GroupType = "choice", Children = new List<Node>
                {
                    new StepNode { Id = "ai-cap", Title = "AI Capstone" },
                    new StepNode { Id = "it-cap", Title = "IT Capstone" }
                }},
                new StepNode { Id = "final", PrerequisiteId = "ai-cap" }
            }
        };

        var id = _service.CreateProgram(program);
        var result = _service.ValidateProgram(id);

        Assert.True(result.IsValid);
        Assert.Single(result.Warnings);
        Assert.Contains("might not be selected", result.Warnings[0]);
    }

    [Fact]
    public void Validate_SelfReference_IsRejected()
    {
        var program = new GroupNode
        {
            Id = "root",
            GroupType = "in-order",
            Children = new List<Node>
            {
                new StepNode { Id = "A", PrerequisiteId = "A" }
            }
        };
        var id = _service.CreateProgram(program);
        var result = _service.ValidateProgram(id);

        Assert.False(result.IsValid);
        Assert.Contains("cannot have itself as a prerequisite", result.Errors[0]);
    }
}