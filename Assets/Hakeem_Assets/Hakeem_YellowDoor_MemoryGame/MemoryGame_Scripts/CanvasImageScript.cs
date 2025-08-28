using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CanvasImageScript : MonoBehaviour
{
    [SerializeField] private Image imageComponent;
    [SerializeField] private Button buttonComponent;
    public GameControllerScript gameController;
    public Transform fireTarget;
    [SerializeField]private int _spriteId;
    private float moveSpeed = 30f;  
    private bool isOpen = false;

    [SerializeField] private Sprite imageUnknown;

    private Sprite actualSprite;

    private void Awake()
    {
        if (imageComponent == null)
            imageComponent = GetComponent<Image>();

        if (buttonComponent == null)
            buttonComponent = GetComponent<Button>();

        buttonComponent.onClick.AddListener(OnImageClick);
    }

    public void OnImageClick()
    {
        if (!isOpen && gameController.canOpen)
        {
            Debug.Log("Image Clicked, revealing sprite.");
            RevealSprite();
            gameController.imageOpened(this);
            isOpen = true;
        }
    }

    public int spriteId
    {
        get { return _spriteId; }
    }

    public void ChangeSprite(int id, Sprite image)
    {
        _spriteId = id;
        actualSprite = image;
        SetToUnknownState();
    }

    public void SetToUnknownState()
    {
        //Debug.Log("Setting to unknown state.");
        imageComponent.sprite = imageUnknown;
        imageComponent.enabled = true;
        isOpen = false;
    }

    public void RevealSprite()
    {
        Debug.Log("Revealing actual sprite.");
        imageComponent.sprite = actualSprite;
        imageComponent.enabled = true;
        isOpen = true;
    }

    public void Close()
    {
        Debug.Log("Closing image.");
        SetToUnknownState();
    }

    public void MoveToFire()
    {
        StartCoroutine(MoveToFireCoroutine());
    }

    private IEnumerator MoveToFireCoroutine()
    {
        while (Vector3.Distance(transform.position, fireTarget.position) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, fireTarget.position, moveSpeed * Time.deltaTime);
            yield return null;
        }

        Destroy(gameObject);
    }
}
