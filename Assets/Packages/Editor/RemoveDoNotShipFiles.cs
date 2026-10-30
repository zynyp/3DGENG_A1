#if UNITY_EDITOR

using System.IO;

using UnityEngine;

using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class RemoveDoNoShipFiles : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string pathDirBuild = Path.GetDirectoryName(report.summary.outputPath);

        string pathBurstDebugInfo = Path.Combine(pathDirBuild, $"{PlayerSettings.productName}_BurstDebugInformation_DoNotShip");
        if (Directory.Exists(pathBurstDebugInfo))
        {
            Directory.Delete(pathBurstDebugInfo, true);
            Debug.Log("RemoveDoNoShipFiles: Finished removing DoNoShip files and folders");
        }
    }
}

#endif
