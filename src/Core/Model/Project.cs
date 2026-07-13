using System.Collections.Generic;

namespace BirdBuildTool.Core.Model
{
    public class Project
    {
        public string Name { get; set; }

        public List<Target> Targets { get; set; } = new List<Target>();
        public Project(string name) { Name = name; }
    }
}
