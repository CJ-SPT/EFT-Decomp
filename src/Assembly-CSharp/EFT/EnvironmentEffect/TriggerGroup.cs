// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect;

[Token(Token = "0x20033AE")]
public class TriggerGroup : MonoBehaviour, EnvironmentManagerBase.IAABB
{
    [Token(Token = "0x401090B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public Bounds Bounds;

    [Token(Token = "0x401090C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public List<IndoorTrigger> _childrenTriggers;

    [Token(Token = "0x401090D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public List<TriggerGroup> _childrenGroups;

    [Token(Token = "0x6013995")]
    [Address(RVA = "0x1270210", Offset = "0x126EC10", VA = "0x181270210")]
    public void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013995 token=0x6013995 RVA=0x1270210");
    }

    [Token(Token = "0x6013996")]
    [Address(RVA = "0x12702B0", Offset = "0x126ECB0", VA = "0x1812702B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013996 token=0x6013996 RVA=0x12702B0");
    }

    [Token(Token = "0x6013997")]
    [Address(RVA = "0x12703B0", Offset = "0x126EDB0", VA = "0x1812703B0", Slot = "4")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013997 token=0x6013997 RVA=0x12703B0");
    }

    [Token(Token = "0x6013998")]
    [Address(RVA = "0x1270B90", Offset = "0x126F590", VA = "0x181270B90", Slot = "5")]
    [CanBeNull]
    public IndoorTrigger Check(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013998 token=0x6013998 RVA=0x1270B90");
    }

    [Token(Token = "0x6013999")]
    [Address(RVA = "0x1270F00", Offset = "0x126F900", VA = "0x181270F00")]
    private void EncapsulateBounds(Bounds bound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013999 token=0x6013999 RVA=0x1270F00");
    }

    [Token(Token = "0x601399A")]
    [Address(RVA = "0x1271130", Offset = "0x126FB30", VA = "0x181271130")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601399A token=0x601399A RVA=0x1271130");
    }

    [Token(Token = "0x601399B")]
    [Address(RVA = "0x1271220", Offset = "0x126FC20", VA = "0x181271220")]
    public TriggerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601399B token=0x601399B RVA=0x1271220");
    }

    [Token(Token = "0x601399C")]
    [Address(RVA = "0x12713B0", Offset = "0x126FDB0", VA = "0x1812713B0")]
    [CompilerGenerated]
    private bool _003CReinit_003Eb__5_0(TriggerGroup t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601399C token=0x601399C RVA=0x12713B0");
    }
}
