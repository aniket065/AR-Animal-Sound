using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[System.Serializable]
public class AnimalData
{
    public string name;             // Name must match image name in Reference Image Library
    public GameObject prefab;       // 3D model prefab
    public AudioSource sound;       // Sound (AudioSource GameObject)
}

public class TrackedImageHandler : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    public List<AnimalData> animals = new List<AnimalData>();

    private Dictionary<string, AnimalData> animalDict = new Dictionary<string, AnimalData>();
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void Awake()
    {
        // Build the dictionary for fast lookup
        foreach (var a in animals)
        {
            if (!animalDict.ContainsKey(a.name))
            {
                animalDict.Add(a.name, a);
            }
            else
            {
                Debug.LogWarning($"Duplicate animal name: {a.name}");
            }
        }
    }

    void OnEnable()
    {
        if (trackedImageManager == null)
        {
            trackedImageManager = FindObjectOfType<ARTrackedImageManager>();
        }

        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            HandleTrackedImage(trackedImage);
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            HandleTrackedImage(trackedImage);
        }

        foreach (var trackedImage in eventArgs.removed)
        {
            string name = trackedImage.referenceImage.name;

            if (spawnedObjects.ContainsKey(name))
                spawnedObjects[name].SetActive(false);

            if (animalDict.ContainsKey(name) && animalDict[name].sound.isPlaying)
                animalDict[name].sound.Stop();
        }
    }

    private void HandleTrackedImage(ARTrackedImage trackedImage)
    {
        string name = trackedImage.referenceImage.name;
        if (!animalDict.ContainsKey(name)) return;

        var animal = animalDict[name];

        Debug.Log($"Detected: {name} | State: {trackedImage.trackingState}");

        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            if (!spawnedObjects.ContainsKey(name))
            {
                // Instantiate the animal prefab
                GameObject obj = Instantiate(animal.prefab, trackedImage.transform.position, trackedImage.transform.rotation);
                spawnedObjects.Add(name, obj);
                Debug.Log($"Spawned: {name}");
            }

            GameObject spawned = spawnedObjects[name];
            spawned.SetActive(true);
            spawned.transform.position = trackedImage.transform.position;
            spawned.transform.rotation = trackedImage.transform.rotation;

            if (!animal.sound.isPlaying)
                animal.sound.Play();
        }
        else
        {
            if (animal.sound.isPlaying)
                animal.sound.Pause();
        }
    }
}
