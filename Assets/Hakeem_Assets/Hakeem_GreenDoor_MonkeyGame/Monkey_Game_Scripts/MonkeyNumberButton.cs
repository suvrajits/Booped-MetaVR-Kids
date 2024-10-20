using UnityEngine;
using TMPro;

public class MonkeyNumberButton : MonoBehaviour
{
    public int number;
    private TextMeshProUGUI buttonText;

    private void Awake()
    {
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OnClick);
    }

    public void SetNumber(int num)
    {
        number = num;
        buttonText.text = num.ToString();
    }

    private void OnClick()
    {
        MonkeyGameController.Instance.OnNumberClick(this);
    }
}
