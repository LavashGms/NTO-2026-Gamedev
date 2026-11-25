using UnityEngine;

public interface IUpgradeable
{
    int CurrentLevel { get; }
    int MaxLevel { get; }
    (Sprite icon, string header, string description) UpgradeInfo { get; }
    int CalculateUpgradePrice(int level);
    string ReadValue(int level);
    void Upgrade();
}