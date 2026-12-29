//who the fuck authored this file?

using System.IO;
using Entities.Collectable;
using Entities.Collectable.Base;
using Entities.Projectile;
using Entities.Unit;
using UnityEngine;

namespace Entities.Abstract
{
    public enum EntityClassification
    {
        Projectile,
        Unit,
        Collectable,
        Turret,
    }


    public class EntityType
    {
        /// <summary>
        /// (jacky) mainly used for distingushing units (i.e if we only pool "projectiles", this can help figure out if they actually are)
        /// </summary>
        private readonly EntityClassification _entityClassification;

        private readonly string _assetPath;
        private readonly GameObject _prefab;

        public EntityType(string assetPath, EntityClassification classification)
        {
            _entityClassification = classification;
            _assetPath = assetPath;
            _prefab = Resources.Load<GameObject>(assetPath);
            if (_prefab == null)
                throw new FileNotFoundException("[EntityType] Could not find the unit prefab:" + assetPath);
            switch (classification)
            {
                case EntityClassification.Unit:
                    case EntityClassification.Turret:
                    if (_prefab.GetComponent<EntityUnit>() == null)
                        throw new MissingComponentException(
                            "[EntityType] Entities of type Unit must have a class extending from type EntityUnit:" +
                            assetPath);
                    break;
                case EntityClassification.Projectile:
                    if (_prefab.GetComponent<EntityProjectile>() == null)
                        throw new MissingComponentException(
                            "[EntityType] Entities of type Projectile must have a class extending from type EntityProjectile:" +
                            assetPath);
                    break;

                case EntityClassification.Collectable:
                    if (_prefab.GetComponent<CollectableEntity>() == null)
                        throw new MissingComponentException(
                            "[EntityType] Entities of type Projectile must have a class extending from type CollectableEntity:" +
                            assetPath);
                    break;
                default:
                    throw new MissingComponentException(
                        "[EntityType] Classification not defined! Register it in the enum!");
            }
        }

        public EntityClassification GetEntityClassification()
        {
            return _entityClassification;
        }

        public string GetAssetPath()
        {
            return _assetPath;
        }

        public GameObject GetPrefab()
        {
            return _prefab;
        }

        
        //player
        //------------------------------------------------------------------------------------
        public static readonly EntityType Player =
            new EntityType("PlayerController/TestPlayerPrefabMiku", EntityClassification.Unit);

        
        //boss
        //------------------------------------------------------------------------------------
        
        public static readonly EntityType BossComponent = new EntityType("Entity/Unit/Prefabs/Boss/BossComponent", EntityClassification.Unit);
        public static readonly EntityType BossCore = new EntityType("Entity/Unit/Prefabs/Boss/BossCore", EntityClassification.Unit);

        
        //enemies
        //------------------------------------------------------------------------------------

        public static readonly EntityType Dummy = new EntityType("Entity/Unit/Prefabs/DummyEntity", EntityClassification.Unit);
        
        public static readonly EntityType UnitTestDodgeRow =
            new EntityType("Entity/Unit/Prefabs/UnitTestDodgeRow", EntityClassification.Unit);

        public static readonly EntityType UnitTestDodgeCol =
            new EntityType("Entity/Unit/Prefabs/UnitTestDodgeCol", EntityClassification.Unit);

        public static readonly EntityType UnitTestDodgeAll =
            new EntityType("Entity/Unit/Prefabs/UnitTestDodgeAll", EntityClassification.Unit);

        public static readonly EntityType UnitTestMoveInward =
            new EntityType("Entity/Unit/Prefabs/UnitTestMoveInward", EntityClassification.Unit);

        public static readonly EntityType UnitTestMoveSpaceOut =
            new EntityType("Entity/Unit/Prefabs/UnitTestMoveSpaceOut", EntityClassification.Unit);

        public static readonly EntityType UnitTestBuddha =
            new EntityType("Entity/Unit/Prefabs/UnitTestBuddha", EntityClassification.Unit);
        
        public static readonly EntityType UnitCorruptor =
            new EntityType("Entity/Unit/Prefabs/UnitCorruptor", EntityClassification.Unit);

        public static readonly EntityType UnitTestDemon =
            new EntityType("Entity/Unit/Prefabs/UnitTestDemon", EntityClassification.Unit);

        
        
        //turrets
        //------------------------------------------------------------------------------------
        
        public static readonly EntityType UnitTestTurret =
            new EntityType("Entity/Unit/Prefabs/TurretTest", EntityClassification.Turret);

        public static readonly EntityType UnitTestCloneTurret =
            new EntityType("Entity/Unit/Prefabs/CloneTurretTest", EntityClassification.Turret);

        public static readonly EntityType UnitTestTankTurret =
            new EntityType("Entity/Unit/Prefabs/TankTurretTest", EntityClassification.Turret);
        
        //projectiles
        //------------------------------------------------------------------------------------

        public static readonly EntityType ProjectilePea =
            new EntityType("Entity/Spells/Pea", EntityClassification.Projectile);

        public static readonly EntityType BulletEnemy =
            new EntityType("Entity/Unit/Prefabs/BulletEnemy", EntityClassification.Unit);

        public static readonly EntityType ProjectileBomb =
            new EntityType("Entity/Spells/Bomb", EntityClassification.Projectile);

        public static readonly EntityType ProjectileShootingStar =
            new EntityType("Entity/Spells/ShootingStar", EntityClassification.Projectile);
        
        
        
        //collectables
        //------------------------------------------------------------------------------------
        
        // Example of predefined collectable type.
        public static readonly EntityType Chlorophyll = new EntityType("Entity/Collectable/Prefabs/ChlorophyllCollectable",
            EntityClassification.Collectable);
    }
}
