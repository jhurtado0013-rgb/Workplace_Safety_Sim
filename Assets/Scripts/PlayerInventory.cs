using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public bool hasFireExtinguisher = false;
    public bool hasFireAlarm = false;

    public bool HasAllItems()
    {
        return hasFireExtinguisher && hasFireAlarm;
    }
}
