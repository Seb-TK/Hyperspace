using System;
using UnityEngine;

public class BackgroundVisual : MonoBehaviour
{
    [SerializeField] private Material mat;
    [SerializeField] private WorldPlane worldPlane;
    [SerializeField] private float saturationMulti;
    [SerializeField] private float valueMulti;
    [SerializeField] private int BackgroundColorChoice;
    [SerializeField] private int LineColorChoice;
    Color color;
    private string[] colors;

    void Start()
    {
        colors = new string[] {"BLACK","SOLID_COLOR","GRADIENT","WHITE"};
        mat = GetComponent<Renderer>().material;
        BackgroundColorChoice = 0;
        LineColorChoice = 2;
    }
    // Update is called once per frame
    void Update()
    {
        UpdateColor();
        UpdateBackgroundChoice("_BACKGROUND_COLOR", BackgroundColorChoice);
        UpdateBackgroundChoice("_LINE_COLOR", LineColorChoice);
    }

    private enum ColorChoices
    {
        Black = 0,
        SolidColor = 1,
        Gradient = 2,
        White = 3
    }
    private void UpdateBackgroundChoice(string enumName, int choice)
    {
        for(int i = 0; i < Enum.GetValues(typeof(ColorChoices)).Length; i++)
        {
            mat.DisableKeyword(enumName + "_" + colors[i]);
        }
        mat.EnableKeyword(enumName + "_" + colors[choice]);
    }

    public void DropDownUpdateBackground(int choice)
    {
        BackgroundColorChoice = choice;
    }

    public void DropDownUpdateLines(int choice)
    {
        LineColorChoice = choice;
    }

    private void UpdateColor()
    {
        color = worldPlane.GetComponent<ObjectLocationColor>().color;
        color = EditColor(color,saturationMulti,valueMulti);
        mat.SetColor("_GridLines", color);
    }


    private Color EditColor(Color color, float saturationMulti, float valueMulti)
    {
        Color output;
        Color.RGBToHSV(color, out float h, out float s, out float v);
        s *= saturationMulti;
        v *= valueMulti;

        output = Color.HSVToRGB(h,s,v);
        return output;
    }

    
}
