using BirdBuildTool.Core.Common;
using BirdBuildTool.Core.Graph;
using System.Collections.Generic;

namespace BirdBuildTool.Core.Algorithms
{
    public class IncrementalAnalyzer
    {
        private Dictionary<string, string> _previousBuildHashes = new Dictionary<string, string>();

        public bool NeedsRebuild(BuildNode node)
        {
            if(node.Target.SourceFiles.Count == 0)
            {
                return true;
            }

            bool needsRebuild = false;

            foreach(var filePath in node.Target.SourceFiles)
            {
                string currentHash = HashUtility.ComputeStringHash(filePath);
                //string currentHash = HashUtility.ComputeFileHash(filePath);

                if(_previousBuildHashes.TryGetValue(filePath, out string previousHash))
                {
                    if(currentHash != previousHash)
                    {
                        Logger.Debug($"File changed: {filePath}");
                        needsRebuild = true;
                    }
                }
                else
                {
                    Logger.Debug($"new file found: {filePath}");
                    needsRebuild = true;
                }

                _previousBuildHashes[filePath] = currentHash;
            }

            if (needsRebuild)
            {
                Logger.Info($"Target '{node.Target.Name}' is OUT OF DATE and will be built.");
            }
            else
            {
                Logger.Info($"Target '{node.Target.Name}' is UP TO DATE. Skipping.");
            }

            return needsRebuild;
        }
        public void MockCacheEntry(string filePath, string hash)
        {
            _previousBuildHashes[filePath] = hash;
        }
    }
}
