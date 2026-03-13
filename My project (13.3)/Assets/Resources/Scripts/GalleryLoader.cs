using UnityEngine;
using UnityEngine.UI;

public class GalleryLoader : MonoBehaviour
{
    public Transform content;
    public GameObject imagePrefab;

    string[] imageNames =
    {
        "Images/mouse",
        "Images/keyboard",
        "Images/monitor",
        "Images/headset",
        "Images/webcam"
    };

    void Start()
    {
        LoadImages();
    }

    void LoadImages()
    {
        if (content == null)
        {
            Debug.LogError("GalleryLoader: Content Transform is not assigned!");
            return;
        }

        if (imagePrefab == null)
        {
            Debug.LogError("GalleryLoader: Image Prefab is not assigned!");
            return;
        }

        foreach (string name in imageNames)
        {
            Sprite img = Resources.Load<Sprite>(name);

            if (img == null)
            {
                Debug.LogError("GalleryLoader: Image not found or wrong type at path: " + name);
                continue;
            }

            GameObject item = Instantiate(imagePrefab, content);

            Image imageComponent = item.GetComponentInChildren<Image>();
            if (imageComponent != null)
            {
                imageComponent.sprite = img;
            }
            else
            {
                Debug.LogError("GalleryLoader: Image component not found in prefab!");
            }
        }
    }
}