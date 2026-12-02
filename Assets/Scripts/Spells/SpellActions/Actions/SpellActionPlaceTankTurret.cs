//author - Angad -> Nov 28, 2026

using Entities.Abstract;
using Grid;
using UnityEngine;

//beginning action
//for placing a turret in front of the player, basically only for the turret, go figure
public class SpellActionPlaceTankTurret : SpellAction
{
    public override void OnPerformAction()
    {
        MakeTankTurret();
        EndAction(); //set the finish flag
    }

    //make Turret
    private void MakeTankTurret()
    {
        IGridSystemView gridView = GridManager.instance;
        Vector2Int frontOfPlayer = Vector2Int.RoundToInt(castingData.spellCaster.transform.position) + Vector2Int.right;
        GridCell targetTile = gridView.GetTileAtPosition(frontOfPlayer);
        if (targetTile != null)
        {
            if (targetTile.isOccupied == false && targetTile.isFriendly == true)
            {
                Entity tankTurret = EntityManager.GetInstance().GetEntity(EntityType.UnitTestTankTurret, new Vector3(frontOfPlayer.x, frontOfPlayer.y, -1), true, 0f);
            }
        }
    }
}
