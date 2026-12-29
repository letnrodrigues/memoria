using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    private Button settingsButton;
    private Button hideSettingsButton;
    private Button restartButton;
    private TextMeshProUGUI _scoreLabel;
    private TextMeshProUGUI _modeLabel;
    private TextMeshProUGUI _levelLabel;

    public void Awake()
    {
        settingsButton = GameObject.FindWithTag("gameplaySettingsButton").GetComponent<Button>();
        hideSettingsButton = GameObject.FindWithTag("settingsGoBackButton").GetComponent<Button>();
        restartButton = GameObject.FindWithTag("gameplayRestartButton").GetComponent<Button>();

        _scoreLabel = GameObject.FindWithTag("scoreLabel").GetComponent<TextMeshProUGUI>();
        _modeLabel = GameObject.FindWithTag("modeLabel").GetComponent<TextMeshProUGUI>();
        _levelLabel = GameObject.FindWithTag("levelLabel").GetComponent<TextMeshProUGUI>();
        
        settingsButton.onClick.AddListener(GameplayManager.Instance.OnShowSettings);
        hideSettingsButton.onClick.AddListener(GameplayManager.Instance.OnHideSettings);
        restartButton.onClick.AddListener(GameplayManager.Instance.RestartLevel);
    }

    public void OnDisable()
    {
        settingsButton.onClick.RemoveListener(GameplayManager.Instance.OnShowSettings);
        hideSettingsButton.onClick.RemoveListener(GameplayManager.Instance.OnHideSettings);
        restartButton.onClick.RemoveListener(GameplayManager.Instance.RestartLevel);
    }

    public void HideUIButtons ()
    {
        settingsButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        _scoreLabel.gameObject.SetActive(false);
        _modeLabel.gameObject.SetActive(false);
        _levelLabel.gameObject.SetActive(false);
    }

    public void ShowUIButtons ()
    {
        settingsButton.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true); 
        _scoreLabel.gameObject.SetActive(true);
        _modeLabel.gameObject.SetActive(true);
        _levelLabel.gameObject.SetActive(true);
    }

    public void AddUIButtonsAsFocusableObjects()
    {
        InputManager.Instance.AddFocusableObject(restartButton.GetComponent<InteractableButton>());
        InputManager.Instance.AddFocusableObject(settingsButton.GetComponent<InteractableButton>());
    }
}
