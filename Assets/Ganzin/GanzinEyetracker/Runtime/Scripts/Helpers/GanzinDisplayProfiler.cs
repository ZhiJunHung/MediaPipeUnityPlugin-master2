using UnityEngine;

namespace Ganzin.Eyetracker.Unity
{
    /// <summary>
    /// (ONLY RUN IN EDITOR MODE.)
    /// For setting automatically.
    /// Camera
    /// 1. Set Main Camera vertical FOV.
    /// 1.1. Set VFOV mean VFOV determine HFOV by dsiplay W/H ratio. Resolution Height Setting will be fixed, and Resolution Width will be variable.
    /// 1.2. Set HFOV mean HFOV determine VFOV by dsiplay H/W ratio. Resolution Width Setting will be fixed, and Resolution Height will be variable.
    /// Canvas
    /// 1. Set Display Resolution or Fixed Canvas width & height
    /// 2. Distance to Canvas
    /// 3. Scale = Meter / Pixel
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class GanzinDisplayProfiler : MonoBehaviour
    {
        [Header("Display Configuration")]
        [SerializeField, Tooltip("The field of configuration asset used to initialize variables in Ganzin Display Profiler.")]
        private GanzinDisplayProfilerConfiguration ConfigAsset;

        #region Config ReadOnly Data
        [Header("Main Camera")]
        [ReadOnly]
        public GanzinDisplayProfilerConfiguration.FovDirection FOVAxis = GanzinDisplayProfilerConfiguration.FovDirection.Vertical;
        [ReadOnly, Tooltip("The field of view based on FOV Axis")]
        public float FOV = 0.0f;

        /// <summary>
        /// The resolution of the display attached our eyetracker module.
        /// </summary>
        [Header("Display")]
        [ReadOnly]
        public Vector2 DisplayResolution = new Vector2(1920, 1080);

        /// <summary>
        /// The resolution of the canvas showed on the host device.
        /// </summary>
        [Header("Canvas")]
        [ReadOnly]
        public Vector2 Resolution = new Vector2(1920, 1080);
        [ReadOnly]
        public Vector2 FOVOffset = Vector2.zero;
        [ReadOnly]
        public float Depth = 0.0f;
        [ReadOnly]
        public float Scale = 1.0f;
        #endregion

        [Header("UI Elements")]
        public Canvas[] CanvasList;

        private float VFOV
        {
            get
            {
#if UNITY_2019_1_OR_NEWER
                if (FOVAxis == GanzinDisplayProfilerConfiguration.FovDirection.Horizontal)
                {
                    float aspect_ratio = Camera.main.aspect;
                    return Camera.HorizontalToVerticalFieldOfView(FOV, aspect_ratio);
                }
                else
                    return FOV;
#else
                return FOV;
#endif
            }
        }

        void Awake()
        {
            ApplyDisplayParameters();
        }

        void Start()
        {
            ApplyDisplayParameters();
        }

        void OnValidate()
        {
            if (ConfigAsset != null)
            {
                FOVAxis = ConfigAsset.FOVAxis;
                FOV = ConfigAsset.FOV;
                DisplayResolution = ConfigAsset.DisplayResolution;
                FOVOffset = new Vector2(ConfigAsset.FOVOffsetX, ConfigAsset.FOVOffsetY);
                Depth = ConfigAsset.Depth;
                Scale = ConfigAsset.Scale;
            }
            else
            {
                FOVAxis = GanzinDisplayProfilerConfiguration.FovDirection.Vertical;
                FOV = 0.0f;
                DisplayResolution = new Vector2(1920, 1080);
                FOVOffset = Vector2.zero;
                Depth = 0.0f;
                Scale = 1.0f;
            }
        }

        void Update()
        {
#if UNITY_EDITOR
            if (Application.isEditor && !Application.isPlaying)
            {
                ApplyDisplayParameters();
            }
#endif
        }

        /// <summary>
        /// Apply the setting to each canvas in the list.
        /// </summary>
        private void ApplyDisplayParameters()
        {
            // Already auto calculate VFOV for device display
            Camera.main.fieldOfView = VFOV;

            if (FOVAxis == GanzinDisplayProfilerConfiguration.FovDirection.Vertical)
            {
                Resolution = new Vector2(DisplayResolution.y * Camera.main.aspect, DisplayResolution.y);
            }
            else        // Horizontal
            {
                Resolution = new Vector2(DisplayResolution.x, DisplayResolution.x / Camera.main.aspect);
            }

            if (CanvasList != null)
            {
                foreach (var canvas in CanvasList)
                {
                    if (canvas != null)
                    {
                        RectTransform rectTransform = canvas.gameObject.GetComponent<RectTransform>();
                        rectTransform.sizeDelta = Resolution;
                        rectTransform.localScale = new Vector3(Scale, Scale, Scale);

                        float offsetDistanceX = GetOffsetDistance(Depth, FOVOffset.x);
                        float offsetDistanceY = GetOffsetDistance(Depth, FOVOffset.y);
                        rectTransform.localPosition = new Vector3(offsetDistanceX, offsetDistanceY, Depth);
                    }
                }
            }
        }

        private float GetOffsetDistance(float depth, float degree)
        {
            if (degree >= 90.0f || degree <= -90.0f)
                return float.MaxValue;

            float offset_distance = depth * Mathf.Tan(Mathf.Deg2Rad * degree);
            return offset_distance;
        }
    }
}