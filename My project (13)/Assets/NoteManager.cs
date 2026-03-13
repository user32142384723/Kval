using UnityEngine;
using UnityEngine.UI;

public class NoteManager : MonoBehaviour
{
    public GameObject notePrefab;
    public Transform content;
    public Button addButton;

    void Start()
    {
        addButton.onClick.AddListener(AddNote);
    }

    void AddNote()
    {
        Instantiate(notePrefab, content);
    }
}