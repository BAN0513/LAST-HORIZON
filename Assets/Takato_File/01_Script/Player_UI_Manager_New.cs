using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// プレイヤーのUI（体力・スタミナ等）を管理するクラス(New)
/// </summary>
public class Player_UI_Manager_New : MonoBehaviour
{
    [Header("プレイヤーの参照")]
    [SerializeField] private Player_Script_New playerScript;
    [Header("スキルコントローラーの参照")]   
    [SerializeField] private Player_SkillController_New skillController;

    [Header("UIコンポーネント参照")]
    [Space(10)]

    [Header("スタミナUI")]
    [SerializeField] private Image staminaFillImage;
    [SerializeField] private GameObject staminaUIRoot;

    [Header("体力UI")]
    [SerializeField] private Image healthFillImage;

    [Header("スキルゲージUI")]
    [SerializeField] private Image skillGaugeFillImage;

    [Header("スキルクールタイムUI（スロット0から順番に設定）")]
    [SerializeField] private Image[] skillCooldownFillImages;

    private void Awake()
    {
        if (playerScript == null || skillController == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                if (playerScript == null)
                {
                    playerScript = playerObject.GetComponent<Player_Script_New>();
                }
                if (skillController == null)
                {
                    skillController = playerObject.GetComponent<Player_SkillController_New>();
                }
            }
        }
    }

    private void Start()
    {
        // 初期状態は非表示にする
        if (staminaUIRoot != null)
        {
            staminaUIRoot.SetActive(false);
        }

        // 初期状態で体力を満タン表示にしておく
        if (playerScript != null)
        {
            UpdateHealthUI(playerScript.CurrentHealth, playerScript.CurrentHealth);
        }

        // クールタイムゲージを初期状態にする
        if (skillCooldownFillImages != null)
        {
            foreach (var fillImage in skillCooldownFillImages)
            {
                if (fillImage != null)
                {
                    fillImage.fillAmount = 0f;
                }
            }
        }

        // 初期状態でスキルゲージを満タン表示にする
        if (skillController != null)
        {
            UpdateSkillGaugeUI(skillController.CurrentSkillGauge, skillController.MaxSkillGauge);
        }
    }

    private void Update()
    {
        UpdateSkillCooldownUI();
    }

    private void OnEnable()
    {
        if (playerScript != null)
        {
            playerScript.OnStaminaChanged += UpdateStaminaUI;
            playerScript.OnHealthChanged += UpdateHealthUI;
        }

        if (skillController != null)
        {
            skillController.OnSkillGaugeChanged += UpdateSkillGaugeUI;
        }
    }

    private void OnDisable()
    {
        if (playerScript != null)
        {
            playerScript.OnStaminaChanged -= UpdateStaminaUI;
            playerScript.OnHealthChanged -= UpdateHealthUI;
        }

        if (skillController != null)
        {
            skillController.OnSkillGaugeChanged -= UpdateSkillGaugeUI;
        }
    }

    /// <summary>/// スタミナUIの表示を更新する/// </summary>
    private void UpdateStaminaUI(float currentStamina, float maxStamina)
    {
        if (staminaFillImage == null || maxStamina <= 0f) return;

        // 割合を計算
        float fillValue = Mathf.Clamp01(currentStamina / maxStamina);
        staminaFillImage.fillAmount = fillValue;

        if (staminaUIRoot != null)
        {
            //スタミナが最大値未満の場合にUIを表示する
            bool shouldShow = currentStamina < maxStamina;

            staminaUIRoot.SetActive(shouldShow); // UIの表示・非表示を切り替える
        }
    }

    /// <summary>///プレイヤーの体力UIの表示を更新する///</summary>
    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthFillImage == null || maxHealth <= 0f) return;

        // 割合を計算
        float fillValue = Mathf.Clamp01(currentHealth / maxHealth);
        healthFillImage.fillAmount = fillValue;
    }

    /// <summary>///スキルのクールタイムUIの表示を更新する /// </summary>
    private void UpdateSkillCooldownUI()
    {
        if (skillController == null || skillCooldownFillImages == null) return;

        for (int i = 0; i < skillCooldownFillImages.Length; i++)
        {
            if (skillCooldownFillImages[i] == null) continue;

            // スキルのクールタイム割合を取得してUIに反映
            skillCooldownFillImages[i].fillAmount = skillController.GetCooldownRatio(i);
        }
    }

    /// <summary>///スキルゲージUIの表示を更新する /// </summary>
    private void UpdateSkillGaugeUI(float currentGauge, float maxGauge)
    {
        if (skillGaugeFillImage == null || maxGauge <= 0f) return;

        float fillValue = Mathf.Clamp01(currentGauge / maxGauge);
        skillGaugeFillImage.fillAmount = fillValue;
    }
}