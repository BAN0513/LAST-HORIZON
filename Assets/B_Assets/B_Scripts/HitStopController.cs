using UnityEngine;

public class HitStopController : MonoBehaviour
{
    [SerializeField] private float hitStopTime;
    [SerializeField] private float shakePower = 0.1f;
    private float timer = 0.0f;
    static public bool IsHitStop = false;
    Camera mainCamera;
    Vector3 pos = new Vector3(0, 0, 0);
    Vector3 baseCameraPosition = new Vector3(0, 0, 0);

    private void Awake()
    {
        mainCamera = Camera.main;

        if (mainCamera == null) { Debug.LogError("ÉÅÉCÉìÉJÉÅÉâÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩÅB"); }
    }

    private void Update()
    {
        if (IsHitStop)
        {
            pos += mainCamera.transform.right * Random.Range(-shakePower, shakePower) + mainCamera.transform.up * Random.Range(-shakePower, shakePower);
            
            mainCamera.transform.position = pos;

            timer -= Time.unscaledDeltaTime;

            pos = baseCameraPosition;

            if (timer <= 0.0f)
            {
                IsHitStop = false;
                Time.timeScale = 1.0f;

                mainCamera.transform.position = baseCameraPosition;
            }
        }
    }

    public void HitStopStart()
    {
        timer = hitStopTime;
        Time.timeScale = 0.0f;
        baseCameraPosition = mainCamera.transform.position;
        pos = baseCameraPosition;

        IsHitStop = true;
    }
}
