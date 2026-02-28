using UnityEditor;

static class SemVerSettingsProvider
{
    [SettingsProvider]
    public static SettingsProvider CreateProvider()
    {
        var provider = new SettingsProvider(
            "Project/Semantic Version",
            SettingsScope.Project)
        {
            label = "Semantic Version",

            guiHandler = (searchContext) =>
            {
                var settings = SemVerProjectSettings.instance;

                SerializedObject serializedObject =
                    new SerializedObject(settings);

                serializedObject.Update();

                EditorGUILayout.PropertyField(
                    serializedObject.FindProperty("version"),
                    true);

                if (serializedObject.ApplyModifiedProperties())
                {
                    settings.ApplyToBundleVersion();
                }
            }
        };

        return provider;
    }
}