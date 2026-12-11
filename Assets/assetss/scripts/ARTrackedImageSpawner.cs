using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTrackedImageSpawner : MonoBehaviour
{
    [SerializeField] private GameObject charizardPrefab;
    private GameObject charizard;

    private ARTrackedImageManager aRTrackedImageManager;

    // On-screen status so you can see what the phone detects
    private string status = "Looking for the pokemon image...";

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        aRTrackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }

    private void OnDisable()
    {
        if (aRTrackedImageManager != null)
            aRTrackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
    }

    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var newImage in eventArgs.added)
        {
            status = "Image found: " + newImage.referenceImage.name + " (" + newImage.trackingState + ")";
            TrySpawn(newImage);
        }

        // ARCore often reports the image first, then starts tracking it a moment later
        foreach (var updatedImage in eventArgs.updated)
        {
            if (charizard == null)
            {
                status = "Image seen: " + updatedImage.referenceImage.name + " (" + updatedImage.trackingState + ")";
                TrySpawn(updatedImage);
            }
        }
    }

    private void TrySpawn(ARTrackedImage image)
    {
        if (charizard != null) return;
        if (charizardPrefab == null)
        {
            status = "ERROR: Charizard Prefab is not assigned on ARTrackedImageSpawner";
            return;
        }

        charizard = Instantiate(charizardPrefab, image.transform);
        charizard.SetActive(true);
        status = "Charizard spawned on " + image.referenceImage.name;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(40, 30, 1600, 80), status, new GUIStyle(GUI.skin.label) { fontSize = 40, normal = { textColor = Color.yellow } });
    }
}
