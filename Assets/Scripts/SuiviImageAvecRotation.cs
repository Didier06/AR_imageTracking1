using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImage))]
public class SuiviImageAvecRotation : MonoBehaviour
{
    public GameObject contenuAR;
    public float delaiPerteTracking = 1f; // délai avant disparition
    public float vitesseRotation = 20f;   // degrés/seconde

    private ARTrackedImage trackedImage;
    private float timer = 0f;
    private bool estVisible = false;

    void Start()
    {
        trackedImage = GetComponent<ARTrackedImage>();

        if (contenuAR != null)
            contenuAR.SetActive(false);
    }

    void Update()
    {
        if (trackedImage == null || contenuAR == null)
            return;

        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            if (!estVisible)
            {
                contenuAR.SetActive(true);
                estVisible = true;
            }

            timer = 0f;

            // 🌀 Rotation constante autour de Y
            contenuAR.transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f);
        }
        else
        {
            if (estVisible)
            {
                timer += Time.deltaTime;
                if (timer >= delaiPerteTracking)
                {
                    contenuAR.SetActive(false);
                    estVisible = false;
                }
            }
        }
    }
}
