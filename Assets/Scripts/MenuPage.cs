using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuPage : MonoBehaviour
{
    [SerializeField] private List<GameObject> Buttons;
    [SerializeField] private GameObject parentPage;
    [SerializeField] private GameObject backButton;
    private List<GameObject> spawnedButtons = new List<GameObject>();

    public void ButtonClicked()
    {
        for(int i = 0; i < spawnedButtons.Count; i++)
        {
            Destroy(spawnedButtons[i]);
        }
        Destroy(gameObject);
    }

    public void GoBack()
    {
        for(int i = 0; i < spawnedButtons.Count; i++)
        {
            Destroy(spawnedButtons[i]);
        }
        Instantiate(parentPage, transform.parent);
        Destroy(gameObject);
    }

    private void DestroyThis(){Destroy(gameObject);}

    private void OnEnable()
    {
        PauseManager.OnGameUnpaused += DestroyThis;
        SpawnButtons();
    }

    void OnDisable()
    {
        PauseManager.OnGameUnpaused -= DestroyThis;
    }

    private void SpawnButtons()
    {
        Vector2 buttonPos = Vector2.zero;
        if(Buttons[0].GetComponent<Button>() != null)
        {
            buttonPos = new Vector2(0,-50);
        } else if (Buttons[0].GetComponent<TMP_Dropdown>() != null)
        {
            buttonPos = new Vector2(0,-60);
        }
        GameObject spawnedButton;
        for(int i = 0; i < Buttons.Count; i++)
        {
            if(Buttons[i].GetComponent<Button>() != null)
            {
                buttonPos.y -= 45;
            } else if (Buttons[i].GetComponent<TMP_Dropdown>() != null)
            {
                buttonPos.y -= 60;
            }
            spawnedButton = Instantiate(Buttons[i], transform);
            spawnedButtons.Add(spawnedButton);
            spawnedButton.GetComponent<RectTransform>().anchoredPosition = buttonPos;
        }
        buttonPos.y -= 75;
        spawnedButton = Instantiate(backButton, transform);
        spawnedButtons.Add(spawnedButton);
        spawnedButton.GetComponent<RectTransform>().anchoredPosition = buttonPos;
    }

    
}
