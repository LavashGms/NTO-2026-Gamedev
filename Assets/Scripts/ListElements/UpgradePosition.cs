using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UpgradePosition : MonoBehaviour
{
    [SerializeField] private Image upgradeIcon;
    [SerializeField] private TextMeshProUGUI upgradeHeaderText;
    [SerializeField] private TextMeshProUGUI upgradeDescriptionText;
    [SerializeField] private TextMeshProUGUI currentValueText;
    [SerializeField] private TextMeshProUGUI nextValueText;
    [SerializeField] private TextMeshProUGUI currentLevelText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TextMeshProUGUI upgradePriceText;

    public IUpgradeable upgradeable { get; private set; }
    public event Action upgrade;

    public void Set(IUpgradeable upgradeable)
    {
        this.upgradeable = upgradeable;
        var info = upgradeable.UpgradeInfo;
        upgradeIcon.sprite = info.icon;
        upgradeHeaderText.text = info.header;
        upgradeDescriptionText.text = info.description;
        UpdateInfo();
    }
    public void UpdateInfo()
    {
        int currLevel = upgradeable.CurrentLevel;
        int maxLevel = upgradeable.MaxLevel;
        currentValueText.text = upgradeable.ReadValue(currLevel);
        nextValueText.text = upgradeable.ReadValue(currLevel + 1);
        currentLevelText.text = $"{currLevel}/{maxLevel}";
        upgradeButton.interactable = (currLevel < maxLevel) && (GameManager.singleton.coins >= upgradeable.CalculateUpgradePrice(currLevel));
        upgradePriceText.text = currLevel >= maxLevel ? "Максимально" : $"Улучшить\n({upgradeable.CalculateUpgradePrice(currLevel)})";
    }

    public void Upgrade()
    {
        if (GameManager.singleton.coins >= upgradeable.CalculateUpgradePrice(upgradeable.CurrentLevel))
        {
            upgradeable.Upgrade();
            UpdateInfo();
            upgrade?.Invoke();
        }
    }
}