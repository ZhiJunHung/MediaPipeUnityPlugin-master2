using UnityEngine;

namespace Ganzin.Eyetracker.Unity
{
    /// <summary>
    /// Attach this component at any GameObject you want to measure error.
    /// (Must has a Ganzin2DGazeHitDetect.)
    /// </summary>
    [RequireComponent(typeof(Ganzin2DGazeHitDetect))]
    public class Ganzin2DGazeErrorMeasure : IGanzinGazeErrorMeasure
    {
        private Ganzin2DGazeHitDetect GazeHitDetector;
        private const string DEGREE_SYMBOL = "\u00B0";

        void Start()
        {
            GazeHitDetector = GetComponent<Ganzin2DGazeHitDetect>();
            if (GazeHitDetector == null)
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Gaze Hit Detect.");

            if (ErrorText != null)
                ErrorText.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            if (ErrorText != null)
                ErrorText.gameObject.SetActive(false);
        }

        void Update()
        {
            if (GazeHitDetector == null)
            {
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin Gaze Hit Detect.");
                return;
            }

            // Check Hit
            if (GazeHitDetector.IsHit && GazeHitDetector.HitInfo.collider != null)
            {
                Vector3 globalGroundTruthDirection = GazeHitDetector.HitInfo.collider.gameObject.transform.position - GazeHitDetector.GlobalGazeRayOrigin;
                float CurrentError = Vector3.Angle(globalGroundTruthDirection, GazeHitDetector.GlobalGazeRayDirection);

                AccumulatedError += CurrentError;
                ErrorSampleCount++;

                if (ErrorSampleCount >= ErrorSampleTimes)
                {
                    UpdatedError = AccumulatedError / ErrorSampleCount;
                    AccumulatedError = 0.0f;
                    ErrorSampleCount = 0;

                    if (ErrorText != null)
                    {
                        ErrorText.gameObject.SetActive(true);
                        //ErrorText.text = UpdatedError.ToString("F3") + " Deg.";
                        ErrorText.text = UpdatedError.ToString("F3") + DEGREE_SYMBOL;
                    }
                }
            }
        }
    }
}