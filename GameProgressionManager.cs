using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class VehicleData
{
    public string vehicleName;
    public GameObject vehiclePrefab;
    public int cost;
    public float baseSpeed = 22f;
    public float baseTorque = 1500f;
    public float baseGrip = 1.0f;
    public float baseFuel = 100f;
    public bool isUnlocked;

    public int engineLevel = 1;
    public int tireLevel = 1;
    public int fuelLevel = 1;
}

public class GameProgressionManager : MonoBehaviour
{
    public static GameProgressionManager Instance;

    [Header("Player Stats")]
    public int coins = 1000;
    public int currentLevel = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 100f;

    [Header("Vehicles")]
    public List<VehicleData> vehicles;
    public Transform spawnPoint;
    [HideInInspector] public GameObject activeVehicle;
    [HideInInspector] public MountainVehicleController activeController;
    public int selectedVehicleIndex = 0;

    [Header("World Mountains (Lat, Lon, Elevation)")]
    public string[] mountainNames = {
        "Gangkhar Puensum (Bhutan)",
        "Mount Everest (Nepal/Tibet)",
        "K2 (Pakistan/China)",
        "Mount Fuji (Japan)",
        "Matterhorn (Switzerland)",
        "Denali (USA)",
        "Kilimanjaro (Tanzania)"
    };
    public Vector3[] mountainCoordinates = {
        new Vector3(28.0486f, 90.4539f, 7570f),
        new Vector3(27.9881f, 86.9250f, 8848f),
        new Vector3(35.8808f, 76.5155f, 8611f),
        new Vector3(35.3606f, 138.7274f, 3776f),
        new Vector3(45.9766f, 7.6585f, 4478f),
        new Vector3(63.0692f, -151.0070f, 6190f),
        new Vector3(-3.0674f, 37.3556f, 5895f)
    };

    void Awake()
    {
        Instance = this;
        LoadProgress();
    }

    void Start()
    {
        SpawnVehicle(selectedVehicleIndex);
    }

    public VehicleData CurrentVehicle => vehicles[selectedVehicleIndex];

    public void AddClimbProgress(float altitudeGained)
    {
        if (altitudeGained <= 0) return;

        coins += Mathf.RoundToInt(altitudeGained * 2f);
        currentXP += altitudeGained * 5f;

        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLevel++;
            xpToNextLevel *= 1.25f;
        }
        SaveProgress();
    }

    public void BuyOrSelectVehicle(int index)
    {
        VehicleData v = vehicles[index];
        if (v.isUnlocked)
        {
            selectedVehicleIndex = index;
            SpawnVehicle(index);
        }
        else if (coins >= v.cost)
        {
            coins -= v.cost;
            v.isUnlocked = true;
            selectedVehicleIndex = index;
            SpawnVehicle(index);
            SaveProgress();
        }
    }

    public int GetUpgradeCost(int currentUpgradeLevel)
    {
        return currentUpgradeLevel * 250;
    }

    public void UpgradeEngine()
    {
        VehicleData v = CurrentVehicle;
        int cost = GetUpgradeCost(v.engineLevel);
        if (v.engineLevel < 5 && coins >= cost)
        {
            coins -= cost;
            v.engineLevel++;
            ApplyUpgradesToActiveVehicle();
            SaveProgress();
        }
    }

    public void UpgradeTires()
    {
        VehicleData v = CurrentVehicle;
        int cost = GetUpgradeCost(v.tireLevel);
        if (v.tireLevel < 5 && coins >= cost)
        {
            coins -= cost;
            v.tireLevel++;
            ApplyUpgradesToActiveVehicle();
            SaveProgress();
        }
    }

    public void UpgradeFuel()
    {
        VehicleData v = CurrentVehicle;
        int cost = GetUpgradeCost(v.fuelLevel);
        if (v.fuelLevel < 5 && coins >= cost)
        {
            coins -= cost;
            v.fuelLevel++;
            ApplyUpgradesToActiveVehicle();
            SaveProgress();
        }
    }

    public void SpawnVehicle(int index)
    {
        if (activeVehicle != null) Destroy(activeVehicle);
        activeVehicle = Instantiate(vehicles[index].vehiclePrefab, spawnPoint.position, spawnPoint.rotation);
        activeController = activeVehicle.GetComponent<MountainVehicleController>();
        ApplyUpgradesToActiveVehicle();
    }

    void ApplyUpgradesToActiveVehicle()
    {
        if (activeController == null) return;
        VehicleData v = CurrentVehicle;

        activeController.motorTorque = v.baseTorque + (v.engineLevel - 1) * 450f;
        activeController.maxSpeed = v.baseSpeed + (v.engineLevel - 1) * 4f;
        activeController.tireGripMultiplier = v.baseGrip + (v.tireLevel - 1) * 0.25f;
        activeController.maxFuel = v.baseFuel + (v.fuelLevel - 1) * 35f;
        activeController.RefillFuel();
        activeController.ApplyTireGrip();
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.SetInt("Level", currentLevel);
        PlayerPrefs.SetFloat("XP", currentXP);
        PlayerPrefs.SetInt("SelectedVehicle", selectedVehicleIndex);

        for (int i = 0; i < vehicles.Count; i++)
        {
            PlayerPrefs.SetInt($"V_Unlocked_{i}", vehicles[i].isUnlocked ? 1 : 0);
            PlayerPrefs.SetInt($"V_Engine_{i}", vehicles[i].engineLevel);
            PlayerPrefs.SetInt($"V_Tire_{i}", vehicles[i].tireLevel);
            PlayerPrefs.SetInt($"V_Fuel_{i}", vehicles[i].fuelLevel);
        }
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        coins = PlayerPrefs.GetInt("Coins", 1000);
        currentLevel = PlayerPrefs.GetInt("Level", 1);
        currentXP = PlayerPrefs.GetFloat("XP", 0f);
        selectedVehicleIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);

        if (vehicles.Count > 0) vehicles[0].isUnlocked = true;

        for (int i = 0; i < vehicles.Count; i++)
        {
            if (i > 0) vehicles[i].isUnlocked = PlayerPrefs.GetInt($"V_Unlocked_{i}", 0) == 1;
            vehicles[i].engineLevel = PlayerPrefs.GetInt($"V_Engine_{i}", 1);
            vehicles[i].tireLevel = PlayerPrefs.GetInt($"V_Tire_{i}", 1);
            vehicles[i].fuelLevel = PlayerPrefs.GetInt($"V_Fuel_{i}", 1);
        }
    }
}
