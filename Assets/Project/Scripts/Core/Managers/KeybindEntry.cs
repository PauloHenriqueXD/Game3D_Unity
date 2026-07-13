using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum KeybindCategory
{
    Basic,
    Advanced,
    Skills,
    Interface,
    Others,
    Sounds
}

public class KeybindEntry
{
    public string DisplayName;
    public KeybindCategory Category;
    public Func<Key> Getter;
    public Action<Key> Setter;

    public KeybindEntry(string displayName, KeybindCategory category, Func<Key> getter, Action<Key> setter)
    {
        DisplayName = displayName;
        Category = category;
        Getter = getter;
        Setter = setter;
    }
}