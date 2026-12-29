using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameplayManager : Manager<GameplayManager>
{
    [Header("Internal Config")]
    public string GameplaySceneName;

    [Header("Primordial Game Objects")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Sprite[] images;

    public List<Card> Cards = new();

    // General Game Management
    public int currentLevelIndex { get; private set; }
    private LevelOrder _levelOrder;
    private GameModeRule _gameMode;

    // Level Gameplay Variables
    private int _score = 0;
    private List<Card> _revealedCards = new();

    // Game Scene Objects
    private TextMeshProUGUI _scoreLabel;
    private TextMeshProUGUI _modeLabel;
    private TextMeshProUGUI _levelLabel;
    private GameGrid _grid;
    private GameArea _gameArea;
    private GameBackground _gameBackground;
    private SettingsMenu _settingsMenu;
    private GameplayUI _gameplayUI;

#if UNITY_EDITOR
    private void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            // cheat codes
            GoToNextLevel();
        }
    }
#endif

    protected override IEnumerator InitializeSpecifics()
    {
        _levelOrder = Resources.Load<LevelOrder>("LevelOrder");

        return base.InitializeSpecifics();
    }

    private void SetupLevel ()
    {
        InputManager.Instance.ClearFocusableObjects();

        _scoreLabel = GameObject.FindWithTag("scoreLabel").GetComponent<TextMeshProUGUI>();
        _modeLabel = GameObject.FindWithTag("modeLabel").GetComponent<TextMeshProUGUI>();
        _levelLabel = GameObject.FindWithTag("levelLabel").GetComponent<TextMeshProUGUI>();
        _gameArea = GameObject.FindWithTag("gameArea").GetComponent<GameArea>();
        _grid = _gameArea.grid.GetComponent<GameGrid>();
        _gameBackground = GameObject.FindWithTag("gameBackground").GetComponent<GameBackground>();
        _settingsMenu = GameObject.FindWithTag("settings").GetComponent<SettingsMenu>();
        _gameplayUI = GameObject.FindWithTag("gameplayUI").GetComponent<GameplayUI>();

        _revealedCards.Clear();
        _score = 0;
        Cards.Clear();

        _settingsMenu.gameObject.SetActive(false);
        _gameplayUI.HideUIButtons();
        _gameplayUI.AddUIButtonsAsFocusableObjects();

        LevelDef currentLevelDef = GetCurrentLevelDef();
        _gameMode = GameModeRule.Create(currentLevelDef.mode);
        _levelLabel.text = currentLevelDef.levelName;
        _modeLabel.text = _gameMode.GetModeDescription();
        int[] levelDefIds = GetCurrentLevelCardIds();
        SetBackgroundToLevelDef();

        GenerateCardGrid(levelDefIds);
        InputManager.Instance.isInputAllowed = true;
        InputManager.Instance.SetInputContext(InputContext.Gameplay);

        StartCoroutine(AnimateGridIntro());
    }

    public void RestartLevel ()
    {
        InputManager.Instance.isInputAllowed = false;
        SceneManager.LoadScene(GameplaySceneName);
    }

    [Button("Skip Level")]
    public void GoToNextLevel ()
    {
        currentLevelIndex++;
        int maxLevel = _levelOrder.levels.Count - 1;

        if (currentLevelIndex > maxLevel)
        {
            currentLevelIndex = 0;
            // TODO: go to end scene
            SceneManager.LoadScene("Title");
            return;
        }

        SceneManager.LoadScene(GameplaySceneName);
    }

    void OnEnable()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded += OnSceneLoaded;
        Messenger<Card>.AddListener(GameEvent.CARD_SELECTED, OnCardSelect);
    }

    void OnDisable()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Messenger<Card>.RemoveListener(GameEvent.CARD_SELECTED, OnCardSelect);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene Loaded");

        if (scene.name == GameplaySceneName)
        {
            SetupLevel();
        }
    }

    public IInteractableObject GetFirstFocusableObject ()
    {
        return Cards.FirstOrDefault((c) => !c.isMatched);
    }

    public void OnShowSettings ()
    {
        _settingsMenu.gameObject.SetActive(true);

        InputManager.Instance.isInputAllowed = false;
        InputManager.Instance.RemoveFocus();
        InputManager.Instance.SetInputContext(InputContext.UI);

        _settingsMenu.SetFirstSelectedObject();
        _gameplayUI.HideUIButtons();
    }

    public void OnHideSettings ()
    {
        _settingsMenu.gameObject.SetActive(false);

        InputManager.Instance.isInputAllowed = true;
        InputManager.Instance.SetInputContext(InputContext.Gameplay);

        _gameplayUI.ShowUIButtons();
    }

    public void OnCardSelect(Card card)
    {
        if (IsSelectionComplete()) return;

        if (card.isHidden)
        {
            card.Show();
            RegisterCardSelection(card);
        } else
        {
            card.Hide();
        }
    }

    public void RegisterCardSelection(Card card)
    {
        bool isFirstSelected = _revealedCards.Count == 0;

        _revealedCards.Add(card);
        card.Lock();
        InputManager.Instance.RemoveFocus();

        if (!isFirstSelected)
        {
            InputManager.Instance.isInputAllowed = false;
            StartCoroutine(CheckForMatch());
        }
    }

    private bool IsSelectionComplete ()
    {
        return _revealedCards.Count == _gameMode.GetCardsToMatch();
    }

    public LevelDef GetCurrentLevelDef ()
    {
        return _levelOrder.levels[currentLevelIndex];
    }

    private IEnumerator CheckForMatch()
    {
        InputManager.Instance.RemoveFocus();

        bool isMatch = _gameMode.AreCardsMatched(_revealedCards);
        if (isMatch)
        {
            // Allow the game to continue if the selection is correct but not complete
            if (!IsSelectionComplete()) {
                InputManager.Instance.isInputAllowed = true;
                yield break;
            }

            foreach (Card card in _revealedCards)
            {
                card.Lock();
                card.isMatched = true;
            }

            _score += 1;
            InputManager.Instance.isInputAllowed = true;

             yield return new WaitForSeconds(0.1f);

            _scoreLabel.text = "Matching sets found: " + _score;
        }
        else
        {
            yield return new WaitForSeconds(0.6f);

            foreach (Card card in _revealedCards)
            {
                card.Hide();
            }

            yield return new WaitForSeconds(0.5f);

            foreach (Card card in _revealedCards)
            {
                card.Unlock();
            }

            InputManager.Instance.isInputAllowed = true;
            InputManager.Instance.SetFocusToLastFocused();
        }

        _revealedCards.Clear();

        yield return CheckForLevelComplete();
    }

    private IEnumerator CheckForLevelComplete ()
    {
        bool isLevelComplete = true;

        foreach (Card card in Cards)
        {
            if (!card.isMatched)
            {
                isLevelComplete = false;
                break;
            }
        }

        if (isLevelComplete)
        {
            InputManager.Instance.isInputAllowed = false;
            yield return new WaitForSeconds(0.5f);

            yield return AnimateCardsOutro();

            yield return new WaitForSeconds(0.5f);

            GoToNextLevel();
        } else yield return null;
    }

    private void SetBackgroundToLevelDef ()
    {
        LevelDef levelDef = GetCurrentLevelDef();
        _gameBackground.SetBackgroundById(levelDef.backgroundId);
    }

    private int[] GetCurrentLevelCardIds ()
    {
        LevelDef levelDef = GetCurrentLevelDef();

        int[] availableIds = levelDef.availableIds;
        int[] levelDefIds = Utils.RepeatArrayElementsBy(levelDef.availableIds, _gameMode.GetCardRepetition());

        levelDefIds = Utils.ShuffleArray(levelDefIds);

        return levelDefIds;
    }

    private void GenerateCardGrid(int[] cardIds)
    {
        _grid.GeneratePositions(cardIds.Length);
        Vector3 cardHolderPosition = _gameArea.GetHolderPosition();

        for (int index = 0; index < cardIds.Length; index++)
        {
            int id = cardIds[index];

            UnityEngine.GameObject cardObject;
            Card card;

            cardObject = Instantiate(cardPrefab);
            card = cardObject.GetComponent<Card>();
            card.Lock();

            if (cardObject != cardPrefab) cardObject.transform.localScale = cardPrefab.transform.localScale;

            card.InitializeCard(id, images[id]);

            // Set the cards in the Card Holder position and set their z sequentially
            card.transform.position = new (cardHolderPosition.x, cardHolderPosition.y, cardHolderPosition.z - (0.1f * index));

            GridObject _gridObject = card.gameObject.GetComponent<GridObject>();

            Vector3 gridPosition = _grid.GetPositionAt(index);
            _gridObject.homePosition = new (gridPosition.x, gridPosition.y, card.transform.position.z);
            _gridObject.index = index;

            Cards.Add(card);
            InputManager.Instance.AddFocusableObject(card);
        }
    }

    private IEnumerator AnimateGridIntro()
    {
        AudioManager.Instance.PlaySound("card-shuffle");
        yield return new WaitForSeconds(0.2f);

        List<Card> sortedCards = Cards.OrderByDescending(c => c.gameObject.GetComponent<GridObject>().index).ToList();

        Vector3 initialPosition = _gameArea.GetHolderPosition();
        
        float duration = 0.5f;
        float delay = 0.1f;

        for (int i = 0; i < sortedCards.Count; i++)
        {
            Card card = sortedCards[i];

            Vector3 targetPosition = card.GetComponent<GridObject>().homePosition;
            card.transform.DOMove(targetPosition, duration)
            .SetDelay(i * delay)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => card.Unlock() );
        }

        yield return new WaitForSeconds(duration + (delay * sortedCards.Count));

        _gameplayUI.ShowUIButtons();
    }

    private IEnumerator AnimateCardsOutro()
    {
        _gameplayUI.HideUIButtons();

        AudioManager.Instance.PlaySound("card-shuffle");
        yield return new WaitForSeconds(0.2f);

        float duration = 0.5f;
        float delay = 0.05f;

        List<Card> sortedCards = Cards.OrderBy(c => c.gameObject.GetComponent<GridObject>().index).ToList();

        Vector3 targetPosition = _gameArea.GetHolderPosition();

        for (int i = 0; i < sortedCards.Count; i++)
        {
            Card card = sortedCards[i];

            card.transform.DOMove(targetPosition, duration)
            .SetDelay(i * delay)
            .SetEase(Ease.InOutQuad);
        }

        yield return new WaitForSeconds(duration + (delay * sortedCards.Count));
    }

    private IEnumerator AnimateGivenCardsOutro(List<Card> cards)
    {
        float duration = 0.5f;
        float delay = 0.05f;

        List<Card> sortedCards = cards.OrderBy(c => c.gameObject.GetComponent<GridObject>().index).ToList();

        Vector3 targetPosition = _gameArea.GetHolderPosition();

        for (int i = 0; i < sortedCards.Count; i++)
        {
            Card card = sortedCards[i];

            card.transform.DOMove(targetPosition, duration)
            .SetDelay(i * delay)
            .SetEase(Ease.InOutQuad);
        }

        yield return null;
    }
}