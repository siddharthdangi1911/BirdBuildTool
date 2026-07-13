using System.Collections.Generic;

namespace BirdBuildTool.Core.Model
{
    public class Dependency
    {
        public string TargetName { get; set; }

        public DependencyCategory Category { get; set; }

        public Dependency (string targetName, DependencyCategory dependencyCategory = DependencyCategory.INTERNAL_LIBRARY)
        {
            TargetName = targetName;
            Category = dependencyCategory;
        }
    }
}