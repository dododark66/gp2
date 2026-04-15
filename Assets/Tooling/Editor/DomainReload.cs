using UnityEditor;

public class DomainReload : EditorWindow
{
    [ MenuItem( "Tools/Reload Domain" ) ]
    public static void ReloadDomain()
    {
        EditorUtility.RequestScriptReload();
    }
}