using UnityEngine;

public class PlayerInventory : ILocatableService
{
    public int Hints { get; private set; }
    public bool ShouldUnregisterOnSceneChange => true;
    public void Initialize()
    {
        ServiceLocator.Instance.Register(this);
        Hints = 999;
    }

    public void IncreaseHints(int hintAmount = 1)
    {
        Hints += hintAmount;
    }
    public bool TryUseHint()
    {
        if (Hints > 0)
        {
            Hints--;
            return true;
        }
        return false;
    }
}
