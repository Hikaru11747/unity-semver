using UnityEditor;
using UnityEngine;
using JCMG.SemVer;

public class SemVerProjectSettings : ScriptableSingleton<SemVerProjectSettings>
{
    [SerializeField]
    private SemVersion version = new(1, 0, 0);

    public SemVersion Version => version;

    private void OnValidate()
    {
        ApplyToBundleVersion();
    }

    public void ApplyToBundleVersion()
    {
        PlayerSettings.bundleVersion = version.ToString();
    }
}