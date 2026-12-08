// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Token(Token = "0x200222F")]
[ExecuteInEditMode]
[ScriptOrder(20001)]
public class WaterContainer : MonoBehaviour
{
    [Token(Token = "0x400C4A8")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<WaterContainer> m_OnAdd;

    [Token(Token = "0x400C4A9")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action<WaterContainer> m_OnRemove;

    [Token(Token = "0x400C4AA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private WaterSettings _settings;

    [Token(Token = "0x400C4AB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Space(5f)]
    private List<WaterObject> _targets;

    [Token(Token = "0x400C4AC")]
    [FieldOffset(Offset = "0x30")]
    private MaterialPropertyBlock _block;

    [Token(Token = "0x17001F82")]
    public MaterialPropertyBlock Block
    {
        [Token(Token = "0x600DC13")]
        [Address(RVA = "0xBF8CA0", Offset = "0xBF76A0", VA = "0x180BF8CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC13 token=0x600DC13 RVA=0xBF8CA0"); }
    }

    [Token(Token = "0x17001F83")]
    public IReadOnlyList<WaterObject> Targets
    {
        [Token(Token = "0x600DC14")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC14 token=0x600DC14 RVA=0x7246A0"); }
    }

    [Token(Token = "0x14000284")]
    public static event Action<WaterContainer> OnAdd
    {
        [Token(Token = "0x600DC0F")]
        [Address(RVA = "0xBF87C0", Offset = "0xBF71C0", VA = "0x180BF87C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC0F token=0x600DC0F RVA=0xBF87C0"); }
        [Token(Token = "0x600DC10")]
        [Address(RVA = "0xBF88F0", Offset = "0xBF72F0", VA = "0x180BF88F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC10 token=0x600DC10 RVA=0xBF88F0"); }
    }

    [Token(Token = "0x14000285")]
    public static event Action<WaterContainer> OnRemove
    {
        [Token(Token = "0x600DC11")]
        [Address(RVA = "0xBF8A20", Offset = "0xBF7420", VA = "0x180BF8A20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC11 token=0x600DC11 RVA=0xBF8A20"); }
        [Token(Token = "0x600DC12")]
        [Address(RVA = "0xBF8B60", Offset = "0xBF7560", VA = "0x180BF8B60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC12 token=0x600DC12 RVA=0xBF8B60"); }
    }

    [Token(Token = "0x600DC15")]
    [Address(RVA = "0xBF8CB0", Offset = "0xBF76B0", VA = "0x180BF8CB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC15 token=0x600DC15 RVA=0xBF8CB0");
    }

    [Token(Token = "0x600DC16")]
    [Address(RVA = "0xBF8D90", Offset = "0xBF7790", VA = "0x180BF8D90")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC16 token=0x600DC16 RVA=0xBF8D90");
    }

    [Token(Token = "0x600DC17")]
    [Address(RVA = "0xBF8DF0", Offset = "0xBF77F0", VA = "0x180BF8DF0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC17 token=0x600DC17 RVA=0xBF8DF0");
    }

    [Token(Token = "0x600DC18")]
    [Address(RVA = "0xBF8E10", Offset = "0xBF7810", VA = "0x180BF8E10")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC18 token=0x600DC18 RVA=0xBF8E10");
    }

    [Token(Token = "0x600DC19")]
    [Address(RVA = "0xBF8E70", Offset = "0xBF7870", VA = "0x180BF8E70")]
    private MaterialPropertyBlock GetSettingsBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC19 token=0x600DC19 RVA=0xBF8E70");
    }

    [Token(Token = "0x600DC1A")]
    [Address(RVA = "0xBF9000", Offset = "0xBF7A00", VA = "0x180BF9000")]
    public WaterContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1A token=0x600DC1A RVA=0xBF9000");
    }
}
