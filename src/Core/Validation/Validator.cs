using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Graph;
using System.Collections.Generic;

namespace BirdBuildTool.Core.Validation
{
    public class Validator
    {
        public bool ValidateGraph(BuildGraph graph)
        {
            Logger.Info("Starting Graph Validting.......");
            bool isValid = false;

            if (!HasCircularDependencies(graph))
            {
                isValid = true;
            }

            if (isValid)
                Logger.Info("Graph validation passed!");
            else
                Logger.Error("Graph validation FAILED.");
            return isValid;
        }

        private bool HasCircularDependencies(BuildGraph graph)
        {
            var visited = new HashSet<BuildNode>();
            var recursionStack = new HashSet<BuildNode>();

            bool hasCycle = false;

            foreach(var node in graph.Nodes.Values)
            {
                if (DetectCycle(node, visited, recursionStack))
                {
                    hasCycle = true;
                }
            }

            return hasCycle;
        }

        private bool DetectCycle(BuildNode node, HashSet<BuildNode> visited, HashSet<BuildNode> recursionStack)
        {
            if (recursionStack.Contains(node))
            {
                Logger.Error($"Circular dependency detected involving target: {node.Target.Name}");
                return true;
            }

            if(visited.Contains(node))
            {
                return false;
            }

            visited.Add(node);
            recursionStack.Add(node);

            foreach(var dep in node.Dependencies)
            {
                if(DetectCycle(dep, visited, recursionStack))
                {
                    return true;
                }
            }

            recursionStack.Remove(node);
            return false;
        }
    }
}
