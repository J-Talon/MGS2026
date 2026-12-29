// Authors: [Jacky, Jeremy, Mark]


using Effect.GridEffect;
using Entities.Abstract;
using GameMode.Core;
using FX.Particle.Base;
using GameMode.LevelLogic;
using UnityEngine;
using GameCamera;
using Grid;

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
            
            entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);
            
            entityManager.GetEntity(EntityType.Dummy, new Vector3(3, 1, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(2, 1, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(1, 1, 0), true);
            
            entityManager.GetEntity(EntityType.Dummy, new Vector3(3, 2, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(2, 2, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(1, 2, 0), true);
            
            entityManager.GetEntity(EntityType.Dummy, new Vector3(3, 3, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(2, 3, 0), true);
            entityManager.GetEntity(EntityType.Dummy, new Vector3(1, 3, 0), true);
            
            
            entityManager.GetEntity(EntityType.Dummy, new Vector3(6, 4, 0));
            entityManager.GetEntity(EntityType.Dummy, new Vector3(7, 4, 0));
            entityManager.GetEntity(EntityType.Dummy, new Vector3(8, 4, 0));
            //
            // entityManager.GetEntity(EntityType.BossCore, new Vector3(6, 3, 0));
            //
            // GridCell cell = GridManager.instance.GetTileByIndex(6, 0);
            // cell.AddEffect(new EffectBurning(cell, 30, false));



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

            //    levelManager.LoadAndStart(EmbeddedLevel.Level1);
        }

        void Update()
        {
            levelManager.Tick();
        }
    }
}