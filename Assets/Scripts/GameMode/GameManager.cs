// Authors: [Jacky, Jeremy, Mark]

using System.Collections.Generic;
using Entities.Abstract;
using Entities.Unit.Behaviour;
using GameMode.Core;
using Gameplay.Wave;
using UnityEngine;
using GameCamera;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private EntityManager entityManager;
    private WaveManager waveManager;
    private LevelManager levelManager;
    private CameraController cameraController;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        cameraController = CameraController.Instance;
        cameraController.CenterOnGridSnap();
        // cameraController.CenterOnGridSmooth();
        // cameraController.Shake(0.1f);
        // cameraController.Shake(0.5f);
        // cameraController.Shake(1f);

        levelManager = LevelManager.GetInstance();
        waveManager = WaveManager.GetInstance();
        entityManager = EntityManager.GetInstance();

        // entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);
        // entityManager.GetEntity(EntityType.Chlorophyll, new Vector3(0, 3, -1), true, 10f);
        // entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);

        // EntitySentient s = (EntitySentient)entityManager.GetEntity(EntityType.UnitTestDemon, new Vector3(5, 0, -1), false, 0f);
        // s.AddDrop(new ChlorophyllDrop(10));

        // entityManager.GetEntity(EntityType.UnitTest, new Vector3(5, 2, -1), false, 0f);
        // entityManager.GetEntity(EntityType.UnitTestDemon, new Vector3(5, 0, -1), false, 0f);
        // entityManager.GetEntity(EntityType.CollectableTest, new Vector3(3, 3, -1), true, 0f);

        // AI moveset test
        // entityManager.GetEntity(EntityType.UnitTestDodgeRow, new Vector3(5, 2, -1));
        // entityManager.GetEntity(EntityType.UnitTestDodgeCol, new Vector3(5, 1, -1));
        // entityManager.GetEntity(EntityType.UnitTestDodgeAll, new Vector3(5, 3, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveInward, new Vector3(5, 4, -1));

        // Space out test
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(6, 4, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(6, 2, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(7, 2, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(8, 0, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(9, 3, -1));
        // entityManager.GetEntity(EntityType.UnitTestMoveSpaceOut, new Vector3(9, 4, -1));

        // Test Unit with all behaviours
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(5, 2, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(5, 3, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(6, 4, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(6, 1, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(7, 1, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(8, 1, -1));
        // entityManager.GetEntity(EntityType.UnitTestBuddha, new Vector3(9, 1, -1));

        // Test Bullet Enemy
        // entityManager.GetEntity(EntityType.BulletEnemy, new Vector3(5, 3, -1));
        // entityManager.GetEntity(EntityType.BulletEnemy, new Vector3(8, 1, -1));
        // entityManager.GetEntity(EntityType.BulletEnemy, new Vector3(8, 2, -1));
        // entityManager.GetEntity(EntityType.BulletEnemy, new Vector3(8, 3, -1));

        // Test Corruptor Enemy
        entityManager.GetEntity(EntityType.UnitCorruptor, GridHelper.RandomBackPosition());

        TokenedEntity UnitTestBuddha = new TokenedEntity(EntityType.UnitTestBuddha, 1, 10);
        TokenedEntity BulletEnemy = new TokenedEntity(EntityType.BulletEnemy, 1, 10);

        WeightedRandomEntity wave1Weights = new WeightedRandomEntity();
        wave1Weights.Add(UnitTestBuddha);

        WeightedRandomEntity wave2Weights = new WeightedRandomEntity();
        wave2Weights.Add(BulletEnemy);

        StandardWave wave1 = new StandardWave(wave1Weights, 10);

        StandardWave wave2 = new StandardWave(wave2Weights, 10);

        List<Wave> waves = new();
        waves.Add(wave1);
        waves.Add(wave2);

        LevelData testLevelData = new LevelData(Vector2Int.zero, 2, waves);
        Level testLevel = new Level(testLevelData);

        levelManager.LoadAndStart(testLevel);
    }

    void Update()
    {
        waveManager.Tick();
    }
}