// Author: Jeremy

using UnityEngine;
using System;
using Grid;
using Event;

namespace GameCamera
{
    public class CameraController : MonoBehaviour
    {
        private static CameraController instance;
        public Camera Camera { get; private set; }
        private GridManager gridManager;

        /// <summary>
        /// Create instance and attach component if it does not exist. Then return instance.
        /// </summary>
        public static CameraController Instance
        {
            get
            {
                if (instance != null) return instance;

                Camera mainCamera = Camera.main;
                if (mainCamera == null)
                    throw new InvalidOperationException("[CameraController] No camera tagged MainCamera in the scene!");

                if (!mainCamera.TryGetComponent(out instance))
                    instance = mainCamera.gameObject.AddComponent<CameraController>(); // Awake runs immediately
                return instance;
            }
        }

        // Translation variables. Using Vector3 for future use case when we want to implement zooming
        private Vector3 basePosition;
        private Vector3 moveFrom;
        private Vector3 moveTo;
        private float moveDuration;
        private float moveElapsed;
        private bool isMoving;
        private float depth = -10f; // camera z, kept constant

        // Shake variables
        [SerializeField] private float maxShakeOffset = 0.5f; // world units at full trauma
        [SerializeField] private float traumaDecay = 1.5f; // trauma lost per second
        [SerializeField] private float shakeFrequency = 25f; // how fast the noise is sampled
        private float trauma;
        private float noiseSeed;
        private float noiseTime;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }

            instance = this;
            gridManager = GridManager.instance;

            Camera = GetComponent<Camera>();
            basePosition = transform.position;
            depth = transform.position.z;
            noiseSeed = UnityEngine.Random.value * 100f;

            // Subscribe to any events here
            // ...
            GameplayEvents.Grid.GridColumnDimensionUpdateEvent.AddEventListener(OnGridColumnsChanged);
            GameplayEvents.Grid.GridRowDimensionUpdateEvent.AddEventListener(OnGridRowsChanged);
            GameplayEvents.Grid.GridTerraformEvent.AddEventListener(OnGridTerraform);
        }

        private void OnDestroy()
        {
            if (instance != this) return;
            instance = null;

            // Destroy any event listeners here
            // ...
            GameplayEvents.Grid.GridColumnDimensionUpdateEvent.RemoveEventListener(OnGridColumnsChanged);
            GameplayEvents.Grid.GridRowDimensionUpdateEvent.RemoveEventListener(OnGridRowsChanged);
            GameplayEvents.Grid.GridTerraformEvent.RemoveEventListener(OnGridTerraform);
        }

        #region Listeners

        // Listener events here
        // ...
        private void OnGridColumnsChanged((GridSide, GridState) _) => CenterOnGridSmooth();

        private void OnGridRowsChanged((GridRowSide, GridState) _) => CenterOnGridSmooth();

        private void OnGridTerraform((int, int, bool) _) => Shake(1f);
        // If you want to use the values from the event then write listener like this:
        // ...
        // private void OnGridTerraform((int column, int newMeridian, bool friendlyTakeover) terraform)
        // {
        //     if (!terraform.friendlyTakeover) Shake(1f);
        // }

        #endregion

        // LateUpdate so the camera moves after everything else has moved/updated this frame
        // Ticks all translation and shake movements
        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            UpdateTranslation(deltaTime);
            Vector3 finalPosition = basePosition + UpdateShake(deltaTime);
            transform.position = new Vector3(finalPosition.x, finalPosition.y, depth);
        }

        #region Translation

        /// <summary>
        /// Snap to a position, cancelling any move in progress
        /// </summary>
        public void SetPosition(Vector3 position)
        {
            basePosition = position;
            isMoving = false;
        }

        /// <summary>
        /// Smoothly move to a position over duration seconds (0 = snap)
        /// </summary>
        public void MoveTo(Vector3 target, float duration)
        {
            if (duration <= 0f) // Instant move
            {
                SetPosition(target);
                return;
            }

            moveFrom = basePosition;
            moveTo = target;
            moveDuration = duration;
            moveElapsed = 0f;
            isMoving = true;
        }

        /// <summary>
        /// Calculates base position between moveFrom and moveTo over the move duration time.
        /// </summary>
        private void UpdateTranslation(float deltaTime)
        {
            if (!isMoving) return;
            moveElapsed += deltaTime;
            float progress = Mathf.Clamp01(moveElapsed / moveDuration);
            basePosition = Vector3.Lerp(moveFrom, moveTo, Mathf.SmoothStep(0f, 1f, progress));
            // Reached destination. Stop moving.
            if (progress >= 1f) isMoving = false;
        }

        #endregion

        #region Shake

        /// <summary>
        /// Add shake. 0.2 = light bump, 0.5 = hit, 1 = huge. Total is capped at 1.
        /// </summary>
        /// <param name="amount">Range: 0-1f</param>
        public void Shake(float amount) => trauma = Mathf.Clamp01(trauma + amount);

        private Vector3 UpdateShake(float deltaTime)
        {
            if (trauma <= 0f) return Vector3.zero; // Base case
            noiseTime += deltaTime * shakeFrequency;

            // Randomize x,y offsets to give shake effect
            // PerlinNoise returns 0-1f. Noise * 2f - 1f to convert the range from -1 to 1.
            float offsetX = (Mathf.PerlinNoise(noiseSeed, noiseTime) * 2f) - 1f;
            float offsetY = (Mathf.PerlinNoise(noiseSeed + 1f, noiseTime) * 2f) - 1f;

            // Small trauma barely shakes, large trauma shakes hard
            // Squaring here makes the shake strength non-linear and eases smoothly in a fading effect
            float strength = trauma * trauma;
            trauma = Mathf.Max(0f, trauma - (traumaDecay * deltaTime));
            return new Vector3(offsetX, offsetY, 0) * (maxShakeOffset * strength);
        }

        #endregion

        /// <summary>
        /// Snappy Camera repositioning to center the grid in the scene view
        /// </summary>
        public void CenterOnGridSnap()
        {
            (Vector2Int min, Vector2Int max) = gridManager.GetGridBounds();
            Vector3 targetPosition = new Vector3((min.x + max.x) / 2f, (min.y + max.y) / 2f, depth);
            MoveTo(targetPosition, 0f);
        }

        /// <summary>
        /// Smooth Camera repositioning to center the grid in the scene view
        /// </summary>
        public void CenterOnGridSmooth(float duration = 1f)
        {
            (Vector2Int min, Vector2Int max) = gridManager.GetGridBounds();
            Vector3 targetPosition = new Vector3((min.x + max.x) / 2f, (min.y + max.y) / 2f, depth);
            MoveTo(targetPosition, duration);
        }
    }
}