using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private GameObject _titleObject;
    [SerializeField] private GameObject _creditsObject;
    [SerializeField] private GameObject _settingsObject;

    private GameObject _canvasObject;
    private GameObject _mainMenuObject;
    private SettingsMenu _settingsMenu;
    private Credits _creditsPopup;


    public void Awake()
    {
        #if UNITY_WEBGL
            exitButton.gameObject.SetActive(false);
        #endif

        _canvasObject = transform.parent.gameObject;
        _mainMenuObject = gameObject;
        _settingsMenu = _settingsObject.GetComponent<SettingsMenu>();
        _creditsPopup = _creditsObject.GetComponent<Credits>();

        OnHideCredits();
        OnHideSettings();
        ShowMainMenu();

        AudioManager.Instance.PlayMusic("first-light-particles");
        InputManager.Instance.SetInputContext(InputContext.UI);
    }

    public void OnGameStart ()
    {
        AudioManager.Instance.PlayMusic("starfield-romance");
        SceneManager.LoadScene(GameplayManager.Instance.GameplaySceneName);
    }

    public void OnGameExit ()
    {
        Application.Quit();
    }

    public void OnShowCredits ()
    {
        HideUIElements();
        _creditsObject.SetActive(true);
        _creditsPopup.SetFirstSelectedObject();
    }

    public void OnShowSettings ()
    {
        HideUIElements();
        _settingsObject.SetActive(true);
        _settingsMenu.SetFirstSelectedObject();
    }

    public void OnHideCredits ()
    {
        _creditsObject.SetActive(false);
        ShowMainMenu();
    }

    public void OnHideSettings()
    {
        _settingsObject.SetActive(false);
        ShowMainMenu();
    }

    private void HideUIElements()
    {
        int childCount = _canvasObject.transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            UnityEngine.GameObject child = _canvasObject.transform.GetChild(i).gameObject;

            child.SetActive(false);
        }
    }

    private void ShowMainMenu()
    {
        int childCount = _canvasObject.transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            UnityEngine.GameObject child = _canvasObject.transform.GetChild(i).gameObject;

            if (child == _mainMenuObject || child == _titleObject) child.SetActive(true);
        }

        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }
}
