using System.Collections.Generic;

namespace BirdBuildTool.Core.Model
{
    public class Target
    {
        public string Name { get; set; }
        public TargetType Type { get; set; }

        public List<string> SourceFiles { get; set; } = new List<string>();

        public List<Dependency> Dependencies { get; set; } = new List<Dependency>();

        public Target(string name, TargetType type)
        {
            Name = name;
            Type = type;
        }

    }
}
