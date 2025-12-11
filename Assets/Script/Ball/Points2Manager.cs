using TMPro;
using UnityEngine;

public class Points2Manager : MonoBehaviour
{
    public TextMeshProUGUI points2Text;
    public void UpdatePoints2UI(int points2)
    {
        points2Text.text = points2.ToString();
    }
}
