// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ED4")]
public interface IDisablerCullingObjectEditor
{
    [Token(Token = "0x60064C4")]
    void ResetComponentsToDefaults();

    [Token(Token = "0x60064C5")]
    void SortComponentsToTurnOff();

    [Token(Token = "0x60064C6")]
    void EditorSetComponentsToTurnOff(Component[] components);

    [Token(Token = "0x60064C7")]
    T[] GetComponentsInChildren<T>(bool includeInactive);

    [Token(Token = "0x60064C8")]
    Component[] GetComponentsInChildren(Type t, bool includeInactive);
}
