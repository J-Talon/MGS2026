// Authors: [Jacky, Jeremy, Mark]

using Entities.Abstract;
using Gameplay.Wave;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private EntityManager entityManager;
    private WaveManager waveManager;
    private LevelManager levelManager;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        levelManager = LevelManager.GetInstance();
        waveManager = WaveManager.GetInstance();
        entityManager = EntityManager.GetInstance();
        // entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);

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

        LevelData testLevelData = Resources.Load<LevelData>("Level/TestLevel/TestLevelData");
        Level testLevel = new Level(testLevelData);

        levelManager.LoadAndStart(testLevel);
    }

    void Update()
    {
        waveManager.Update();
    }
}
