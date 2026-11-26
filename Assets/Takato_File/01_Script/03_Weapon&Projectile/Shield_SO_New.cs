using UnityEngine;

/// <summary>
/// 盾のパフォーマンスの詳細を管理するScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "NewShieldData", menuName = "ScriptableObjects/Shield_SO_New")]
public class Shield_SO_New : ScriptableObject
{
    [Header("名前")]
    [SerializeField] private string shieldName;
    [Header("Prefabを入れる")]
    [SerializeField] private GameObject shieldPrefab;

    [Header("防御性能")]
    [Tooltip("ダメージ軽減率（0.7 = 70%軽減、1.0 = 完全カット）")]
    [Range(0f, 1f)]
    [SerializeField] private float damageReductionRate;

    [Header("スタミナ消費")]
    [Tooltip("攻撃をガードしたときのスタミナ消費量（0なら消費なし）")]
    [Min(0f)]
    [SerializeField] private float guardStaminaCost;

    [Header("機動力")]
    [Tooltip("ガード構え中の移動速度倍率（重い大盾ほど低くする）")]
    [Range(0.1f, 1f)]
    [SerializeField] private float guardMoveSpeedMultiplier;

    // 外部参照用プロパティ
    public string ShieldName => shieldName;
    public GameObject ShieldPrefab => shieldPrefab;
    public float DamageReductionRate => damageReductionRate;
    public float GuardStaminaCost => guardStaminaCost;
    public float GuardMoveSpeedMultiplier => guardMoveSpeedMultiplier;
}