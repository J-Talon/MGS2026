using System.Collections.Generic;
using Entities.Abstract;
using GameMode.LevelLogic.framework;
using GameMode.WaveController.Abstract;
using UnityEngine;

namespace GameMode.LevelLogic.Config
{
    [CreateAssetMenu(fileName = "DataLevel1", menuName = "ScriptableObjects/Level/Level1", order = 1)]
    public class Level1 : ScriptableObject, ILevelConfiguration
    {

        
        // in the interest of time, we are putting the level configuration into scriptable objects
        //this saves us needing to write a parser for levels.
        //we'll worry about a parser later after levelup
        
        
       [SerializeField] private Vector3 PlayerPosition;


       private Wave wave1 = new Wave(10, 4);
       private Wave wave2 = new Wave(40, 3);
       

       //unique id for the level
       public int LevelId() {
           return 1;
       }

       //For ui, if they need it
       public string LevelDisplayName() {
           return "Level1";
       }

       //builds the actual level for tbe level manager
       public Level Build()
       {
           wave1.Build(new StageBurstSpawn(0.5f))
               .Build(new StageWaitForSeconds(5))
               .Build(new StageBurstSpawn(0.5f))
               .Build(new StageWaitForSeconds(1));

           wave1.AddEntity(new PatternEnemyBack(EntityType.BulletEnemy), 2,0.4f);
           //wave1.AddEntity(new PatternEnemyBack(EntityType.UnitTestDemon), 5, 0.3f);

           //=====
           
           wave2.Build(new StageBurstSpawn(1f));
           wave2.AddEntity(new PatternEnemyBack(EntityType.UnitCorruptor), 5, 1f);
           
           //====
           
           Level level = new Level(PlayerPosition);
           level.Build(wave1);
           level.Build(wave2);

           return level;
       }
    }
}