using OctoChallenge.Models;
using System.Collections.Concurrent;

namespace OctoChallenge.Services;

public class ProgramService
{
    private readonly ConcurrentDictionary<Guid, Node> _programs = new();

    public Guid CreateProgram(Node root)
    {
        var id = Guid.NewGuid();
        _programs[id] = root;
        return id;
    }

    public Node? GetProgram(Guid id)
    {
        _programs.TryGetValue(id, out var node);
        return node;
    }

    public ValidationResponse ValidateProgram(Guid id)
    {
        var response = new ValidationResponse();
        var root = GetProgram(id);

        if (root == null)
        {
            response.Errors.Add("Program not found.");
            return response;
        }

        var flatList = new List<(Node Node, int Index, List<Node> Path)>();

        void Traverse(Node currentNode, List<Node> currentPath)
        {
            var newPath = new List<Node>(currentPath) { currentNode };
            flatList.Add((currentNode, flatList.Count, newPath));

            if (currentNode is GroupNode group)
            {
                foreach (var child in group.Children)
                {
                    Traverse(child, newPath);
                }
            }
        }
        Traverse(root, new List<Node>());

        foreach (var item in flatList)
        {
            if (string.IsNullOrEmpty(item.Node.PrerequisiteId)) continue;

            var prereqId = item.Node.PrerequisiteId;
            var prereqItem = flatList.FirstOrDefault(x => x.Node.Id == prereqId);

            if (prereqItem == default)
            {
                response.Errors.Add($"Node '{item.Node.Id}' points to missing prerequisite '{prereqId}'.");
                continue;
            }

            if (prereqId == item.Node.Id)
            {
                response.Errors.Add($"Node '{item.Node.Id}' cannot have itself as a prerequisite.");
                continue;
            }

            if (prereqItem.Path.Any(p => p.Id == item.Node.Id))
            {
                response.Errors.Add($"Node '{item.Node.Id}' has a prerequisite '{prereqId}' that is inside itself.");
                continue;
            }

            if (prereqItem.Index > item.Index)
            {
                response.Errors.Add($"Node '{item.Node.Id}' depends on '{prereqId}' which appears later in the structure.");
                continue;
            }

            var visited = new HashSet<string>();
            var currentCheck = item.Node;
            bool hasCycle = false;

            while (!string.IsNullOrEmpty(currentCheck.PrerequisiteId))
            {
                if (!visited.Add(currentCheck.PrerequisiteId))
                {
                    hasCycle = true;
                    break;
                }
                var next = flatList.FirstOrDefault(x => x.Node.Id == currentCheck.PrerequisiteId).Node;
                if (next == null || next.Id == item.Node.Id)
                {
                    hasCycle = true;
                    break;
                }
                currentCheck = next;
            }
            if (hasCycle)
            {
                response.Errors.Add($"Cycle detected involving '{item.Node.Id}'.");
                continue;
            }

            for (int i = 0; i < prereqItem.Path.Count - 1; i++)
            {
                var ancestor = prereqItem.Path[i];
                if (ancestor is GroupNode g && g.GroupType.ToLower() == "choice")
                {
                    var branchTakingUsToPrereq = prereqItem.Path[i + 1];

                    if (!item.Path.Any(p => p.Id == branchTakingUsToPrereq.Id))
                    {
                        response.Warnings.Add($"Potentially unreachable: '{item.Node.Id}' depends on '{prereqId}', but '{prereqId}' is inside the choice branch '{branchTakingUsToPrereq.Id}' which might not be selected.");
                    }
                }
            }
        }

        return response;
    }
}