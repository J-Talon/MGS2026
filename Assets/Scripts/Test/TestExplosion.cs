// Author: Jeremy

using Explosions;

using Grid;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Test script for creating explosions in the game. This script allows you to specify the source of the explosion, its position, type, size, and damage.
/// Click on a GridCell to spawn the explosion at that location. The explosion will be created based on the specified parameters.
/// </summary>
public class TestExplosion : MonoBehaviour
{
    private GridCell selectedCell;
    public int delaySeconds;
    public bool addDelay;

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        int delay = addDelay ? delaySeconds : 0;

        Camera camera = Camera.main;
        if (camera == null)
            return;

        Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        selectedCell = null;
        float nearestDistance = float.MaxValue;

        // Use rendered bounds instead of a physics raycast so cells do not need colliders.
        foreach (GridCell cell in Object.FindObjectsByType<GridCell>(FindObjectsSortMode.None))
        {
            foreach (Renderer cellRenderer in cell.GetComponentsInChildren<Renderer>())
            {
                if (cellRenderer.bounds.IntersectRay(ray, out float distance) && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    selectedCell = cell;
                }
            }
        }

        Debug.Log(selectedCell != null ? $"Selected cell: {selectedCell.name}" : "No cell selected");
        if (selectedCell)
        {
            // Cross 1,1
            // new Explosion(
            //     new ExplosionPatternCross(1, 1),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageScale(2f),
            //     1f,
            //     null
            // ).Detonate();

            // Cross 2, 2
            // new Explosion(
            //     new ExplosionPatternCross(2, 2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageScale(2f),
            //     1f,
            //     null
            // ).Detonate();

            // Bomb Template
            // ExplosionBomb.Create(selectedCell.GetCellPosition(), null).Detonate();

            // Diagonal 2
            // new Explosion(
            //     new ExplosionPatternDiagonal(2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageScale(2f),
            //     1f,
            //     null
            // ).Detonate();

            // Laser down 2
            // new Explosion(
            //     new ExplosionPatternLazer(Vector2Int.down, 2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageScale(2f),
            //     1f,
            //     null
            // ).Detonate();

            // Player Laser
            // ExplosionLaserPlayer.Create(
            //     selectedCell.GetCellPosition(),
            //     3f,
            //     null
            // ).Detonate();

            // Enemy Laser
            // ExplosionLaserEnemy.Create(
            //     selectedCell.GetCellPosition().x,
            //     4f,
            //     null
            // ).Detonate();

            // Quad 2, 2
            // new Explosion(
            //     new ExplosionPatternQuad(2, 2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageScale(2f),
            //     1f,
            //     null
            // ).Detonate();

            // Trap Template
            // ExplosionTrap.Create(selectedCell.GetCellPosition(), null).Detonate();

            // Whip Template
            ExplosionWhip.Create(selectedCell.GetCellPosition(), null).Detonate(delay);

            // Ranged Quad 2, 2; Decreases from center
            // new Explosion(
            //     new ExplosionPatternQuad(2, 2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageRange(1f, null, -2f),
            //     6f,
            //     null
            // ).Detonate();

            // Ranged Quad 2, 2; Increases from center
            // new Explosion(
            //     new ExplosionPatternQuad(2, 2),
            //     selectedCell.GetCellPosition(),
            //     Particle.Base.ParticleType.SPARK,
            //     new MutatorDamageRange(1f, 6f, 2f),
            //     2f,
            //     null
            // ).Detonate();

            selectedCell = null;
        }
    }
}
