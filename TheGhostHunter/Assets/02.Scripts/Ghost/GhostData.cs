using UnityEngine;

public enum GhostColorType
{
    White = 0,
    Red = 1,
    Blue = 2,
    Purple = 3,
    Black = 4,
    Yellow = 5
}

public enum GhostType
{
    WhiteDefault,
    RedDefault,
    BlueDefault,
    WhiteBooBoo,
    RedBooBoo,
    BlueBooBoo,
    Purple,
    BlackNeon,
    Yellow
}

[CreateAssetMenu(fileName = "GhostData", menuName = "Ghost/Ghost Data")]
public class GhostData : ScriptableObject
{
    [SerializeField] private GhostType ghostType;
    [SerializeField] private GhostColorType ghostColor;
    [SerializeField] private int rewardCoin = 100;
    [SerializeField] private int killCountIndex;
    [SerializeField, Min(1f)] private float moveSpeed = 1f;
    [SerializeField] private GameObject prefab;

    public GhostType GhostType => ghostType;
    public int ColorIndex => (int)ghostColor;
    public int RewardCoin => rewardCoin;
    public int KillCountIndex => killCountIndex;
    public GameObject Prefab => prefab;
    public float RuntimeMoveSpeed => moveSpeed * 0.01f;
}
