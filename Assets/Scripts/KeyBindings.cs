using UnityEngine;

public static class KeyBindings
{
    const string JumpPref = "Keybind_Jump";
    const string SprintPref = "Keybind_Sprint";
    const string CrouchPref = "Keybind_Crouch";
    const string InteractPref = "Keybind_Interact";

    public static KeyCode Jump
    {
        get => (KeyCode)PlayerPrefs.GetInt(JumpPref, (int)KeyCode.Space);
        set => PlayerPrefs.SetInt(JumpPref, (int)value);
    }

    public static KeyCode Sprint
    {
        get => (KeyCode)PlayerPrefs.GetInt(SprintPref, (int)KeyCode.LeftShift);
        set => PlayerPrefs.SetInt(SprintPref, (int)value);
    }

    public static KeyCode Crouch
    {
        get => (KeyCode)PlayerPrefs.GetInt(CrouchPref, (int)KeyCode.LeftControl);
        set => PlayerPrefs.SetInt(CrouchPref, (int)value);
    }

    public static KeyCode Interact
    {
        get => (KeyCode)PlayerPrefs.GetInt(InteractPref, (int)KeyCode.E);
        set => PlayerPrefs.SetInt(InteractPref, (int)value);
    }
}
