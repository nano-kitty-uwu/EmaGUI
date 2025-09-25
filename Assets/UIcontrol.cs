using UnityEngine;
using TMPro;

using UnityEngine.UI;

public class UIcontrol : MonoBehaviour
{
    public Image img;
    public Button lighta;
    public Button dark;
    public Button color;
    [SerializeField]
    public Color lightColor=new Color();
    public Color darkColor=new Color();
    public Color colorColor=new Color();


    

    public void Tolight(){
        lighta.image.color=lightColor;
        dark.image.color=lightColor;
        color.image.color=lightColor;
        img.color=lightColor;
    }
    public void ToDark(){
        lighta.image.color=darkColor;
        dark.image.color=darkColor;
        color.image.color=darkColor;
        img.color=darkColor;
    }
    public void ToColor(){
        lighta.image.color=colorColor;
        dark.image.color=colorColor;
        color.image.color=colorColor;
        img.color=colorColor;
    }
}
