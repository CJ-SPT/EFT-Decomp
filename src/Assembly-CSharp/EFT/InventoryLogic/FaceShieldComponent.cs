// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D6C")]
public class FaceShieldComponent : ItemComponent
{
    [Token(Token = "0x2002D6D")]
    public enum EMask
    {
        [Token(Token = "0x400F4DA")]
        NoMask,

        [Token(Token = "0x400F4DB")]
        Narrow,

        [Token(Token = "0x400F4DC")]
        Wide,
    }

    [Serializable]
    [Token(Token = "0x2002D6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F4DD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F4DE")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_2;

        [Token(Token = "0x601190C")]
        [Address(RVA = "0x106A430", Offset = "0x1068E30", VA = "0x18106A430")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601190C token=0x601190C RVA=0x106A430");
        }

        [Token(Token = "0x601190D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601190D token=0x601190D RVA=0x6C2000");
        }

        [Token(Token = "0x601190E")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601190E token=0x601190E RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F4D4")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public readonly TogglableComponent Togglable;

    [Token(Token = "0x400F4D5")]
    [FieldOffset(Offset = "0x20")]
    [Diffable]
    public byte HitSeed;

    [NonSerialized]
    [Token(Token = "0x400F4D6")]
    [FieldOffset(Offset = "0x28")]
    public readonly BindableEvent HitsChanged;

    [Token(Token = "0x400F4D7")]
    [FieldOffset(Offset = "0x30")]
    private readonly IFaceShieldComponentTemplate _template;

    [Token(Token = "0x400F4D8")]
    [FieldOffset(Offset = "0x38")]
    private byte _hits;

    [Token(Token = "0x17002B55")]
    [Diffable]
    public byte Hits
    {
        [Token(Token = "0x6011903")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06011903 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hits;
        }
        [Token(Token = "0x6011904")]
        [Address(RVA = "0x1069CA0", Offset = "0x10686A0", VA = "0x181069CA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011904 token=0x6011904 RVA=0x1069CA0"); }
    }

    [Token(Token = "0x17002B56")]
    public EMask Mask
    {
        [Token(Token = "0x6011905")]
        [Address(RVA = "0x1069CE0", Offset = "0x10686E0", VA = "0x181069CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011905 token=0x6011905 RVA=0x1069CE0"); }
    }

    [Token(Token = "0x17002B57")]
    public float BlindnessProtection
    {
        [Token(Token = "0x6011906")]
        [Address(RVA = "0x1069D30", Offset = "0x1068730", VA = "0x181069D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011906 token=0x6011906 RVA=0x1069D30"); }
    }

    [Token(Token = "0x6011907")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void StoreValidationTimestamp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011907 token=0x6011907 RVA=0x6C2000");
    }

    [Token(Token = "0x6011908")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool TimestampIsValid(int frameCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011908 token=0x6011908 RVA=0x746A10");
    }

    [Token(Token = "0x6011909")]
    [Address(RVA = "0x1069D80", Offset = "0x1068780", VA = "0x181069D80")]
    public FaceShieldComponent(Item item, [CanBeNull] TogglableComponent togglable, IFaceShieldComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011909 token=0x6011909 RVA=0x1069D80");
    }

    [Token(Token = "0x601190A")]
    [Address(RVA = "0x106A310", Offset = "0x1068D10", VA = "0x18106A310")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601190A token=0x601190A RVA=0x106A310");
    }

    [Token(Token = "0x601190B")]
    [Address(RVA = "0x106A360", Offset = "0x1068D60", VA = "0x18106A360")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601190B token=0x601190B RVA=0x106A360");
    }
}
