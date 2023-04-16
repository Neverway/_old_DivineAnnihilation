using UnityEngine;

public class System_MenuManager2 : MonoBehaviour
{
    public GameObject focusedMenu;

    public void SetFocusedMenu(GameObject _menuObject)
    {
        focusedMenu = _menuObject;
    }
}
