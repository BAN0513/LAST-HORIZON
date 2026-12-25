using UnityEngine;

/// <summary>
/// プレイヤーを追跡するカメラの挙動を管理するクラス
/// </summary>
public class Player_ChaseCamera : MonoBehaviour
{
    [Header("追跡対象")]
    [SerializeField] private Transform target;
    [SerializeField] private Player_Input_New playerInput;
    [SerializeField] private Player_Script_New playerScript;

    [Header("カメラ設定")]
    [SerializeField] private Vector3 offset;
    [SerializeField] private float rotationSpeed;

    [Header("角度制限設定")]
    [SerializeField] private float minPitch;
    [SerializeField] private float maxPitch;

    [Header("カメラシェイク設定")]
    [Tooltip("シェイクの継続時間（秒）")]
    [SerializeField] private float shakeDuration;
    [Tooltip("通常被弾時のシェイクの強さ")]
    [SerializeField] private float shakeMagnitude;
    [Tooltip("ガード成功時のシェイク倍率（0なら揺らさない）")]
    [Range(0f, 1f)]
    [SerializeField] private float guardShakeMultiplier;

    // 内部変数
    private float currentYaw = 0f;
    private float currentPitch = 0f;

    // シェイク関連の内部変数
    private float currentShakeTimer = 0f;
    private float currentShakeDuration = 0f;
    private float currentShakeMagnitude = 0f;

    private void Awake()
    {
        if (playerScript == null && target != null)
        {
            playerScript = target.GetComponent<Player_Script_New>();
        }
    }

    private void OnEnable()
    {
        if (playerScript != null)
        {
            playerScript.OnDamaged += HandlePlayerDamaged;
        }
    }

    private void OnDisable()
    {
        if (playerScript != null)
        {
            playerScript.OnDamaged -= HandlePlayerDamaged;
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        currentYaw = angles.y;
        currentPitch = angles.x;
    }

    private void LateUpdate()
    {
        if (target == null || playerInput == null) return;

        bool isPaused = PausManeger.ToPause;
        bool isDead = (playerScript != null && playerScript.IsDead);
        bool isHitStop = HitStopController.IsHitStop;

        if (isHitStop) { return; }

        if (!isPaused && !isDead)
        {
            Vector2 lookInput = playerInput.LookInput;

            currentYaw += lookInput.x * rotationSpeed * 0.1f;
            currentPitch -= lookInput.y * rotationSpeed * 0.1f;
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
        }

        // カメラの基本位置・向きを計算
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 lookTarget = target.position + Vector3.up * offset.y;
        Vector3 targetPosition = target.position + rotation * offset;

        // シェイクオフセットを計算して加算
        Vector3 shakeOffset = Vector3.zero;
        if (!isPaused && currentShakeTimer > 0f && currentShakeDuration > 0f)
        {
            currentShakeTimer -= Time.deltaTime;

            // 時間の経過とともに揺れを弱める
            float damper = Mathf.Clamp01(currentShakeTimer / currentShakeDuration);
            float x = Random.Range(-1f, 1f) * currentShakeMagnitude * damper;
            float y = Random.Range(-1f, 1f) * currentShakeMagnitude * damper;

            shakeOffset = rotation * new Vector3(x, y, 0f);
        }

        transform.position = targetPosition + shakeOffset;
        transform.LookAt(lookTarget + shakeOffset);
    }

    /// <summary>
    /// プレイヤー被弾イベントを受け取ってシェイクを開始する
    /// </summary>
    private void HandlePlayerDamaged(bool isGuardSuccess)
    {
        float magnitude = isGuardSuccess ? shakeMagnitude * guardShakeMultiplier : shakeMagnitude;
        if (magnitude <= 0f) return;

        TriggerShake(shakeDuration, magnitude);
    }

    /// <summary>
    /// 外部からも呼び出せるカメラシェイク実行メソッド
    /// </summary>
    public void TriggerShake(float duration, float magnitude)
    {
        currentShakeDuration = duration;
        currentShakeTimer = duration;
        currentShakeMagnitude = magnitude;
    }
}