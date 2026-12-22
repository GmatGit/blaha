using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    public GameObject combatUI;
    public GameObject leftClick;
    private Image image;

    void Start()
    {
        combatUI.SetActive(false);
        leftClick.SetActive(true);

        image = leftClick.GetComponent<Image>();
        Color tempColor = image.color;
        tempColor.a = 0f;
        image.color = tempColor;
        StartCoroutine(FadeIn());
    }

    public void ActivateCombat()
    {
        combatUI.SetActive(true);
        leftClick.SetActive(false);
    }

    IEnumerator FadeIn()
    {
        while (image.color.a < 1)
        {
            Color tempColor = image.color;
            tempColor.a += 0.01f;
            image.color = tempColor;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
