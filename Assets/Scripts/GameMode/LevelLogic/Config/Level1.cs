using UnityEngine;

namespace GameMode.LevelLogic.Config
{
    [CreateAssetMenu(fileName = "DataLevel1", menuName = "ScriptableObjects/Level/Level1", order = 1)]
    public class Level1 : ScriptableObject, ILevelConfiguration
    {

        
        // in the interest of time, we are putting the level configuration into separate
       [SerializeField] private Vector2Int PlayerPosition;
       
       
       
       

       public int LevelId() {
           return 1;
       }

       public string LevelDisplayName() {
           return "Level1";
       }

       public Level Build() {
            return null;
        }
    }
}