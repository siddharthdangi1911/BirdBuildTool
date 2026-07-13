using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Model;
using BirdBuildTool.Core.Graph;

namespace BirdBuildTool.Core.Graph
{
    public class BuildGraph
    {
        public Dictionary<string, BuildNode> Nodes { get; set; } = new Dictionary<string, BuildNode>();

        public void ConstructFromWorkspace(Workspace workspace)
        {
            Logger.Info("Constructing Build Graph........");

            foreach (var project in workspace.Projects)
            {
                foreach(var target  in project.Targets)
                {
                    if (Nodes.ContainsKey(target.Name))
                    {
                        Logger.Error($"Duplicate target found: {target.Name}");
                        continue;
                    }

                    Nodes[target.Name] = new BuildNode(target);
                }
            }

            foreach (var node in Nodes.Values)
            {
                foreach (var dep in node.Target.Dependencies)
                {
                    if(Nodes.TryGetValue(dep.TargetName, out BuildNode dependentNode))
                    {
                        node.AddDependency(dependentNode);
                    }
                    else
                    {
                        Logger.Warning($"Target '{node.Target.Name}' depends on '{dep.TargetName}', but it was not found in the workspace.");
                    }
                }
            }

            Logger.Info($"Build Graph constructed with {Nodes.Count} nodes.");
        }
    }
}
