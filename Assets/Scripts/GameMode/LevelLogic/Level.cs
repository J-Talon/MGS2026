// Nov 29: Wilson

using System;
using System.Collections;
using Entities.Abstract;
using Entities.Collectable.Base;
using Event;
using Gameplay.Wave;
using Grid;
using UnityEngine;

public class Level
{
    protected GameManager gameManager;
    protected WaveManager waveManager; 
    protected IGridSystemView gridManager;
    protected EntityManager entityManager;
    protected Entity player;
    //protected Entity player2;
    //protected Entity player3;
    protected LevelData data;
    
    protected int currentChlorophyllDrops;
    

    public Level(LevelData data)
    {
        // why are they all different
        waveManager = WaveManager.GetInstance();
        entityManager = EntityManager.GetInstance();
        gridManager  = GridManager.instance;
        gameManager = GameManager.instance;

        this.data = data;

        GameplayEvents.Level.waveEnded.AddEventListener(OnWaveEnded);
        GameplayEvents.EntityEvents.CollectableDespawnEvent.AddEventListener(OnPickupDespawn);
    }
    
    
    //event listener
    protected void OnWaveEnded(ValueTuple _)
    {
        // in dev (aka change this to add the shop menu and stuff)
        Debug.Log("Wave ended");
        gameManager.StartCoroutine(PlayNextAfter(3)); // temporary!!
    }


    //event listener
    private void OnPickupDespawn(CollectableEntity collectable) {
        if (collectable.GetEntityType() == EntityType.Chlorophyll)
            currentChlorophyllDrops--;
    }


    //--------------------------------------------------------

    // Start the level
    public void Start()
    {
        // Spawn player
        player = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x, data.playerSpawnPoint.y, -1), true);
        //player2 = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x + 1, data.playerSpawnPoint.y, -1), true);
        //player3 = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x + 2, data.playerSpawnPoint.y, -1), true);

        // Clear the previous waves
        waveManager.ClearWaves();

        // Add all level waves
        foreach (Wave wave in data.waves)
        {
            Debug.Log("added wave");
            waveManager.AddWave(wave);
        }

        // Start the first wave
        waveManager.PlayNextWave();
    }

    // Ends the level
    public void End()
    {
        // Despawn the player
        player.Despawn();
        waveManager.ClearWaves();
        
        
        GameplayEvents.Level.waveEnded.RemoveEventListener(OnWaveEnded);
        GameplayEvents.EntityEvents.CollectableDespawnEvent.RemoveEventListener(OnPickupDespawn);
    }
    

    // temp
    IEnumerator PlayNextAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        if (!waveManager.PlayNextWave())
        {
            End();
        }
    }
}