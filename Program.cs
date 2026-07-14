using System;
using BirdBuildTool.Core.Algorithms;
using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Model;
using BirdBuildTool.Core.Scheduling;

namespace BirdBuildTool
{
    class Program
    {
        static void Main(string[] args)
        {
            Logger.MinimumLevel = LogLevel.INFO;
            Logger.Info("BirdBuildTool started. Simulating large workspace...");

            // 1. Setup Workspace
            Workspace workspace = new Workspace("BirdEngine_Workspace");

            // --- PROJECT: Core Engine ---
            Project coreProject = new Project("Engine");

            Target coreLib = new Target("BirdCore", TargetType.STATIC_LIBRARY);
            coreLib.SourceFiles.Add("String.cpp");
            coreLib.SourceFiles.Add("Memory.cpp");

            Target mathLib = new Target("BirdMath", TargetType.STATIC_LIBRARY);
            mathLib.SourceFiles.Add("Vector.cpp");
            mathLib.Dependencies.Add(new Dependency("BirdCore"));

            Target physicsLib = new Target("BirdPhysics", TargetType.STATIC_LIBRARY);
            physicsLib.SourceFiles.Add("Collision.cpp");
            physicsLib.Dependencies.Add(new Dependency("BirdMath"));
            physicsLib.Dependencies.Add(new Dependency("BirdCore"));

            coreProject.Targets.Add(coreLib);
            coreProject.Targets.Add(mathLib);
            coreProject.Targets.Add(physicsLib);

            // --- PROJECT: Plugins ---
            Project pluginsProject = new Project("Plugins");

            Target audioPlugin = new Target("AudioPlugin", TargetType.SHARED_LIBRARY);
            audioPlugin.SourceFiles.Add("SoundMixer.cpp");
            audioPlugin.Dependencies.Add(new Dependency("BirdCore"));

            pluginsProject.Targets.Add(audioPlugin);

            // --- PROJECT: Editor ---
            Project editorProject = new Project("Editor");

            Target editorExe = new Target("BirdEditor", TargetType.EXECUTABLE);
            editorExe.SourceFiles.Add("MainUI.cpp");
            editorExe.Dependencies.Add(new Dependency("BirdPhysics"));
            editorExe.Dependencies.Add(new Dependency("AudioPlugin"));

            editorProject.Targets.Add(editorExe);

            // Add all projects to workspace
            workspace.Projects.Add(coreProject);
            workspace.Projects.Add(pluginsProject);
            workspace.Projects.Add(editorProject);

            // 2. Construct Graph
            var graph = new BirdBuildTool.Core.Graph.BuildGraph();
            graph.ConstructFromWorkspace(workspace);

            // 3. Validate
            var validator = new BirdBuildTool.Core.Validation.Validator();
            if (!validator.ValidateGraph(graph)) return;

            // 4. Sort (Topological Sort)
            var sorter = new TopologicalSorter();
            var sortedNodes = sorter.Sort(graph);

            Logger.Info($"\n--- Topological Sort Order (Must build top-to-bottom) ---");
            foreach (var node in sortedNodes)
            {
                Logger.Info($"-> {node.Target.Name}");
            }

            // 5. Incremental Analysis
            Logger.Info($"\n--- Incremental Analysis ---");
            var analyzer = new IncrementalAnalyzer();

            // MOCK CACHE: We pretend 'BirdCore' and 'BirdMath' files are unchanged.
            analyzer.MockCacheEntry("String.cpp", HashUtility.ComputeStringHash("String.cpp"));
            analyzer.MockCacheEntry("Memory.cpp", HashUtility.ComputeStringHash("Memory.cpp"));
            analyzer.MockCacheEntry("Vector.cpp", HashUtility.ComputeStringHash("Vector.cpp"));

            // MOCK CACHE: 'AudioPlugin' is also unchanged.
            analyzer.MockCacheEntry("SoundMixer.cpp", HashUtility.ComputeStringHash("SoundMixer.cpp"));

            // Notice we do NOT mock the cache for 'Collision.cpp' (Physics) or 'MainUI.cpp' (Editor).
            // This simulates that the user just edited and saved those two files!

            // 6. Scheduling
            var scheduler = new Scheduler(analyzer);
            var executionPlan = scheduler.GenerateExecutionPlan(sortedNodes);

            Logger.Info($"\n--- Final Execution Plan ---");
            foreach (var action in executionPlan)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[EXECUTE] {action.ActionDescription}");
                Console.ResetColor();
            }
        }
    }
}