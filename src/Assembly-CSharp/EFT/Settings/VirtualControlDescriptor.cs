// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT.Settings;

[Token(Token = "0x200226C")]
public class VirtualControlDescriptor
{
    [Token(Token = "0x400C616")]
    [FieldOffset(Offset = "0x10")]
    public EGameKey SourceKey;

    [Token(Token = "0x400C617")]
    [FieldOffset(Offset = "0x14")]
    public EGameKey TargetKey;

    [Token(Token = "0x400C618")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EPressType? PressType__BackingField;

    [Token(Token = "0x400C619")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly InputSource[] ExtraVariants__BackingField;

    [Token(Token = "0x400C61A")]
    [FieldOffset(Offset = "0x28")]
    public EPressType[] EnableForSourcePressType;

    [Token(Token = "0x400C61B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly bool IgnorePool__BackingField;

    [Token(Token = "0x17001FB1")]
    public EPressType? PressType
    {
        [Token(Token = "0x600DD1E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD1E token=0x600DD1E RVA=0x765DD0"); }
    }

    [Token(Token = "0x17001FB2")]
    public InputSource[] ExtraVariants
    {
        [Token(Token = "0x600DD1F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DD1F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExtraVariants__BackingField;
        }
    }

    [Token(Token = "0x17001FB3")]
    public bool IgnorePool
    {
        [Token(Token = "0x600DD20")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DD20 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IgnorePool__BackingField;
        }
    }

    [Token(Token = "0x600DD21")]
    [Address(RVA = "0xC2E170", Offset = "0xC2CB70", VA = "0x180C2E170")]
    public VirtualControlDescriptor(
        EGameKey sourceKey,
        EGameKey targetKey,
        EPressType newPressType,
        params EPressType[] enableForSourcePressType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD21 token=0x600DD21 RVA=0xC2E170");
    }

    [Token(Token = "0x600DD22")]
    [Address(RVA = "0xC2E240", Offset = "0xC2CC40", VA = "0x180C2E240")]
    public VirtualControlDescriptor(EGameKey sourceKey, EGameKey targetKey, EPressType newPressType, params InputSource[] extraVariants)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD22 token=0x600DD22 RVA=0xC2E240");
    }

    [Token(Token = "0x600DD23")]
    [Address(RVA = "0xC2E310", Offset = "0xC2CD10", VA = "0x180C2E310")]
    public VirtualControlDescriptor(
        EGameKey sourceKey,
        EGameKey targetKey,
        EPressType newPressType,
        bool ignorePool,
        params InputSource[] extraVariants
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD23 token=0x600DD23 RVA=0xC2E310");
    }

    [Token(Token = "0x600DD24")]
    [Address(RVA = "0xC2E3E0", Offset = "0xC2CDE0", VA = "0x180C2E3E0")]
    public VirtualControlDescriptor(EGameKey sourceKey, EGameKey targetKey, params InputSource[] extraVariants)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD24 token=0x600DD24 RVA=0xC2E3E0");
    }
}
