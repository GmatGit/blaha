using UnityEngine;
using TMPro;

public class CountDownManager : MonoBehaviour
{
    [SerializeField] private float m_StartTimeInSeconds = 300f;
    [SerializeField] private float m_CountRate = 1f;
    [SerializeField] private TMP_Text m_CountDisplay;
    [SerializeField] private TMP_Text m_MessageDisplay;
    [SerializeField] private string m_TimeUpMessage = "Lejárt az idő!";
    private float m_CurrentTime;
    private bool m_IsFinished = false;
    void Start()
    {
        m_CurrentTime = m_StartTimeInSeconds;
        UpdateDisplay(m_CurrentTime);

        if (m_MessageDisplay != null)
        {
            m_MessageDisplay.text = "";
            m_MessageDisplay.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (m_IsFinished) return;

        Countdown();
    }
    private void Countdown()
    {
        m_CurrentTime -= Time.deltaTime * m_CountRate;
        if (m_CurrentTime <= 0f)
        {
            m_CurrentTime = 0f;
            m_IsFinished = true;
        }
        UpdateDisplay(m_CurrentTime);
    }
    private void UpdateDisplay(float timeToDisplay)
    {
        if (m_CountDisplay == null) return;
        int totalSeconds = Mathf.CeilToInt(timeToDisplay);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        m_CountDisplay.text = $"{minutes:00}:{seconds:00}";
    }
    private void ShowTimeUpMessage()
    {
        if (m_MessageDisplay == null) return;

        m_MessageDisplay.gameObject.SetActive(true);
        m_MessageDisplay.text = m_TimeUpMessage;
    }
}