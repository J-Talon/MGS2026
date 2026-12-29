// Authors: [Jacky, Jeremy, Mark]
// Added collectable entity occupation - Wilson October 26 2026
//edited by Jordan - Nov 22, 2026 -> chagned enemy colours cause im colour blind
//edited by Jordan - Dec 24, 2026

using System;
using System.Data;
using Effect.Abstract;
using Entities.Collectable;
using Entities.Collectable.Base;
using Entities.Unit;
using JetBrains.Annotations;
using UnityEngine;

namespace Grid
{
    /// This script manages a single cell in the grid system.
    /// It holds properties related to the cell's state.
    public class GridCell : MonoBehaviour
    {
        [CanBeNull] public EntityUnit OccupiedUnit { get; private set; }
        [CanBeNull] public CollectableEntity OccupiedCollectable { get; private set; }

        //for dashing/retreating actions. Maybe more, who knows. This is to help for stuff when there is overlapping units, which means they are moving over another unit
        //see SpellActionDash.cs and SpellActionRetreat.cs for this and related functions
        [CanBeNull] public EntityUnit PassingUnit { get; private set; }

        public bool isOccupied = false;
        public bool isFriendly = false;
        private Vector2Int cellPosition;
        private GridColumnDecorator _cellColumnInfo;

        private LocalizedEffectManager<GridEffect> _effectManager;
        private Renderer _renderer;
    
    
        // Plain colors for different states of the cell. Mainly for testing purposes. Can be removed later when we have proper textures.
        private Color friendlyColor = Color.green;
        private Color friendlyOffsetColor = new Color(0f, 0.5f, 0f, 1f);
        private Color enemyColor = new Color(0.41f, 0.31f, 0.39f, 1f);
        private Color enemyOffsetColor = new Color(0.28f, 0.20f, 0.25f, 1f);
        //private Color enemyOffsetColor = new Color(0.75f, 0.63f, 0.72f, 1f);
    
        public Color GetFriendlyColor() { return friendlyColor; }
        public void SetFriendlyColor(Color value) { friendlyColor = value; }
        public Color GetEnemyColor() { return enemyColor; }
        public void SetEnemyColor(Color value) { enemyColor = value; }

        // References to textures and sprite renderer for visual representation
        public Texture2D friendlyTexture;
        public Texture2D enemyTexture;

        // Reference to the SpriteRenderer component for updating the cell's appearance
        public SpriteRenderer spriteRenderer;
    
        // Setter/Getters
        public bool GetIsOccupied() { return isOccupied; }
        public bool GetIsFriendly() { return isFriendly; }
        public Vector2Int GetCellPosition() { return cellPosition; }
        public void SetCellPosition(Vector2Int value) { cellPosition = value; }

    
        private void Awake() {
            _effectManager = new LocalizedEffectManager<GridEffect>();
            _renderer = GetComponent<Renderer>();
            if (_renderer == null)
                throw new InvalidConstraintException("[GridCell] Renderer is null!");

        }
        
        
        
        private void FixedUpdate() {
            _effectManager.Tick(Time.deltaTime);
        }

        public bool AddEffect(GridEffect effect) {
            return _effectManager.AddEffect(effect);
        }

        public void SetColumnInfo(GridColumnDecorator columnInfo)
        {
            if (cellPosition.x != columnInfo.GetXIndex())
                throw new InvalidOperationException("[GridCell] The x value of column and index do not match!");
            
            this._cellColumnInfo = columnInfo;
        }


        public GridColumnDecorator GetColumnInfo() {
            return _cellColumnInfo;
        }

        public int XIndex() {
            return _cellColumnInfo.GetXIndex();
        }


        /*
         * Returns the coordinate of the cell normalized to the relative origin of the grid
         *
         * 
         * [3,2][2,2][1,2][0,2]
         * [3,1][2,1][1,1][0,1]
         * [3,0][2,0][1,0][0,0]
         */
        public Vector2Int GetCellIndex() {
            GridManager manager = GridManager.instance;
            (Vector2Int min, Vector2Int max) bounds =  manager.GetGridBounds();

            Vector2Int pos = GetCellPosition();
            int xRange = pos.x - bounds.min.x;
            int yRange = pos.y - bounds.min.y;
            return new Vector2Int(xRange, yRange);
        }


        [CanBeNull]
        public GridCell GetRelativeCell(Vector2Int relativeOffset) {
            Vector2Int index = GetCellIndex();
            GridManager manager = GridManager.instance;
            return manager.GetTileByIndex(index.x + relativeOffset.x, index.y + relativeOffset.y);
        }

        [CanBeNull]
        public GridCell Up() {
            return GetRelativeCell(new Vector2Int(0, 1));
        }
        
        [CanBeNull]
        public GridCell Down() {
            return GetRelativeCell(new Vector2Int(0,-1));
        }
        
        [CanBeNull]
        public GridCell Left() {
            return GetRelativeCell(new Vector2Int(-1,0));
        }
        
        [CanBeNull]
        public GridCell Right() {
            return GetRelativeCell(new Vector2Int(1,0));
        }


        

        /// <summary>
        /// Updates the texture of the cell based on its state (friendly or enemy) and whether it is offset.
        /// </summary>
        /// <param name="isOffset">Indicates whether the cell is offset.</param>
        public void UpdateTexture(bool isOffset)
        {
            if (isFriendly)
                spriteRenderer.color = isOffset ? friendlyOffsetColor : friendlyColor;
            else
                spriteRenderer.color = isOffset ? enemyOffsetColor : enemyColor;
        }

        /// <summary>
        /// Updates the texture of the cell based on its state (friendly or enemy) and whether it is offset.
        /// </summary>
        public void EntityUnitOccupy(EntityUnit unit) {
            
            //this is to catch any race conditions
            if (this.OccupiedUnit != null)
                throw new InvalidOperationException("[GridCell] The cell is already occupied!");
            
            //(Talon J) effect system
            _effectManager.EffectCallback((effect) => effect.OnEntityEnter(unit));
            
            _cellColumnInfo.IncreaseOccupancy();
            OccupiedUnit = unit;
            isOccupied = true;
        }

        /// <summary>
        /// Updates the texture of the cell based on its state (friendly or enemy) and whether it is offset.
        /// </summary>
        public void EntityUnitLeave()
        {
            //(Talon J) effect system
            _effectManager.EffectCallback((effect) => effect.OnEntityLeave(OccupiedUnit));

            _cellColumnInfo.DecreaseOccupancy();
            OccupiedUnit = null;
            isOccupied = false;
        }
        

        //basically the same as the EntityUnitOccupy(), but without the occupying stuff, just passing through
        public void PassingUnitEnter(EntityUnit unit)
        {
            _effectManager.EffectCallback((effect) => effect.OnEntityEnter(unit));
            PassingUnit = unit;
        }

        //basically the same as the EntityUnitLeave() code, but without the occupying stuff, just passing through
        public void PassingUnitLeave()
        {
            _effectManager.EffectCallback((effect) => effect.OnEntityLeave(PassingUnit));
            PassingUnit = null;
            
        }

        public void CollectableOccupy(CollectableEntity collectable)
        {
            OccupiedCollectable = collectable;
        }

        public void CollectableDespawn()
        {
            OccupiedCollectable = null;
        }
        
        
        [NotNull]
        public Renderer GetEffectRenderer()
        {
            return _renderer;
        }
    }
}

/*
Changelog

///
Jordan - Dec 24, 2026

added support for the Passing state. 
This is for dash/retreat, because the user will move over grids, even if they are occupied, but they still need a way to get hit without overwriting occupancy
*/
