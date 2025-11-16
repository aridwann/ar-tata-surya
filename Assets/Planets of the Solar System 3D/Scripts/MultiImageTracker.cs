using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[System.Serializable]
public class ImagePrefabPair
{
    public string imageName;    // nama reference image di XR Reference Image Library
    public GameObject prefab;   // prefab yang ingin muncul ketika image terdeteksi
}

[RequireComponent(typeof(ARTrackedImageManager))]
public class MultiImageTracker : MonoBehaviour
{
    [Header("Mapping (assign in Inspector)")]
    public List<ImagePrefabPair> imagePrefabs = new List<ImagePrefabPair>();

    [Header("Smoothing")]
    [Tooltip("How many frames to tolerate a lost tracking state before hiding the spawned object. Set 1-2 for brief tolerance.")]
    public int lostFrameTolerance = 2;

    // internal lookup from image name -> prefab
    Dictionary<string, GameObject> prefabLookup = new Dictionary<string, GameObject>();
    // track instantiated objects per image GUID (string)
    Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();
    // track how many consecutive frames the tracked image has been in non-Tracking state
    Dictionary<string, int> lostFrameCount = new Dictionary<string, int>();
    // map guid -> imageName for reverse lookup (optional)
    Dictionary<string, string> guidToName = new Dictionary<string, string>();

    ARTrackedImageManager trackedImageManager;

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();

        // build lookup by name
        prefabLookup.Clear();
        foreach (var pair in imagePrefabs)
        {
            if (pair != null && !string.IsNullOrEmpty(pair.imageName) && pair.prefab != null)
                prefabLookup[pair.imageName] = pair.prefab;
        }
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // handle added
        foreach (var trackedImage in eventArgs.added)
            UpdateImage(trackedImage);

        // handle updated
        foreach (var trackedImage in eventArgs.updated)
            UpdateImage(trackedImage);

        // handle removed -> destroy immediately
        foreach (var trackedImage in eventArgs.removed)
            RemoveImage(trackedImage);
    }

    void UpdateImage(ARTrackedImage trackedImage)
    {
        // use GUID for unique runtime key
        string imageGuid = trackedImage.referenceImage.guid.ToString();
        string imageName = trackedImage.referenceImage.name;

        // debug log helpful while testing
        // Debug.Log($"UpdateImage: name={imageName}, guid={imageGuid}, state={trackedImage.trackingState}");

        // ensure we have prefab mapped by name
        if (!prefabLookup.ContainsKey(imageName))
        {
            // no mapping => ignore
            // Debug.LogWarning($"No prefab mapped for image name '{imageName}'");
            return;
        }

        // instantiate once per guid if not yet created
        if (!spawnedObjects.ContainsKey(imageGuid))
        {
            var prefab = prefabLookup[imageName];
            var go = Instantiate(prefab, trackedImage.transform.position, trackedImage.transform.rotation);
            // parent to trackedImage so it follows. Use worldPositionStays=false to keep local at zero.
            go.transform.SetParent(trackedImage.transform, false);
            go.name = $"{prefab.name}__{imageName}";
            spawnedObjects[imageGuid] = go;
            guidToName[imageGuid] = imageName;
            lostFrameCount[imageGuid] = 0;
            // Debug.Log($"Spawned '{go.name}' for image '{imageName}'");
        }

        // get instance
        var spawned = spawnedObjects[imageGuid];

        // handle tracking state with smoothing
        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            // reset lost counter and ensure visible & positioned
            lostFrameCount[imageGuid] = 0;
            if (!spawned.activeSelf) spawned.SetActive(true);

            // ensure it is aligned to the tracked image
            spawned.transform.localPosition = Vector3.zero;
            spawned.transform.localRotation = Quaternion.identity;
        }
        else
        {
            // increment lost counter (Limited/None)
            lostFrameCount[imageGuid]++;

            // if still within tolerance, keep it visible and optionally keep last known transform (do nothing)
            if (lostFrameCount[imageGuid] <= lostFrameTolerance)
            {
                // keep visible, maybe optionally smooth or lerp to last known position
                if (!spawned.activeSelf) spawned.SetActive(true);
            }
            else
            {
                // exceeded tolerance => hide object but keep instance (so when re-detected it's immediate)
                if (spawned.activeSelf) spawned.SetActive(false);
            }
        }
    }

    void RemoveImage(ARTrackedImage trackedImage)
    {
        string imageGuid = trackedImage.referenceImage.guid.ToString();

        if (spawnedObjects.ContainsKey(imageGuid))
        {
            var go = spawnedObjects[imageGuid];
            // destroy instance and clean dictionaries
            Destroy(go);
            spawnedObjects.Remove(imageGuid);
        }

        if (lostFrameCount.ContainsKey(imageGuid))
            lostFrameCount.Remove(imageGuid);
        if (guidToName.ContainsKey(imageGuid))
            guidToName.Remove(imageGuid);
    }
}
