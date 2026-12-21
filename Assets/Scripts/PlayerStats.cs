using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;
    public bool HavePostponment;
    public bool SkipCheckpoint;
    public bool knowTheNewHouse;
    public int hasCalledHer = 0;
    public bool BoughtAHouseToHerFamily;
    public bool BoughtAMedicineToHerMother;
    public bool AskedHerNeighbor;
    public bool ConnectedOverWifi; // won the DrunkWifi call
    public bool IsOutside;         // crossed the sea with the smuggler

    private void Awake()
    {
        Instance = this;
    }
}
