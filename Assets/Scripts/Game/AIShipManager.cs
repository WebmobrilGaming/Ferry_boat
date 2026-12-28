using Ferry.Config;
using Ferry.Loading;
using Ferry.Ship;
using FerryBoat.Actions;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AIShipManager : MonoBehaviour
{
    private DifficultyLevel level;

    public List<GameObject> mShips = new List<GameObject>();

    void Awake()
    {
        this.level=GetDifficultyLevel();
        
    }

    private void OnEnable()
    {
        Act.EnableUser += EnableShipAction;
        Act.EnableShip += EnableShip;   
    }

    private void OnDisable()
    {
        Act.EnableUser -= EnableShipAction;
        Act.EnableShip -= EnableShip;
    }

    private void EnableShipAction(bool enable)
    {
        if (!enable)
            return;

        SpawnShips();      
    }

    public void SpawnShips()
    {
        if(level != DifficultyLevel.hard)
         mShips.ForEach(sh =>  sh.SetActive(false));
        else
            mShips.Take(mShips.Count - 1).ToList().ForEach(sh => sh.SetActive(false));

        int count = level switch
        {
            DifficultyLevel.easy => 1,
            DifficultyLevel.medium => 2,
            DifficultyLevel.hard => 2
        };

        StartCoroutine(AiShipSpawnTime(count));
        // List<GameObject> ships = mShips.Take(count).ToList();
        // ships.ForEach(sh => sh.SetActive(true));

        PathFollower pathFollower = mShips[0].GetComponent<PathFollower>();
        pathFollower.TargetDuration = level == DifficultyLevel.easy ? 900f : 800f;
    }

    public void EnableShip(int index)
    {
        mShips[index].SetActive(true);
    }

    private DifficultyLevel GetDifficultyLevel()
    {
        if (PlayerPrefs.HasKey("Settings"))
        {
            string json = PlayerPrefs.GetString("Settings");
            var loaded = JsonConvert.DeserializeObject<SettingsData>(json);
            return loaded.level;
        }
        return DifficultyLevel.easy;
    }
    
   IEnumerator AiShipSpawnTime(int count)  // Ai ships will start after 20 sec 
    {   
        
        yield return new WaitForSecondsRealtime(1f);
        List<GameObject> ships = mShips.Take(count).ToList();
        ships.ForEach(sh => sh.SetActive(true));

    }
}
