// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015CC")]
public class CutsceneObjects : MonoBehaviour
{
    [Token(Token = "0x400832A")]
    [FieldOffset(Offset = "0x20")]
    public string cutsceneId;

    [Token(Token = "0x400832B")]
    [FieldOffset(Offset = "0x28")]
    public List<GameObject> activateOnStart;

    [Token(Token = "0x400832C")]
    [FieldOffset(Offset = "0x30")]
    public List<GameObject> deactivateOnStart;

    [Token(Token = "0x400832D")]
    [FieldOffset(Offset = "0x38")]
    public List<GameObject> activateOnEnd;

    [Token(Token = "0x400832E")]
    [FieldOffset(Offset = "0x40")]
    public List<GameObject> deactivateOnEnd;

    [Token(Token = "0x6008C7A")]
    [Address(RVA = "0x2462C00", Offset = "0x2461600", VA = "0x182462C00")]
    public void ApplyStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7A token=0x6008C7A RVA=0x2462C00");
    }

    [Token(Token = "0x6008C7B")]
    [Address(RVA = "0x2462C30", Offset = "0x2461630", VA = "0x182462C30")]
    public void ApplyEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7B token=0x6008C7B RVA=0x2462C30");
    }

    [Token(Token = "0x6008C7C")]
    [Address(RVA = "0x2462C60", Offset = "0x2461660", VA = "0x182462C60")]
    private void SetObjectsActive(IEnumerable<GameObject> gameObjects, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7C token=0x6008C7C RVA=0x2462C60");
    }

    [Token(Token = "0x6008C7D")]
    [Address(RVA = "0x2462F10", Offset = "0x2461910", VA = "0x182462F10")]
    public CutsceneObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C7D token=0x6008C7D RVA=0x2462F10");
    }
}
