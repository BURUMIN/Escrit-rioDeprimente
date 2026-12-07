
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class StampingManager : MonoBehaviour
{
    public enum StampPosition
    {
        Top,
        Middle,
        Bottom
    }

    [Header("Interface")]
    public GameObject stampingPanel;
    public TextMeshProUGUI sheetCounterText;

    [Header("Áreas de Clique")]
    public Button topButton;
    public Button middleButton;
    public Button bottomButton;

    [Header("Indicadores da Posição Correta")]
    public GameObject targetHintTop;
    public GameObject targetHintMiddle;
    public GameObject targetHintBottom;

    [Header("Sprites dos Carimbos")]
    public GameObject stampTop;
    public GameObject stampMiddle;
    public GameObject stampBottom;

    [Header("Configurações")]
    [Range(1, 7)]
    public int totalSheets = 3;

    public float delayBetweenSheets = 0.5f;

    private int currentSheet = 0;
    private StampPosition correctPosition;

    private bool isRunning = false;
    private bool isProcessing = false;

    private Action onCompleted;

    void Awake()
    {
        topButton.onClick.AddListener(OnTopClicked);
        middleButton.onClick.AddListener(OnMiddleClicked);
        bottomButton.onClick.AddListener(OnBottomClicked);
    }

    void Start()
    {
        stampingPanel.SetActive(false);
    }

    public void StartMiniGame(Action completedCallback)
    {
        if (isRunning) return;

        onCompleted = completedCallback;

        currentSheet = 0;
        isRunning = true;

        stampingPanel.SetActive(true);

        LoadNextSheet();
    }

    void LoadNextSheet()
    {
        if (currentSheet >= totalSheets)
        {
            FinishMiniGame();
            return;
        }

        currentSheet++;

        isProcessing = false;

        HideAllVisuals();

        correctPosition = (StampPosition)UnityEngine.Random.Range(0, 3);

        if (sheetCounterText != null)
        {
            sheetCounterText.text =
                "Folha " + currentSheet + " / " + totalSheets;
        }

        ShowCorrectPosition();

        SetButtonsInteractable(true);

        Debug.Log("Posição correta: " + correctPosition);
    }

    void ShowCorrectPosition()
    {
        switch (correctPosition)
        {
            case StampPosition.Top:
                targetHintTop.SetActive(true);
                break;

            case StampPosition.Middle:
                targetHintMiddle.SetActive(true);
                break;

            case StampPosition.Bottom:
                targetHintBottom.SetActive(true);
                break;
        }
    }

    void OnTopClicked()
    {
        TryStamp(StampPosition.Top);
    }

    void OnMiddleClicked()
    {
        TryStamp(StampPosition.Middle);
    }

    void OnBottomClicked()
    {
        TryStamp(StampPosition.Bottom);
    }

    void TryStamp(StampPosition position)
    {
        if (!isRunning || isProcessing) return;

        if (position != correctPosition)
        {
            Debug.Log("Posição incorreta!");
            return;
        }

        isProcessing = true;

        HideAllHints();

        switch (position)
        {
            case StampPosition.Top:
                stampTop.SetActive(true);
                break;

            case StampPosition.Middle:
                stampMiddle.SetActive(true);
                break;

            case StampPosition.Bottom:
                stampBottom.SetActive(true);
                break;
        }

        SetButtonsInteractable(false);

        StartCoroutine(WaitForNextSheet());
    }

    IEnumerator WaitForNextSheet()
    {
        yield return new WaitForSeconds(delayBetweenSheets);

        LoadNextSheet();
    }

    void HideAllHints()
    {
        targetHintTop.SetActive(false);
        targetHintMiddle.SetActive(false);
        targetHintBottom.SetActive(false);
    }

    void HideAllVisuals()
    {
        HideAllHints();

        stampTop.SetActive(false);
        stampMiddle.SetActive(false);
        stampBottom.SetActive(false);
    }

    void SetButtonsInteractable(bool value)
    {
        topButton.interactable = value;
        middleButton.interactable = value;
        bottomButton.interactable = value;
    }

    void FinishMiniGame()
    {
        isRunning = false;

        stampingPanel.SetActive(false);

        Action callback = onCompleted;
        onCompleted = null;

        callback?.Invoke();
    }
}
