// Authors: [Jacky, Jeremy, Mark]


using Entities.Abstract;
using GameMode.Core;
using FX.Particle.Base;
using GameMode.LevelLogic;
using UnityEngine;
using GameCamera;

// using GameMode.Core;

namespace GameMode
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager instance;
        private EntityManager entityManager;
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
            entityManager = EntityManager.GetInstance();
            // entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);
            // entityManager.GetEntity(EntityType.Chlorophyll, new Vector3(0, 3, -1), true, 10f);
            // entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);

            // EntitySentient s =
            //     (EntitySentient)entityManager.GetEntity(EntityType.UnitTestDemon, new Vector3(5, 0, -1), false, 0f);
            // s.AddDrop(new ChlorophyllDrop(10));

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
            // entityManager.GetEntity(EntityType.UnitCorruptor, GridHelper.RandomBackPosition());
            // entityManager.GetEntity(EntityType.UnitCorruptor, GridHelper.RandomBackPosition());

            levelManager.LoadAndStart(EmbeddedLevel.Level1);
        }

        void Update()
        {
            levelManager.Tick();
        }
    }
}