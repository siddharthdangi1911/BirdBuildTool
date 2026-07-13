using System.Collections.Generic;

namespace BirdBuildTool.Core.Model
{
    public enum TargetType
    {
        EXECUTABLE,
        STATIC_LIBRARY,
        SHARED_LIBRARY,
        HEADERONLY
    }

    public enum DependencyCategory
    {
        INTERNAL_LIBRARY,
        EXTERNAl_RUNTIME,
        SDK_DEPENDENCY,
        TOOL_DEPENDENCY,
        SYSTEM_RUNTIME
    }
}
