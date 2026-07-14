using BirdBuildTool.Core.Graph;

namespace BirdBuildTool.Core.Algorithms
{
    public class TopologicalSorter
    {
        public List<BuildNode> Sort(BuildGraph graph)
        {
            var sortedList = new List<BuildNode>();
            var visited = new HashSet<BuildNode>();

            foreach (var node in graph.Nodes.Values)
            {
                if(!visited.Contains(node))
                {
                    VisitNode(node, visited, sortedList);
                }
            }
            return sortedList;
        }

        private void VisitNode(BuildNode node, HashSet<BuildNode> visited, List<BuildNode> sortedList)
        {
            visited.Add(node);

            foreach(var dep in node.Dependencies)
            {
                if(!visited.Contains(dep))
                {
                    VisitNode(dep, visited, sortedList);
                }
            }

            sortedList.Add(node);
        }
    }
}
