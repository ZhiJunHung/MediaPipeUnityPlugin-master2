using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ganzin.Eyetracker.Unity
{
    /// <summary>
    /// Detect selection on UI using 2D gaze.
    /// (Must has a Ganzin2DGazeHitDetect.)
    /// </summary>
    [RequireComponent(typeof(Ganzin2DGazeHitDetect))]
    [RequireComponent(typeof(Button))]
    public class GanzinButton2DGazeSelect : MonoBehaviour
    {
        private Ganzin2DGazeHitDetect GazeHitDetector;
        private Button ThisButton;

        void Start()
        {
            GazeHitDetector = GetComponent<Ganzin2DGazeHitDetect>();
            if (GazeHitDetector == null)
                Debug.LogError("[AP ][Unity] " + "There is no Ganzin 2D Gaze Hit Detect.");

            ThisButton = GetComponent<Button>();
            if (ThisButton == null)
                Debug.LogError("[AP ][Unity] " + "There is no Button.");
        }

        void Update()
        {
            EventSystem.current.SetSelectedGameObject(null);
            if (GazeHitDetector.IsHit)
            {
                //ThisButton.Select();
                StartCoroutine(SelectButtonLater());
            }
        }

        // Delay one frame to fix unhighlight bug in Unity 2019.4.
        IEnumerator SelectButtonLater()
        {
            yield return null;
            ThisButton.Select();
        }
    }
}