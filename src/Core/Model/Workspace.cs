using System.Collections.Generic;

namespace BirdBuildTool.Core.Model
{
    public class Workspace
    {
        public string Name { get; set; }

        public List<Project> Projects { get; set; } = new List<Project> { };

        public Workspace(string name) { Name = name; }
    }
}