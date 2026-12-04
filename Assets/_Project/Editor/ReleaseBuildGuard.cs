using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Runs for every Android player build, including Build Profiles, so a release
    /// can never ship with stripped art shaders or missing scenes.
    /// </summary>
    public sealed class ReleaseBuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
            {
                return;
            }

            if (BuildTools.AllowUnsignedTestBuilds)
            {
                return;
            }

            List<string> problems = BuildTools.CollectBuildProblems();
            if (problems.Count == 0)
            {
                return;
            }

            throw new BuildFailedException(
                "ZooChaos release validation failed:\n - " + string.Join("\n - ", problems) +
                "\nRun Tools/Monkey Prank/Build All, then rebuild.");
        }
    }
}
