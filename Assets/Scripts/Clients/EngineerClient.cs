using UnityEngine;

public class EngineerClient : Client
{
    public override void OnCheckout()
    {
        base.OnCheckout();
        GameManager.singleton.UnlockUpgradeMenu();
    }
    public override void Finished(bool successed)
    {
        GameManager.singleton.LockUpgradeMenu();
        base.Finished(successed);
    }
}