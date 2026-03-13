using UnityEngine;
using UnityEngine.UI;

public class ScreenSwitcherSimple : MonoBehaviour
{
    public GameObject mainScreen;
    public GameObject itemListScreen;

    public Button buttonMain;
    public Button buttonItemList;

    void Start()
    {
        // Подключаем кнопки к методам
        if (buttonMain != null)
            buttonMain.onClick.AddListener(ShowMainScreen);

        if (buttonItemList != null)
            buttonItemList.onClick.AddListener(ShowItemListScreen);

        // Показываем главный экран при старте
        ShowMainScreen();
    }

    public void ShowMainScreen()
    {
        if (mainScreen != null) mainScreen.SetActive(true);
        if (itemListScreen != null) itemListScreen.SetActive(false);
    }

    public void ShowItemListScreen()
    {
        if (mainScreen != null) mainScreen.SetActive(false);
        if (itemListScreen != null) itemListScreen.SetActive(true);
    }
}