using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Model;

namespace BirdBuildTool
{
    class Program
    {
        static void Main(string[] args)
        {
            Logger.Info("BirdBuildTool started.");

            Workspace myWorkspace = new Workspace("MyAwesomeEngine");
            Project engineProject = new Project("CoreEngine");

            Target mathLibrary = new Target("BirdMath", TargetType.STATIC_LIBRARY);
            Target mainExecutable = new Target("BirdEditor", TargetType.EXECUTABLE);

            // INTENTIONAL INFINITE LOOP:
            // Editor depends on Math
            mainExecutable.Dependencies.Add(new Dependency("BirdMath", DependencyCategory.INTERNAL_LIBRARY));
            // Math depends on Editor
            mathLibrary.Dependencies.Add(new Dependency("BirdEditor", DependencyCategory.INTERNAL_LIBRARY));

            engineProject.Targets.Add(mathLibrary);
            engineProject.Targets.Add(mainExecutable);
            myWorkspace.Projects.Add(engineProject);

            var graph = new BirdBuildTool.Core.Graph.BuildGraph();
            graph.ConstructFromWorkspace(myWorkspace);

            // Run the Validation
            var validator = new BirdBuildTool.Core.Validation.Validator();
            validator.ValidateGraph(graph);
        }
    }
}