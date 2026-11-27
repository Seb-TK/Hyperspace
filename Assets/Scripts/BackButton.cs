using UnityEngine;
using UnityEngine.UI;

public class BackButton : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(ButtonClicked);
    }
    private void ButtonClicked()
    {
        MenuPage parentMenuPage = transform.parent.GetComponent<MenuPage>();
        parentMenuPage.GoBack();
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
