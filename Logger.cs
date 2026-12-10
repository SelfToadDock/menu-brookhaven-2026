using System;
using System.Collections.Generic;
using System.Linq;

namespace menubrookhaven2026;

public static class BuildInfo
{
    public const string Version = "6yem-b35adb";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// zjrc-fafb
