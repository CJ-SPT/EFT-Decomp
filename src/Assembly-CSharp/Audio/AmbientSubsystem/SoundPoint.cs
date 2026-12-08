// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001240")]
public class SoundPoint : MonoBehaviour, ISoundPoint
{
    [Token(Token = "0x4006F86")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<EntityId> m_Occupied;

    [Token(Token = "0x4006F87")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<EntityId> m_Released;

    [Token(Token = "0x4006F88")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsOccupied__BackingField;

    [Token(Token = "0x1700122E")]
    public bool IsOccupied
    {
        [Token(Token = "0x60077BB")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060077BB nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOccupied__BackingField;
        }
        [Token(Token = "0x60077BC")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060077BC nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOccupied__BackingField = value;
        }
    }

    [Token(Token = "0x1400013E")]
    public event Action<EntityId> Occupied
    {
        [Token(Token = "0x60077B7")]
        [Address(RVA = "0x223F290", Offset = "0x223DC90", VA = "0x18223F290", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B7 token=0x60077B7 RVA=0x223F290"); }
        [Token(Token = "0x60077B8")]
        [Address(RVA = "0x223F3A0", Offset = "0x223DDA0", VA = "0x18223F3A0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B8 token=0x60077B8 RVA=0x223F3A0"); }
    }

    [Token(Token = "0x1400013F")]
    public event Action<EntityId> Released
    {
        [Token(Token = "0x60077B9")]
        [Address(RVA = "0x223F4B0", Offset = "0x223DEB0", VA = "0x18223F4B0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B9 token=0x60077B9 RVA=0x223F4B0"); }
        [Token(Token = "0x60077BA")]
        [Address(RVA = "0x223F5C0", Offset = "0x223DFC0", VA = "0x18223F5C0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077BA token=0x60077BA RVA=0x223F5C0"); }
    }

    [Token(Token = "0x60077BD")]
    [Address(RVA = "0x223F6D0", Offset = "0x223E0D0", VA = "0x18223F6D0", Slot = "9")]
    public void Occupy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077BD token=0x60077BD RVA=0x223F6D0");
    }

    [Token(Token = "0x60077BE")]
    [Address(RVA = "0x223F720", Offset = "0x223E120", VA = "0x18223F720", Slot = "10")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077BE token=0x60077BE RVA=0x223F720");
    }

    [Token(Token = "0x60077BF")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SoundPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077BF token=0x60077BF RVA=0x6C3700");
    }
}
