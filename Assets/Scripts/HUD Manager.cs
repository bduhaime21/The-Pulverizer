using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Refernces")]
    public GameObject PlayerHUD;

    [Header("Score")]
    public TextMeshProUGUI TextCurrentScore;
    [Header("Wave")]
    public TextMeshProUGUI TextCurrentWave;

    [Header("Weapon UI")]
    public TextMeshProUGUI TextCurrentAmmo;
    public TextMeshProUGUI TextAmmoPool;

    [Tooltip("Private")]
    private int CurrentScore = 0;
    private int CurrentWave = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        PlayerHUD.SetActive(true);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TextCurrentScore.text = "0";
        TextCurrentWave.text = "0";
    }

    public void UpdateScoreText(int score)
    {
        CurrentScore += score;
        TextCurrentScore.text = CurrentScore.ToString();
    }

    
    public void UpdateWaveText()
    {
        CurrentWave++;
        TextCurrentWave.text = CurrentWave.ToString();
    }

    public void UpdateCurrentAmmoHUD(int current)
    {
        if (TextCurrentAmmo != null)
            TextCurrentAmmo.text = current.ToString();
    }
    public void UpdateAmmoPoolHUD(int ammoPoolChange)
    {
        if (TextAmmoPool != null)
            TextAmmoPool.text = ammoPoolChange.ToString();
    }

    public void SetAmmoPoolHUD(int maxAmmoPool)
    {
        if (TextAmmoPool != null)
            TextAmmoPool.text = maxAmmoPool.ToString();
    }
}
