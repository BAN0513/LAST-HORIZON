using UnityEngine;

/// <summary>
/// プレイヤーの盾の挙動・ダメージ軽減計算を制御するクラス
/// </summary>
public class Player_ShieldContorller_New : MonoBehaviour
{
    [Header("盾のデータの参照")]
    [SerializeField] private Shield_SO_New shieldData;

    [Header("盾を装備するTransform（左手など）")]
    [SerializeField] private Transform shieldHolderPoint;

    private GameObject currentShieldInstance;

    /// <summary>現在装備中の盾データ</summary>
    public Shield_SO_New CurrentShieldData => shieldData;

    /// <summary>盾を装備しているかどうか</summary>
    public bool HasShield => shieldData != null;

    private void Start()
    {
        if (shieldData != null)
        {
            EquipShield(shieldData);
        }
    }

    /// <summary>/// 盾を装備（生成・差し替え）する/// </summary>
    public void EquipShield(Shield_SO_New newShieldSO)
    {
        shieldData = newShieldSO;

        if (currentShieldInstance != null)
        {
            Destroy(currentShieldInstance);
            currentShieldInstance = null;
        }

        // ホルダーとPrefabが設定されている場合のみ3Dモデルを生成
        if (shieldHolderPoint != null && shieldData != null && shieldData.ShieldPrefab != null)
        {
            currentShieldInstance = Instantiate(
                shieldData.ShieldPrefab,
                shieldHolderPoint.position,
                shieldHolderPoint.rotation,
                shieldHolderPoint
            );
        }
    }

    /// <summary>/// 現在のスタミナでガードを構えられるか判定する/// </summary>
    public bool CanGuard(float currentStamina)
    {
        if (shieldData == null) return false;

        // スタミナ消費0の盾なら常にガード可能、それ以外は必要スタミナ以上あるか確認
        return shieldData.GuardStaminaCost <= 0f || currentStamina >= shieldData.GuardStaminaCost;
    }

    /// <summary>/// ガード中の移動速度倍率を取得する/// </summary>
    public float GetGuardMoveSpeedMultiplier()
    {
        return shieldData != null ? shieldData.GuardMoveSpeedMultiplier : 1f;
    }

    /// <summary>/// ガード時の最終ダメージと消費スタミナを計算する/// </summary>
    public float CalculateGuardedDamage(
        float incomingDamage,
        float currentStamina,
        out float staminaCost,
        out bool isGuardSuccess)
    {
        staminaCost = 0f;
        isGuardSuccess = false;

        if (shieldData == null)
        {
            return incomingDamage;
        }

        // スタミナが足りていればガード成功
        if (shieldData.GuardStaminaCost <= 0f || currentStamina >= shieldData.GuardStaminaCost)
        {
            isGuardSuccess = true;
            staminaCost = shieldData.GuardStaminaCost;

            float reductionRate = Mathf.Clamp01(shieldData.DamageReductionRate);
            float reducedDamage = incomingDamage * (1f - reductionRate);

            Debug.Log($"<color=cyan>[Shield: {shieldData.ShieldName}] ガード成功！ 元ダメージ: {incomingDamage} -> 軽減後: {reducedDamage:F1} (消費スタミナ: {staminaCost})</color>");
            return reducedDamage;
        }

        // スタミナ不足でガードブレイク（残スタミナを全て消費し、軽減なしで被弾）
        staminaCost = currentStamina;
        Debug.Log($"<color=orange>[Shield: {shieldData.ShieldName}] スタミナ不足でガードブレイク！ ダメージ: {incomingDamage}</color>");
        return incomingDamage;
    }
}