using System;
using UnityEngine;

namespace Ganzin.Eyetracker.Unity
{
    /// <summary>
    /// UI Hit detection for 2D gaze.
    /// (Must under the Canvas and has a 3D collider to hit.)
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Ganzin2DGazeHitDetect : MonoBehaviour
    {
        private GanzinEyetrackerManager EyetrackerManager;
        private GanzinDisplayProfiler DisplayProfiler;
        private Canvas TargetCanvas;
        [ReadOnly]
        public bool IsHit = false;
        [Tooltip("The detection is blocked by other objects with Ganzin2DGazeHitDetect component.")]
        public bool IsMasked = false;
        private Collider ThisCollider3D = null;
        [HideInInspector]
        public RaycastHit HitInfo;
        [HideInInspector]
        public Vector3 GlobalGazeRayOrigin;
        [HideInInspector]
        public Vector3 GlobalGazeRayDirection;

        void Start()
        {
            EyetrackerManager = FindObjectOfType<GanzinEyetrackerManager>();
            if (EyetrackerManager == null)
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Eye Tracker Manager.");

            DisplayProfiler = FindObjectOfType<GanzinDisplayProfiler>();
            if (DisplayProfiler == null)
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Display Profiler.");

            TargetCanvas = GetComponentInParent<Canvas>();
            if (TargetCanvas == null)
                Debug.LogError("[AP ][Unity] " + "There is no Canvas in its parent object.");

            ThisCollider3D = GetComponent<Collider>();
        }

        void Update()
        {
            if (EyetrackerManager == null)
            {
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Eye Tracker Manager.");
                EyetrackerManager = FindObjectOfType<GanzinEyetrackerManager>();
                return;
            }
            IEyetracker eyetracker = EyetrackerManager.GetEyetracker() as IEyetracker;
            if (eyetracker == null)
            {
                Debug.LogError("[AP ][Unity] " + "There is no Eye Tracker In Manager.");
                return;
            }
            if (eyetracker.Status != IEyetracker.EyetrackerStatus.ACTIVE)
            {
                Debug.LogWarning("[AP ][Unity] " + "Ganzin Eye Tracker does not work.");
                return;
            }
            if (DisplayProfiler == null)
            {
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Display Profiler.");
                DisplayProfiler = FindObjectOfType<GanzinDisplayProfiler>();
                return;
            }
            if (TargetCanvas == null)
            {
                Debug.LogError("[AP ][Unity] " + "There is no Canvas in its parent object.");
                return;
            }

            // Check Hit
            if (ThisCollider3D != null)
            {
                Vector2 combineScreenGazePosition = Vector2.zero;
                if (eyetracker.GetEyetrackingData(out EventArgs et_data))
                {
                    var data = et_data as EyetrackingData;
                    if (data != null)
                    {
                        combineScreenGazePosition = data.combined_screen_gaze.position;
                    }
                }

                float hitPointX = combineScreenGazePosition.x * DisplayProfiler.DisplayResolution.x * 0.5f;
                float hitPointY = combineScreenGazePosition.y * DisplayProfiler.DisplayResolution.y * 0.5f;
                Vector3 hitPoint = TargetCanvas.gameObject.transform.TransformPoint(new Vector2(hitPointX, hitPointY));

                GlobalGazeRayOrigin = Camera.main.transform.position;
                GlobalGazeRayDirection = EyetrackerManager.gameObject.transform.TransformDirection(hitPoint - GlobalGazeRayOrigin);

                if (GlobalGazeRayDirection != Vector3.zero)
                {
                    Ray combined_gaze_ray = new Ray(GlobalGazeRayOrigin, GlobalGazeRayDirection);
                    if (IsMasked)
                    {
                        IsHit = false;
                        RaycastHit[] all_hits = Physics.RaycastAll(combined_gaze_ray, Mathf.Infinity);
                        foreach (var hit in all_hits)
                        {
                            // Only search first object with this script.
                            if (hit.transform.GetComponent<Ganzin2DGazeHitDetect>())
                            {
                                if (GameObject.ReferenceEquals(hit.collider.gameObject, gameObject))
                                {
                                    //Debug.Log("[AP ][Unity] " + $"Is Hit! Target Name: {this.transform.name}");
                                    IsHit = true;
                                    HitInfo = hit;
                                    Debug.DrawRay(GlobalGazeRayOrigin, GlobalGazeRayDirection * HitInfo.distance, Color.red);
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        IsHit = ThisCollider3D.Raycast(combined_gaze_ray, out HitInfo, Mathf.Infinity);
                        if (IsHit)
                        {
                            //Debug.Log("[AP ][Unity] " + $"Is Hit! Target Name: {this.transform.name}");
                            Debug.DrawRay(GlobalGazeRayOrigin, GlobalGazeRayDirection * HitInfo.distance, Color.red);
                        }
                    }
                }
            }
        }
    }
}