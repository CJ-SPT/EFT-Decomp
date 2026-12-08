// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ED3")]
[ExecuteInEditMode]
public class FollowerCullingObject : CullingObject
{
    [Token(Token = "0x4005C17")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<bool> m_OnVisibilityChanged;

    [Token(Token = "0x4005C18")]
    [FieldOffset(Offset = "0x88")]
    private Func<Transform> _transformGetter;

    [Token(Token = "0x17000F8E")]
    public override bool IsDynamic
    {
        [Token(Token = "0x60064C0")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "20")]
        get
        {
            // Reimplemented token=0x060064C0 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1400011C")]
    public event Action<bool> OnVisibilityChanged
    {
        [Token(Token = "0x60064BC")]
        [Address(RVA = "0x2085DF0", Offset = "0x20847F0", VA = "0x182085DF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BC token=0x60064BC RVA=0x2085DF0"); }
        [Token(Token = "0x60064BD")]
        [Address(RVA = "0x2085F10", Offset = "0x2084910", VA = "0x182085F10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BD token=0x60064BD RVA=0x2085F10"); }
    }

    [Token(Token = "0x60064BE")]
    [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
    public void Init(Func<Transform> transformGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BE token=0x60064BE RVA=0x7229E0");
    }

    [Token(Token = "0x60064BF")]
    [Address(RVA = "0x2086030", Offset = "0x2084A30", VA = "0x182086030")]
    public void SetParams(float radius, Vector3 shift, float cullDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BF token=0x60064BF RVA=0x2086030");
    }

    [Token(Token = "0x60064C1")]
    [Address(RVA = "0xCD8B70", Offset = "0xCD7570", VA = "0x180CD8B70", Slot = "28")]
    protected override Transform GetTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064C1 token=0x60064C1 RVA=0xCD8B70");
    }

    [Token(Token = "0x60064C2")]
    [Address(RVA = "0x20860E0", Offset = "0x2084AE0", VA = "0x1820860E0", Slot = "21")]
    public override void SetVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064C2 token=0x60064C2 RVA=0x20860E0");
    }

    [Token(Token = "0x60064C3")]
    [Address(RVA = "0x2086130", Offset = "0x2084B30", VA = "0x182086130")]
    public FollowerCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064C3 token=0x60064C3 RVA=0x2086130");
    }
}
