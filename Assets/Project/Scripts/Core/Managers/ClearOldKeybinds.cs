using UnityEngine;

public class ClearOldKeybinds : MonoBehaviour
{
    void Awake()
    {
        string[] keybindKeys = { "moveUp", "moveDown", "moveLeft", "moveRight", "jump",
            "openInventory", "openStatus", "pause", "closeMenu", "interact",
            "useHealthPotion", "useManaPotion", "useSpeedPotion", "resetCamera",
            "selectTarget", "toggleAutoAttack" };

        foreach (var key in keybindKeys)
            PlayerPrefs.DeleteKey(key);

        for (int i = 0; i < 5; i++)
            PlayerPrefs.DeleteKey($"skillKey_{i}");

        PlayerPrefs.Save();

        Debug.Log("Keybinds antigos limpos!");
    }
}