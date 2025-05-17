using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class FinishingSceneCtrl : MonoBehaviour
{
    [SerializeField] GameObject particleObj, btnBook, bookObj;
    [SerializeField] Transform bookPos;
    [SerializeField] Button btnHome;
    public enum e_FinishScene
    {
        Yellow, Green, Red
    }
    [SerializeField] e_FinishScene m_FinishScene;

    private void Start()
    {
        StartCoroutine(EnableBook());
        btnHome.gameObject.SetActive(false);

        //if (SceneManager.GetActiveScene().name == "VR_FinishingScene")
        //    GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.DoorComplete, door: "Yellow");
        //else if (SceneManager.GetActiveScene().name == "VR_FinishingScene_Green")
        //    GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.DoorComplete, door: "Green");
        //else if (SceneManager.GetActiveScene().name == "VR_FinishingScene_Red")
        //    GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.DoorComplete, door: "Red");
    }
    IEnumerator EnableBook()
    {
        StaticVariables.EnableBookBtn = 1;
        yield return new WaitForSeconds(5f);
        //particleObj.SetActive(false);
        iTween.MoveTo(btnBook, iTween.Hash("position", bookPos.position, "time", 0.5f, "easetype", iTween.EaseType.linear));
        iTween.ScaleTo(btnBook, iTween.Hash("scale", Vector3.one, "time", 0.5f, "easetype", iTween.EaseType.easeOutBack));
        btnBook.SetActive(true);
        yield return new WaitForSeconds(1f);
        btnHome.gameObject.SetActive(true);
    }

    public void OnBookBtnClick()
    {
        btnBook.GetComponent<Button>().interactable = false;
        particleObj.SetActive(false);
        bookObj.SetActive(true);
        StaticVariables.isBookOpened = true;
    }

    public void OnCloseBook()
    {
        Debug.Log("---- OnCloseBook");
        StaticVariables.isBookOpened = false;
        btnBook.GetComponent<Button>().interactable = true;
        bookObj.SetActive(false);
    }

    public void OnHomeClick()
    {
        if (m_FinishScene == e_FinishScene.Yellow)
        {
            PlayerProgressionHelper.instance.UpdateProgression(1, 0, Dummy);
        }
        else if (m_FinishScene == e_FinishScene.Green)
        {
            StaticVariables.canShowQuizforRed = true;
            PlayerProgressionHelper.instance.UpdateProgression(2, 0, Dummy);
        }
        else if (m_FinishScene == e_FinishScene.Red)
        {
            StaticVariables.isGameOver = true;
            //PlayerProgressionHelper.instance.UpdateProgression(2, 2, Dummy);
            PlayerProgressionHelper.instance.UpdateProgression(3, 0, Dummy);
        }

        StaticVariables.canShowDoorLobby = true;
        SceneManager.LoadSceneAsync("VR_StartSplashScreen");
        btnHome.enabled = false;
    }

    void Dummy()
    {

    }
}

