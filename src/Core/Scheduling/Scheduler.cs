using BirdBuildTool.Core.Algorithms;
using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Graph;

namespace BirdBuildTool.Core.Scheduling
{
    public class Scheduler
    {
        private IncrementalAnalyzer _analyzer;

        public Scheduler(IncrementalAnalyzer analyzer)
        {
            _analyzer = analyzer;
        }

        public List<BuildAction> GenerateExecutionPlan(List<BuildNode> sortedNodes)
        {
            Logger.Info("Generating Execution Plan...");
            var executionPlan = new List<BuildAction>();

            foreach (var node in sortedNodes)
            {
                if(_analyzer.NeedsRebuild(node))
                {
                    string desc = $"Compile {node.Target.Type}: {node.Target.Name}";
                    executionPlan.Add(new BuildAction(node.Target, desc));
                }
            }

            Logger.Info($"Execution Plan generated with {executionPlan.Count} actions to perform.");

            return executionPlan;
        }
    }
}
