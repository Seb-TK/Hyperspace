using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LineColorDropDown : MonoBehaviour
{
    BackgroundVisual backgroundVisual;
    TMP_Dropdown dropdown;
    void Start()
    {
        backgroundVisual = FindAnyObjectByType<BackgroundVisual>();
        dropdown = GetComponent<TMP_Dropdown>();
        dropdown.onValueChanged.AddListener(backgroundVisual.DropDownUpdateLines); 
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
