using UnityEngine;
using UnityEngine.UI;

public class CheckBookStatus : MonoBehaviour
{
    [SerializeField] GameObject btnBook,bookObj,gamePlayObj;
    void Awake()
    {
//#if UNITY_EDITOR
//        StaticVariables.EnableBookBtn = 1;
//#endif
        btnBook.SetActive(StaticVariables.EnableBookBtn == 1);
        //btnBook.SetActive(StaticVariables.EnableBookBtn == 1);
    }

    public void OnOpenBook()
    {
        StaticVariables.canStopTimer = true;
        StaticVariables.isBookOpened = true;
        if (gamePlayObj)
            gamePlayObj.SetActive(false);
        bookObj.SetActive(true);
        btnBook.GetComponent<Button>().interactable = false;
    }
    public void OnCloseBook()
    {
        StaticVariables.canStopTimer = false;
        StaticVariables.isBookOpened = false;

        if (gamePlayObj)
            gamePlayObj.SetActive(true);
        bookObj.SetActive(false);
        btnBook.GetComponent<Button>().interactable = true;
    }
}
