using BirdBuildTool.Core.Model;
using System.Collections.Generic;

namespace BirdBuildTool.Core.Graph
{
    public class BuildNode
    {
        public Target Target { get; set; }

        public List<BuildNode> Dependencies { get; } = new List<BuildNode>();

        public List<BuildNode> Dependents { get; } = new List<BuildNode> ();

        public BuildNode(Target target) { Target = target; }

        public void AddDependency(BuildNode node)
        {
            if(!Dependencies.Contains(node))
            {
                Dependencies.Add(node);

                node.Dependents.Add (this);
            }
        }

    }
}
