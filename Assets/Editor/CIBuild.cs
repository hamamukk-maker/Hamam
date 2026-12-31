using UnityEditor;
using System;
using System.Linq;
public static class CIBuild {
  static string[] Scenes() { return EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(); }
  public static void BuildWebGL() {
    var output = Environment.GetEnvironmentVariable("BUILD_OUTPUT");
    if (string.IsNullOrEmpty(output)) output = "/home/hatch/workspace/hamam-webgl-build";
    var opts = new BuildPlayerOptions { scenes = Scenes(), locationPathName = output, target = BuildTarget.WebGL, options = BuildOptions.None };
    var report = BuildPipeline.BuildPlayer(opts);
    if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("WebGL build failed: " + report.summary.result);
  }
  public static void BuildIOS() {
    var output = Environment.GetEnvironmentVariable("BUILD_OUTPUT");
    if (string.IsNullOrEmpty(output)) output = "/home/hatch/workspace/hamam-ios-xcode";
    var opts = new BuildPlayerOptions { scenes = Scenes(), locationPathName = output, target = BuildTarget.iOS, options = BuildOptions.None };
    var report = BuildPipeline.BuildPlayer(opts);
    if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("iOS build failed: " + report.summary.result);
  }
}
