using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MountainGameHUD : MonoBehaviour
{
    [Header("Top HUD Elements")]
    public Text coinsText;
    public Text levelText;
    public Slider xpSlider;
    public Text altitudeText;
    public Slider fuelSlider;
    public GameObject outOfFuelPanel;

    [Header("Mountain Selector")]
    public Dropdown mountainDropdown;
    public MountainSelector mountainSelector;

    [Header("Garage & Upgrade Shop Panel")]
    public GameObject garagePanel;
    public Text vehicleNameText;
    public Text vehicleActionBtnText;
    public Text engineUpgradeText;
    public Text tireUpgradeText;
    public Text fuelUpgradeText;

    private int viewingVehicleIndex = 0;

    void Start()
    {
        if (outOfFuelPanel != null) outOfFuelPanel.SetActive(false);
        if (garagePanel != null) garagePanel.SetActive(false);

        if (mountainDropdown != null && GameProgressionManager.Instance != null)
        {
            mountainDropdown.ClearOptions();
            mountainDropdown.AddOptions(new List<string>(GameProgressionManager.Instance.mountainNames));
            mountainDropdown.onValueChanged.AddListener(OnMountainChanged);
        }
    }

    void Update()
    {
        GameProgressionManager gm = GameProgressionManager.Instance;
        if (gm == null) return;

        if (coinsText != null) coinsText.text = "Coins: " + gm.coins;
        if (levelText != null) levelText.text = "LVL " + gm.currentLevel;
        if (xpSlider != null) xpSlider.value = gm.currentXP / gm.xpToNextLevel;

        MountainVehicleController v = gm.activeController;
        if (v != null)
        {
            if (altitudeText != null) altitudeText.text = $"Altitude: {v.GetClimbedMeters():F0} m";
            if (fuelSlider != null) fuelSlider.value = v.currentFuel / v.maxFuel;

            if (outOfFuelPanel != null)
            {
                outOfFuelPanel.SetActive(v.currentFuel <= 0f);
            }
        }
    }

    void OnMountainChanged(int index)
    {
        if (mountainSelector != null) mountainSelector.SelectMountain(index);
        RestartClimb();
    }

    public void RestartClimb()
    {
        GameProgressionManager gm = GameProgressionManager.Instance;
        if (gm != null)
        {
            gm.SpawnVehicle(gm.selectedVehicleIndex);
            if (outOfFuelPanel != null) outOfFuelPanel.SetActive(false);
        }
    }

    public void ToggleGarage()
    {
        bool open = !garagePanel.activeSelf;
        garagePanel.SetActive(open);
        if (open)
        {
            viewingVehicleIndex = GameProgressionManager.Instance.selectedVehicleIndex;
            RefreshGarageUI();
        }
    }

    public void NextVehicle()
    {
        int count = GameProgressionManager.Instance.vehicles.Count;
        viewingVehicleIndex = (viewingVehicleIndex + 1) % count;
        RefreshGarageUI();
    }

    public void PreviousVehicle()
    {
        int count = GameProgressionManager.Instance.vehicles.Count;
        viewingVehicleIndex = (viewingVehicleIndex - 1 + count) % count;
        RefreshGarageUI();
    }

    public void OnBuyOrSelectClicked()
    {
        GameProgressionManager.Instance.BuyOrSelectVehicle(viewingVehicleIndex);
        RefreshGarageUI();
    }

    public void OnUpgradeEngineClicked()
    {
        GameProgressionManager.Instance.UpgradeEngine();
        RefreshGarageUI();
    }

    public void OnUpgradeTiresClicked()
    {
        GameProgressionManager.Instance.UpgradeTires();
        RefreshGarageUI();
    }

    public void OnUpgradeFuelClicked()
    {
        GameProgressionManager.Instance.UpgradeFuel();
        RefreshGarageUI();
    }

    void RefreshGarageUI()
    {
        GameProgressionManager gm = GameProgressionManager.Instance;
        VehicleData v = gm.vehicles[viewingVehicleIndex];

        if (vehicleNameText != null) vehicleNameText.text = v.vehicleName;

        if (vehicleActionBtnText != null)
        {
            if (gm.selectedVehicleIndex == viewingVehicleIndex)
                vehicleActionBtnText.text = "EQUIPPED";
            else if (v.isUnlocked)
                vehicleActionBtnText.text = "SELECT";
            else
                vehicleActionBtnText.text = $"BUY ({v.cost} Coins)";
        }

        VehicleData active = gm.CurrentVehicle;
        if (engineUpgradeText != null)
            engineUpgradeText.text = active.engineLevel >= 5 ? "Engine MAX" : $"Engine Lv.{active.engineLevel} ({gm.GetUpgradeCost(active.engineLevel)})";
        if (tireUpgradeText != null)
            tireUpgradeText.text = active.tireLevel >= 5 ? "Tires MAX" : $"Tires Lv.{active.tireLevel} ({gm.GetUpgradeCost(active.tireLevel)})";
        if (fuelUpgradeText != null)
            fuelUpgradeText.text = active.fuelLevel >= 5 ? "Fuel MAX" : $"Fuel Lv.{active.fuelLevel} ({gm.GetUpgradeCost(active.fuelLevel)})";
    }
}
