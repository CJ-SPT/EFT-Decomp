// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BE5")]
public abstract class ResourceIcon : IResourceIcon
{
    [Token(Token = "0x400474B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly int Hash__BackingField;

    [Token(Token = "0x400474C")]
    [FieldOffset(Offset = "0x18")]
    private Sprite _sprite;

    [Token(Token = "0x400474D")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableEvent _onChanged;

    [Token(Token = "0x17000D0A")]
    public int Hash
    {
        [Token(Token = "0x6005486")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005486 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hash__BackingField;
        }
    }

    [Token(Token = "0x17000D0B")]
    public Sprite Sprite
    {
        [Token(Token = "0x6005487")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06005487 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sprite;
        }
        [Token(Token = "0x6005488")]
        [Address(RVA = "0x1ECD670", Offset = "0x1ECC070", VA = "0x181ECD670", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005488 token=0x6005488 RVA=0x1ECD670"); }
    }

    [Token(Token = "0x17000D0C")]
    public IBindableEvent Changed
    {
        [Token(Token = "0x6005489")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005489 token=0x6005489 RVA=0x710A10"); }
    }

    [Token(Token = "0x600548A")]
    [Address(RVA = "0x14F3B30", Offset = "0x14F2530", VA = "0x1814F3B30", Slot = "8")]
    public void NotifyChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600548A token=0x600548A RVA=0x14F3B30");
    }

    [Token(Token = "0x600548B")]
    [Address(RVA = "0x1ECD810", Offset = "0x1ECC210", VA = "0x181ECD810")]
    protected ResourceIcon(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600548B token=0x600548B RVA=0x1ECD810");
    }

    [Token(Token = "0x600548C")]
    [Address(RVA = "0x12B7420", Offset = "0x12B5E20", VA = "0x1812B7420")]
    protected ResourceIcon(int hash, Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600548C token=0x600548C RVA=0x12B7420");
    }
}
