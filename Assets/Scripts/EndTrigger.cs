using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    [SerializeField] private Sprite Wedding;
    [SerializeField] private Sprite FamilyMember;
    [SerializeField] private Sprite Refused;
    [SerializeField] private Sprite hasnotCalled;
    [SerializeField] private Sprite Died;
    [SerializeField] private Sprite Moved;

    
    private void DecideEnd()
    {
        var currentYear = MonthYearTracker.Instance.currentYear;
        var currentMonth = MonthYearTracker.Instance.currentMonthNumber;
        if (GameManager.Instance.neighborhoodFate == NeighborhoodFateType.Bombed)
        {
            if (!PlayerStats.Instance.BoughtAHouseToHerFamily)
            {
                
                if (currentYear > 2024 ||(currentYear == 2024 && currentMonth > 10))
                {
                    //Died
                    return;
                }
            }
        }else if(GameManager.Instance.neighborhoodFate == NeighborhoodFateType.Dicplaced)
        {
            if (!PlayerStats.Instance.AskedHerNeighbor)
            {
                //Empty
                return;
            }
        }
        if(currentYear == 2024 && currentMonth == 12)
        {
            //lucky
            return;
        }
        if(PlayerStats.Instance.hasCalledHer < 1)
        {
            //hasnotCalled
            return;
        }
        else if (Player.Instance.currency > 5)
        {
            if(PlayerStats.Instance.BoughtAHouseToHerFamily || PlayerStats.Instance.BoughtAMedicineToHerMother)
            {
                //familyMember
                return;
            }
        }
        if(Player.Instance.currency > 8)
        {
            //Wedding
            return;
        }
        else
        {
            //Refused
            return;
        }
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out Player player))
        {
            DecideEnd();
        }
    }
}
