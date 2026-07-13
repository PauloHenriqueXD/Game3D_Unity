using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [Header("Movimentação")]
    public Key moveUp = Key.W;
    public Key moveDown = Key.S;
    public Key moveLeft = Key.A;
    public Key moveRight = Key.D;
    public Key jump = Key.Space;

    [Header("Skills")]
    public List<Key> skillKeys = new List<Key>
    {
        Key.Digit1,
        Key.Digit2,
        Key.Digit3,
        Key.Digit4,
        Key.Digit5
    };

    [Header("Janelas e Menu")]
    public Key openInventory = Key.I;
    public Key openStatus = Key.C;
    public Key pause = Key.Pause;
    public Key closeMenu = Key.Escape;

    [Header("Interação")]
    public Key interact = Key.F;

    [Header("Poções")]
    public Key useHealthPotion = Key.Q;
    public Key useManaPotion = Key.E;
    public Key useSpeedPotion = Key.R;

    [Header("Câmera")]
    public Key resetCamera = Key.F12;

    [Header("Targeting")]
    public Key selectTarget = Key.Tab;

    [Header("Combate")]
    public Key toggleAutoAttack = Key.G;

    // Chaves padrão para as skills, usadas para resetar ou como fallback
    static readonly Key[] defaultSkillKeys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadKeybinds();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveKeybinds()
    {
        PlayerPrefs.SetInt("moveUp", (int)moveUp);
        PlayerPrefs.SetInt("moveDown", (int)moveDown);
        PlayerPrefs.SetInt("moveLeft", (int)moveLeft);
        PlayerPrefs.SetInt("moveRight", (int)moveRight);
        PlayerPrefs.SetInt("jump", (int)jump);

        for (int i = 0; i < skillKeys.Count; i++)
            PlayerPrefs.SetInt($"skillKey_{i}", (int)skillKeys[i]);

        PlayerPrefs.SetInt("openInventory", (int)openInventory);
        PlayerPrefs.SetInt("openStatus", (int)openStatus);
        PlayerPrefs.SetInt("pause", (int)pause);
        PlayerPrefs.SetInt("closeMenu", (int)closeMenu);
        PlayerPrefs.SetInt("interact", (int)interact);
        PlayerPrefs.SetInt("useHealthPotion", (int)useHealthPotion);
        PlayerPrefs.SetInt("useManaPotion", (int)useManaPotion);
        PlayerPrefs.SetInt("useSpeedPotion", (int)useSpeedPotion);
        PlayerPrefs.SetInt("resetCamera", (int)resetCamera);
        PlayerPrefs.SetInt("selectTarget", (int)selectTarget);
        PlayerPrefs.SetInt("toggleAutoAttack", (int)toggleAutoAttack);
        PlayerPrefs.Save();
    }

    public void LoadKeybinds()
    {
        moveUp = (Key)PlayerPrefs.GetInt("moveUp", (int)moveUp);
        moveDown = (Key)PlayerPrefs.GetInt("moveDown", (int)moveDown);
        moveLeft = (Key)PlayerPrefs.GetInt("moveLeft", (int)moveLeft);
        moveRight = (Key)PlayerPrefs.GetInt("moveRight", (int)moveRight);
        jump = (Key)PlayerPrefs.GetInt("jump", (int)jump);

        for (int i = 0; i < skillKeys.Count; i++)
            skillKeys[i] = (Key)PlayerPrefs.GetInt($"skillKey_{i}", (int)skillKeys[i]);

        openInventory = (Key)PlayerPrefs.GetInt("openInventory", (int)openInventory);
        openStatus = (Key)PlayerPrefs.GetInt("openStatus", (int)openStatus);
        pause = (Key)PlayerPrefs.GetInt("pause", (int)pause);
        closeMenu = (Key)PlayerPrefs.GetInt("closeMenu", (int)closeMenu);
        interact = (Key)PlayerPrefs.GetInt("interact", (int)interact);
        useHealthPotion = (Key)PlayerPrefs.GetInt("useHealthPotion", (int)useHealthPotion);
        useManaPotion = (Key)PlayerPrefs.GetInt("useManaPotion", (int)useManaPotion);
        useSpeedPotion = (Key)PlayerPrefs.GetInt("useSpeedPotion", (int)useSpeedPotion);
        resetCamera = (Key)PlayerPrefs.GetInt("resetCamera", (int)resetCamera);
        selectTarget = (Key)PlayerPrefs.GetInt("selectTarget", (int)selectTarget);
        toggleAutoAttack = (Key)PlayerPrefs.GetInt("toggleAutoAttack", (int)toggleAutoAttack);
    }

    public void ResetToDefaults()
    {
        moveUp = Key.W;
        moveDown = Key.S;
        moveLeft = Key.A;
        moveRight = Key.D;
        jump = Key.Space;

        skillKeys = new List<Key>(defaultSkillKeys);

        openInventory = Key.I;
        openStatus = Key.C;
        pause = Key.Pause;
        closeMenu = Key.Escape;
        interact = Key.F;
        useHealthPotion = Key.Q;
        useManaPotion = Key.E;
        useSpeedPotion = Key.R;
        resetCamera = Key.F12;
        selectTarget = Key.Tab;
        toggleAutoAttack = Key.G;
        SaveKeybinds();
    }

    public List<KeybindEntry> GetKeybindEntries()
    {
        var entries = new List<KeybindEntry>();

        // Basic Controls
        entries.Add(new KeybindEntry("Mover para Frente", KeybindCategory.Basic, () => moveUp, k => moveUp = k));
        entries.Add(new KeybindEntry("Mover para Trás", KeybindCategory.Basic, () => moveDown, k => moveDown = k));
        entries.Add(new KeybindEntry("Mover para Esquerda", KeybindCategory.Basic, () => moveLeft, k => moveLeft = k));
        entries.Add(new KeybindEntry("Mover para Direita", KeybindCategory.Basic, () => moveRight, k => moveRight = k));
        entries.Add(new KeybindEntry("Pular", KeybindCategory.Basic, () => jump, k => jump = k));
        entries.Add(new KeybindEntry("Interagir", KeybindCategory.Basic, () => interact, k => interact = k));

        // Advanced Controls
        entries.Add(new KeybindEntry("Poção de Vida", KeybindCategory.Advanced, () => useHealthPotion, k => useHealthPotion = k));
        entries.Add(new KeybindEntry("Poção de Mana", KeybindCategory.Advanced, () => useManaPotion, k => useManaPotion = k));
        entries.Add(new KeybindEntry("Poção de Velocidade", KeybindCategory.Advanced, () => useSpeedPotion, k => useSpeedPotion = k));
        entries.Add(new KeybindEntry("Resetar Câmera", KeybindCategory.Advanced, () => resetCamera, k => resetCamera = k));
        entries.Add(new KeybindEntry("Selecionar Alvo", KeybindCategory.Advanced, () => selectTarget, k => selectTarget = k));
        entries.Add(new KeybindEntry("Ataque Automático", KeybindCategory.Advanced, () => toggleAutoAttack, k => toggleAutoAttack = k));

        // Skill Shortcuts
        for (int i = 0; i < skillKeys.Count; i++)
        {
            int index = i;
            entries.Add(new KeybindEntry($"Skill {index + 1}", KeybindCategory.Skills,
                () => skillKeys[index],
                k => skillKeys[index] = k));
        }

        // Interface Shortcuts
        entries.Add(new KeybindEntry("Abrir Inventário", KeybindCategory.Interface, () => openInventory, k => openInventory = k));
        entries.Add(new KeybindEntry("Abrir Status", KeybindCategory.Interface, () => openStatus, k => openStatus = k));
        entries.Add(new KeybindEntry("Pausar", KeybindCategory.Interface, () => pause, k => pause = k));
        entries.Add(new KeybindEntry("Fechar Menu", KeybindCategory.Interface, () => closeMenu, k => closeMenu = k));

        return entries;
    }
}