using UnityEngine;

[CreateAssetMenu(fileName = "GhostSpawnSettings", menuName = "Ghost/Ghost Spawn Settings")]
public class GhostSpawnSettings : ScriptableObject
{
    [SerializeField] private GhostSpawnPoint[] normalGhostSpawnPoints = new GhostSpawnPoint[3];
    [SerializeField] private float blackNeonFirstAppearanceDelay = 7f;
    [SerializeField] private float yellowFirstAppearanceDelay = 5f;
    [SerializeField] private float purpleFirstAppearanceDelay = 10f;

    public float BlackNeonFirstAppearanceDelay => blackNeonFirstAppearanceDelay;
    public float YellowFirstAppearanceDelay => yellowFirstAppearanceDelay;
    public float PurpleFirstAppearanceDelay => purpleFirstAppearanceDelay;

    public GhostSpawnPoint GetNormalSpawnPoint(int index)
    {
        if (normalGhostSpawnPoints == null || index < 0 || index >= normalGhostSpawnPoints.Length)
        {
            return null;
        }

        return normalGhostSpawnPoints[index];
    }

    public static GhostSpawnSettings CreateRuntimeDefault()
    {
        GhostSpawnSettings settings = CreateInstance<GhostSpawnSettings>();
        settings.normalGhostSpawnPoints = new[]
        {
            new GhostSpawnPoint(new Vector3(-3.5f, 2.5f, 0f), new Vector3(0.25f, 0.25f, 1f), true, 1f, 3.5f),
            new GhostSpawnPoint(new Vector3(3.5f, 0f, 0f), new Vector3(0.3f, 0.3f, 1f), false, -1f, -3.5f),
            new GhostSpawnPoint(new Vector3(-3.5f, -2.5f, 0f), new Vector3(0.35f, 0.35f, 1f), true, 1f, 3.5f)
        };

        return settings;
    }
}
