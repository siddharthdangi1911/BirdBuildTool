using BirdBuildTool.Core.Model;

namespace BirdBuildTool.Core.Scheduling
{
    public class BuildAction
    {
        public Target Target { get; set; }

        public string ActionDescription { get; set; }

        public BuildAction(Target target, string actionDescription)
        {
            Target = target;
            ActionDescription = actionDescription;
        }
    }
}
