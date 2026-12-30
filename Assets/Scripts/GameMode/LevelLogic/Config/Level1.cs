
using Entities.Abstract;
using GameMode.LevelLogic.Component;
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


       private Wave wave1 = new Wave(40, 4);
       private Wave wave2 = new Wave(40, 3);
       private Wave wave3 = new Wave(70, 5);
       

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
           
           //this is quite an essay...
           //unfortunately there isn't a real good solution without a lot more architecture
           //so we might need to make do with this for now
           
           //geez this is gonna be one heck of a json / toml / etc file if this is parsed
           //we might needa make an editor for this if we decide to go forward with parsing
           
           //ioc container anyone?
           //hah I wish
           
           //wave1
           //=========================
           
           wave1.Build(new StageAddModifier(wave1, new ModifierChlorophyllDrop(2,10,10f)))
               .Build(new StageTimerSpawn(wave1,0.5f, 3, 0.25f,1))
               .Build(new StageWaitForVacancy(wave1, 4))
               .Build(new StageWaitForSeconds(wave1, 1))
               .Build(new StageBurstSpawn(wave1, 0.5f));

           wave1.InitialEntity(new PatternEnemyBack(EntityType.BulletEnemy), 2,0.4f);
           
            // // Uncomment this to test enemy explosions
            // wave1.Build(new StageAddModifier(wave1, new ModifierChlorophyllDrop(2,10,10f)))
            //    .Build(new StageTimerSpawn(wave1,0.5f, 3, 0.25f,1));
            // wave1.InitialEntity(new PatternEnemyBack(EntityType.UnitTestDemon), 2,0.4f);
           
           //wave2
           //=========================

           wave2.Build(new StageWaitForSeconds(wave2, 3))
               .Build(new StageCompound(wave2, 
                    new StageBurstSpawn(wave2,0.5f),
                    new StageTimerSpawn(wave2, 0.4f, 1, 0, 1)
                   ));

           wave2.InitialEntity(new PatternEnemyRandom(EntityType.BulletEnemy), 1, 1);
           wave2.InitialEntity(new PatternEnemyBack(EntityType.UnitCorruptor), 10, 0.2f);
           
           //wave3
           //=========================


           wave3.Build(new StageWaitForSeconds(wave3, 3))
               .Build(new StageCompound(wave3,
                   new StageBurstSpawn(wave3, 0.25f),
                   new StageTimerSpawn(wave3, 0.4f, 1, 1, 1)
               ));


           wave3.InitialEntity(new PatternEnemyRandom(EntityType.UnitTestDemon), 5, 0.15f);
           wave3.InitialEntity(new PatternEnemyBack(EntityType.UnitCorruptor), 5, 0.2f);
           wave3.InitialEntity(new PatternEnemyRandom(EntityType.BulletEnemy), 1, 2f);
           
    
           //building
           //===================================
           Level level = new Level(PlayerPosition);
           level.Build(wave1)
               .Build(wave2)
               .Build(wave3);

           return level;
       }
    }
}