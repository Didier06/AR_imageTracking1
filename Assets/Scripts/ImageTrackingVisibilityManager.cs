using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class ImageTrackingVisibilityManager : MonoBehaviour
{
    private ARTrackedImageManager _trackedImageManager;

    // Dictionnaire pour stocker les GameObjects instanciés pour chaque image suivie
    // La clé est le nom de l'image de référence (ou son ID unique)
    private Dictionary<string, GameObject> _instantiatedObjects = new Dictionary<string, GameObject>();
    private bool isRotating = true; // rotation active par défaut
    // Assignez ici le prefab que vous voulez instancier sur l'image
    public GameObject prefabToInstantiate; // Ou une liste/dictionnaire si vous avez plusieurs prefabs pour différentes images
    public float rotationSpeed = 20.0f; // degrés/seconde
    void Awake()
    {
        _trackedImageManager = FindObjectOfType<ARTrackedImageManager>();
        if (_trackedImageManager == null)
        {
            Debug.LogError("ARTrackedImageManager non trouvé dans la scène.");
            enabled = false;
        }
    }

    void OnEnable()
    {
        if (_trackedImageManager != null)
        {
            _trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }
    }

    void OnDisable()
    {
        if (_trackedImageManager != null)
        {
            _trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
            //_trackedImageManager.trackablesChanged += OnTrackablesChanged;
        }
        // Optionnel : désactiver tous les objets instanciés lorsque le gestionnaire est désactivé
        foreach (var obj in _instantiatedObjects.Values)
        {
            if (obj != null) obj.SetActive(false);
        }
    }

#pragma warning disable CS0618 // Type is deprecated
    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
#pragma warning restore CS0618
    {
        // Gérer les images nouvellement détectées
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            string imageName = trackedImage.referenceImage.name;
            if (!_instantiatedObjects.ContainsKey(imageName) && prefabToInstantiate != null)
            {
                GameObject newObject = Instantiate(prefabToInstantiate, trackedImage.transform);
                _instantiatedObjects.Add(imageName, newObject);
                UpdateVisibility(trackedImage); // Mettre à jour la visibilité initiale
            }
            else if (_instantiatedObjects.ContainsKey(imageName))
            {
                // Si l'objet existe déjà (peut arriver si "removed" n'a pas été appelé avant un nouvel "added")
                _instantiatedObjects[imageName].transform.SetParent(trackedImage.transform);
                _instantiatedObjects[imageName].transform.localPosition = Vector3.zero;
                _instantiatedObjects[imageName].transform.localRotation = Quaternion.identity;
                UpdateVisibility(trackedImage);
            }
        }

        // Gérer les images dont l'état de suivi a été mis à jour
        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateVisibility(trackedImage);
        }

        // Gérer les images qui ne sont plus suivies (selon la logique d'AR Foundation)
        // Attention : "removed" n'est pas toujours appelé de manière fiable ou immédiate.
        // Le passage à l'état `TrackingState.None` ou `TrackingState.Limited` est souvent plus pertinent.
        foreach (ARTrackedImage trackedImage in eventArgs.removed)
        {
            string imageName = trackedImage.referenceImage.name;
            if (_instantiatedObjects.ContainsKey(imageName))
            {
                GameObject objToDisable = _instantiatedObjects[imageName];
                if (objToDisable != null)
                {
                    objToDisable.SetActive(false);
                    // Optionnel: détruire l'objet au lieu de le désactiver
                    // Destroy(objToDisable);
                    // _instantiatedObjects.Remove(imageName);
                    Debug.Log($"Objet pour {imageName} désactivé car l'image a été 'removed'.");
                }
            }
        }
    }

    private void UpdateVisibility(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;
        if (_instantiatedObjects.TryGetValue(imageName, out GameObject associatedObject))
        {
            if (associatedObject != null)
            {
                if (trackedImage.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
                {
                    associatedObject.SetActive(true);
                    // S'assurer que l'objet est bien enfant de l'image suivie pour suivre sa position/rotation
                    associatedObject.transform.SetParent(trackedImage.transform);
                    associatedObject.transform.localPosition = Vector3.zero;
                    associatedObject.transform.localRotation = Quaternion.identity;
                    if (isRotating)
                    {
                        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
                    }
                    Debug.Log($"Objet pour {imageName} activé (Tracking).");
                }
                else // TrackingState.Limited ou TrackingState.None
                {
                    associatedObject.SetActive(false);
                    Debug.Log($"Objet pour {imageName} désactivé (état: {trackedImage.trackingState}).");
                }
            }
        }
    }
}
