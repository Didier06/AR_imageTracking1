using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ImageTrackingHandler : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;

    [System.Serializable]
    public class TrackedImagePrefab
    {
        public string imageName;
        public GameObject prefab;
    }

    public List<TrackedImagePrefab> trackedImagePrefabs;

    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        //trackedImageManager.trackablesChanged += OnTrackablesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        //trackedImageManager.trackablesChanged -= OnTrackablesChanged;
    }

#pragma warning disable CS0618 // Type is deprecated
    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
#pragma warning restore CS0618
    {
        // === Images ajoutées ===
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            Debug.Log("Image détectée : " + trackedImage.referenceImage.name);
            UpdateOrCreateObject(trackedImage);
        }

        // === Images mises à jour ===
        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateOrCreateObject(trackedImage);
        }

        // === Images retirées ===
        foreach (ARTrackedImage trackedImage in eventArgs.removed)
        {
            string name = trackedImage.referenceImage.name;
            if (spawnedPrefabs.ContainsKey(name))
            {
                spawnedPrefabs[name].SetActive(false);
                Debug.Log("Image perdue : " + name);
            }
        }
    }

    private void UpdateOrCreateObject(ARTrackedImage trackedImage)
    {
        string name = trackedImage.referenceImage.name;

        if (!spawnedPrefabs.ContainsKey(name))
        {
            GameObject prefab = trackedImagePrefabs.Find(p => p.imageName == name)?.prefab;
            if (prefab != null)
            {
                GameObject go = Instantiate(prefab, trackedImage.transform.position, trackedImage.transform.rotation);
                go.name = "AR_" + name;
                spawnedPrefabs[name] = go;
                Debug.Log("Prefab instancié pour : " + name);
            }
        }

        // Mise à jour position/rotation + activation
        if (spawnedPrefabs.ContainsKey(name))
        {
            GameObject obj = spawnedPrefabs[name];
            obj.transform.SetPositionAndRotation(trackedImage.transform.position, trackedImage.transform.rotation);
            obj.SetActive(trackedImage.trackingState == TrackingState.Tracking);
        }
    }
}
