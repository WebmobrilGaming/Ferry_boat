using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Cysharp.Threading.Tasks;
using System.Threading.Tasks;

public class GamePopUp : MonoBehaviour
{
    static GamePopUp instance;

    public static GamePopUp Instance {  get { return instance; } }

    [SerializeField] GameObject panelFinal;
    [SerializeField] TMP_Text mFinalText;

    [SerializeField] GameObject panelStat;
    [SerializeField] TMP_Text mStatText;

    [SerializeField] GameObject panelYesNo;
    [SerializeField] TMP_Text mYesNoText;
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text mWarn;
    [SerializeField] GameObject finalScorePanel;
    [SerializeField] TextMeshProUGUI finalScoreText;
    [SerializeField] GameObject winEffect;
     

    bool isPanel = false;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void OnEnable()
    {
        yesBtn.interactable = true;
        noBtn.interactable = true;
        finalScorePanel.SetActive(false);
        winEffect.SetActive(false);
    }
    public async Task FinalPopUp(string message, Action onComplete = null)
    {
        panelFinal.SetActive(true);
        mFinalText.text = message;

        await ClosePop();

        onComplete?.Invoke();
    }
    public void OffBoardingCompletePopUp(string message)
    {
        StartCoroutine(WinEffectDuration());
        finalScorePanel.SetActive(true);
        finalScoreText.text = message;
    }

    IEnumerator WinEffectDuration()
    {
        winEffect.SetActive(true);
        yield return new WaitForSecondsRealtime(3f);
        winEffect.SetActive(false);
    }

    public void PopStat(string message,float delay,Action onComplete = null)
    {
        Pop(delay, message);
    }

    public void Warn(string message)
    {
        if(panel == null)
            return;

        panel.SetActive(true);
        mWarn.text = message;

       // WarnAction(2.0f);
    }

    async UniTask WarnAction(float delay)
    {
        await UniTask.Delay((int)delay * 1000);

        panel.SetActive(false);
    }

    async UniTask Pop(float delay ,string message, Action onComplete = null)
    {
        await UniTask.WaitUntil(() => !isPanel);

        isPanel = true;

        panelStat.SetActive(true);
        mStatText.text = message;

        await UniTask.Delay((int)delay*1000);
        panelStat.SetActive(false);

        isPanel = false;

        onComplete?.Invoke();
    }


    public void PopControl(string message, Action yesAct, Action noAct)
    {
        panelYesNo.SetActive(true);

        mYesNoText.text = message;

        yesBtn?.onClick.RemoveAllListeners();
        noBtn?.onClick.RemoveAllListeners();

        yesBtn?.onClick.AddListener(() =>
        {
            panelYesNo.gameObject.SetActive(false);

            Time.timeScale=1;

            yesAct?.Invoke();
        });

        noBtn?.onClick.AddListener(() =>
        {
            
            panelYesNo.gameObject.SetActive(false);
            Time.timeScale = 1;
            noAct?.Invoke();
        });
    }

    async UniTask ClosePop()
    {
        await UniTask.Delay((int)2 * 1000);
        panelFinal.SetActive(false);
    }

    public void ClosePanel()
    {
        panelFinal.SetActive(false);
        finalScorePanel.SetActive(false);
    }
}
