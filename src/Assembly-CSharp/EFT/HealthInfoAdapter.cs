// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C25")]
public sealed class HealthInfoAdapter : IBaseHealthController
{
    [Serializable]
    [Token(Token = "0x2001C26")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A459")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A45A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Profile.HealthInfo.BodyPartInfo, float> _003C_003E9__14_0;

        [Token(Token = "0x400A45B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Profile.HealthInfo.BodyPartInfo, float> _003C_003E9__14_1;

        [Token(Token = "0x600BB14")]
        [Address(RVA = "0x8E6A10", Offset = "0x8E5410", VA = "0x1808E6A10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB14 token=0x600BB14 RVA=0x8E6A10");
        }

        [Token(Token = "0x600BB15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB15 token=0x600BB15 RVA=0x6C2000");
        }

        [Token(Token = "0x600BB16")]
        [Address(RVA = "0x8E6AB0", Offset = "0x8E54B0", VA = "0x1808E6AB0")]
        internal float _003CGetBodyPartHealth_003Eb__14_0(Profile.HealthInfo.BodyPartInfo part)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB16 token=0x600BB16 RVA=0x8E6AB0");
        }

        [Token(Token = "0x600BB17")]
        [Address(RVA = "0x8E6AE0", Offset = "0x8E54E0", VA = "0x1808E6AE0")]
        internal float _003CGetBodyPartHealth_003Eb__14_1(Profile.HealthInfo.BodyPartInfo part)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB17 token=0x600BB17 RVA=0x8E6AE0");
        }
    }

    [Token(Token = "0x400A453")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly ValueStruct Hydration__BackingField;

    [Token(Token = "0x400A454")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private readonly ValueStruct Energy__BackingField;

    [Token(Token = "0x400A455")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ValueStruct Temperature__BackingField;

    [Token(Token = "0x400A456")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private readonly ValueStruct Poison__BackingField;

    [Token(Token = "0x400A457")]
    [FieldOffset(Offset = "0x60")]
    private readonly Profile.HealthInfo _healthInfo;

    [Token(Token = "0x400A458")]
    [FieldOffset(Offset = "0x68")]
    private ValueStruct _health;

    [Token(Token = "0x17001C0D")]
    public ValueStruct Hydration
    {
        [Token(Token = "0x600BB0E")]
        [Address(RVA = "0x8E64C0", Offset = "0x8E4EC0", VA = "0x1808E64C0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB0E token=0x600BB0E RVA=0x8E64C0"); }
    }

    [Token(Token = "0x17001C0E")]
    public ValueStruct Energy
    {
        [Token(Token = "0x600BB0F")]
        [Address(RVA = "0x8E64E0", Offset = "0x8E4EE0", VA = "0x1808E64E0", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB0F token=0x600BB0F RVA=0x8E64E0"); }
    }

    [Token(Token = "0x17001C0F")]
    public ValueStruct Temperature
    {
        [Token(Token = "0x600BB10")]
        [Address(RVA = "0x8E6500", Offset = "0x8E4F00", VA = "0x1808E6500", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB10 token=0x600BB10 RVA=0x8E6500"); }
    }

    [Token(Token = "0x17001C10")]
    public ValueStruct Poison
    {
        [Token(Token = "0x600BB11")]
        [Address(RVA = "0x8E6520", Offset = "0x8E4F20", VA = "0x1808E6520", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB11 token=0x600BB11 RVA=0x8E6520"); }
    }

    [Token(Token = "0x600BB12")]
    [Address(RVA = "0x8E6540", Offset = "0x8E4F40", VA = "0x1808E6540", Slot = "8")]
    public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB12 token=0x600BB12 RVA=0x8E6540");
    }

    [Token(Token = "0x600BB13")]
    [Address(RVA = "0x8E68B0", Offset = "0x8E52B0", VA = "0x1808E68B0")]
    public HealthInfoAdapter(Profile.HealthInfo healthInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB13 token=0x600BB13 RVA=0x8E68B0");
    }
}
