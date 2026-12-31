using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// The pause menu
/// Author: aayan
/// </summary>
public class PauseMenu : BaseMenu
{
    [Header("Button References")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    private int selectedIndex = 0;
    private Button[] buttons;

    protected override void Awake()
    {
        base.Awake();

        buttons = new[] { resumeButton, settingsButton, quitButton };

        resumeButton.onClick.AddListener(OnResume);
        settingsButton.onClick.AddListener(OnSettings);
        quitButton.onClick.AddListener(OnQuit);
        // settings and quit not wired yet
    }

    // escape toggles pause
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isOpen) OnResume();
            else MenuManager.Instance.OpenPause();
        }
    }

    protected override void OnOpen()
    {
        Time.timeScale = 0f; // freeze game
        selectedIndex = 0;
        StartCoroutine(DelaySelect());
    }

    protected override void OnClose()
    {
        Time.timeScale = 1f; // unfreeze game
    }

    public override void HandleNavigate(Vector2 direction)
    {
        if (direction.y > 0.5f) //up
            selectedIndex = (selectedIndex - 1 + buttons.Length) % buttons.Length;
        else if (direction.y < -0.5f) //down
            selectedIndex = (selectedIndex + 1) % buttons.Length;

        HighlightButton(selectedIndex);
    }

    public override void HandleSubmit()
    {
        buttons[selectedIndex].onClick.Invoke();
    }

    // escape is handled in Update
    public override void HandleCancel() { }

    private IEnumerator DelaySelect()
    {
        yield return null;
        HighlightButton(selectedIndex);
    }

    private void HighlightButton(int index)
    {
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(buttons[index].gameObject);
    }

    private void OnResume()
    {
        MenuManager.Instance.CloseMenu();
    }

    private void OnSettings()
    {
        Debug.Log("[PauseMenu.cs] no settings functionality right now");
    }

    private void OnQuit()
    {
        MenuManager.Instance.CloseMenu();
        SceneManager.LoadScene("MainMenu");
    }
}