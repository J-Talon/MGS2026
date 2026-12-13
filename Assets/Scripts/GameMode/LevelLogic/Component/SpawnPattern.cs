using Entities.Abstract;
using GameMode.Core;
using Grid;
using JetBrains.Annotations;

namespace GameMode.LevelLogic.Component
{

    public abstract class SpawnPattern
    {
        
        protected readonly EntityType entity;
        protected readonly bool isFriendly;
        protected readonly float lifeSpan;
        
        public SpawnPattern(EntityType entity, bool isFriendly, float lifeSpan) {
            this.entity = entity;
            this.isFriendly = isFriendly;
            this.lifeSpan = lifeSpan;

        }
        
        
        [CanBeNull]
        public abstract GridCell NextPosition();

        public virtual EntityType GetEntityType() {
            return entity;
        }

        [CanBeNull]
        public virtual Entity Spawn() {
            GridCell cell = NextPosition();
            if (cell == null) return null;
            
            return EntityManager.GetInstance().GetEntity(entity, cell, isFriendly, lifeSpan);
        }

    }
    
    //--------------------------------------------------------------------------------


    public class PatternEnemyRandom : SpawnPattern {
        public PatternEnemyRandom(EntityType entity, bool isFriendly = false, float lifeSpan = 0) : base(entity, isFriendly, lifeSpan) { }
        
        public override GridCell NextPosition() {
            return GridHelper.RandomEnemyPosition();
        }
        
    }

    public class PatternEnemyBack: SpawnPattern {
        
        public PatternEnemyBack(EntityType entity, bool isFriendly = false, float lifeSpan = 0) : base(entity, isFriendly, lifeSpan) { }
        
        public override GridCell NextPosition() {
            return GridHelper.RandomBackPosition();
        }
    }
    
    
    public class PatternFriendlyRandom: SpawnPattern {
        
        public PatternFriendlyRandom(EntityType entity, bool isFriendly = false, float lifeSpan = 0) : base(entity, isFriendly, lifeSpan) { }
        
        public override GridCell NextPosition() {
            return GridHelper.RandomFriendlyPosition();
        }
    }



}