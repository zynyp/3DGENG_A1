#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.Compilation;

[InitializeOnLoad]
public static class RefreshOnPlayMode
{
    static RefreshOnPlayMode()
    {
        CompilationPipeline.compilationStarted += OnCompilationStarted;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnCompilationStarted(object _)
    {
        EditorApplication.LockReloadAssemblies();
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;

        EditorApplication.UnlockReloadAssemblies();
        AssetDatabase.Refresh();
    }
}

#endif
