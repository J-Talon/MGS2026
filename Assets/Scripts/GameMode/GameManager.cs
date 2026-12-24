// Authors: [Jacky, Jeremy, Mark]


using Entities.Abstract;
using GameMode.Core;
using FX.Particle.Base;
using GameMode.LevelLogic;
using UnityEngine;

namespace GameMode
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager instance;
        private EntityManager entityManager;
        private LevelManager levelManager;

        void Start()
        {
            if (instance == null)
            {
                instance = this;
            }

            levelManager = LevelManager.GetInstance();
            entityManager = EntityManager.GetInstance();
            
            entityManager.GetEntity(EntityType.Player, new Vector3(0, 0, -1), true);
            
            entityManager.GetEntity(EntityType.Dummy, new Vector3(5, 4, 0));

            entityManager.GetEntity(EntityType.BossCore, new Vector3(6, 3, 0));







            //     levelManager.LoadAndStart(EmbeddedLevel.Level1);
        }

        void Update() {
            levelManager.Tick();
        }
    }
}