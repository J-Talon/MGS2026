// Authors: [Jacky, Jeremy, Mark]

using UnityEngine;
using UnityEngine.InputSystem;

namespace Grid
{
    /// <summary>
    /// Class should be invoked only by the grid manager itself in awake (in the same game object as well) 
    /// </summary>
    public class GridManagerDebugger : MonoBehaviour
    {
        //Public interface references to the manager
        IGridSystemControl managerControls;
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            managerControls = gameObject.GetComponent<GridManager>().GetManipulator();
        }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.jKey.wasReleasedThisFrame) //increase player control
        {
            managerControls.RespectfulAdvanceTerritory(true);
        }
        if (Keyboard.current.hKey.wasReleasedThisFrame) //decrease player control
        {
            managerControls.RespectfulAdvanceTerritory(false);
        }

        }
    }
}
