using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// The victory menu
/// Author: Logan (LogChiCha)
/// </summary>
public class VictoryMenu : BaseMenu
{
    // attach the button objects in the inspector to these
     [Header("Wave menu Button References")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button mainMenuButton;


    // VARIABLES
    //button arrays
    private Button[] buttons;

    //starting indexes
    private int selectedIndex = -1;

    
    // ran on game open (only once)
    protected override void Awake()
    {

        base.Awake();

        //attach any new buttons the this array (be aware of the order for the HandleNavigate method)
        buttons = new[] {continueButton, mainMenuButton};

        continueButton.onClick.AddListener(OnContinue);
        mainMenuButton.onClick.AddListener(OnMainMenu);
    }

    //function is ran every time menu is open
    protected override void OnOpen()
    {
       Debug.LogFormat($"[Victory Menu] Vitcory menu opened");
       
    }

    //on every close
    protected override void OnClose()
    {

    }

    // the way this works is determining what button you are on, and then telling Highlight method which new one to go to
    public override void HandleNavigate(Vector2 direction)
    {
         if (direction.y > 0.5f) //up
        {
            selectedIndex = (selectedIndex - 1 + buttons.Length) % buttons.Length;
        }
        else if (direction.y < -0.5f) //down
        {
            selectedIndex =  (selectedIndex + 1) % buttons.Length;
        }
        else if (direction.x > 0.5f) //right
        {
        }
        else if (direction.x < -0.5f) //left
        {
        }
        // do the highlight of the new selected button
        HighlightButton(selectedIndex);
    }

    // when the enter/space key is hit on a button, run what would be the same as clicking the button
    public override void HandleSubmit()
    {
        buttons[selectedIndex].onClick.Invoke();
    }

    // when escape key is hit (just runs OnClose)
    public override void HandleCancel()
    {
                Debug.Log("cancel");

        OnClose();
    }

    //highlight whichever button given index is
    private void HighlightButton(int index)
    {
        EventSystem.current.SetSelectedGameObject(buttons[index].gameObject);
        
    }

    public void OnContinue()
    {
               MenuManager.Instance.CloseMenu();

    }

    public void OnMainMenu()
    {
               MenuManager.Instance.CloseMenu();

    }
}
    
