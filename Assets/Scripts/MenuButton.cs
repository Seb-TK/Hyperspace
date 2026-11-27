using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    [SerializeField] private GameObject resultingPage;
    private MenuPage parentPage;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(ButtonClicked);
        parentPage = transform.parent.GetComponent<MenuPage>();
    }

    private void ButtonClicked()
    {
        Instantiate(resultingPage, parentPage.transform.parent);
        parentPage.ButtonClicked();
    }

    private void DestroyThis(){Destroy(gameObject);}

    void OnEnable()
    {
        PauseManager.OnGameUnpaused += DestroyThis;
    }

    void OnDisable()
    {
        PauseManager.OnGameUnpaused -= DestroyThis;
    }
}