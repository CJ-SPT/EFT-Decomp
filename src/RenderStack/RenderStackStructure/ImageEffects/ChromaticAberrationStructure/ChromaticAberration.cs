// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000BA")]
public class ChromaticAberration : IImageEffect
{
    [Token(Token = "0x20000BB")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40005D9")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ChromaticAberrationSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40005D4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ShiftId;

    [Token(Token = "0x40005D5")]
    [FieldOffset(Offset = "0x10")]
    private readonly ChromaticAberrationProfile _profile;

    [Token(Token = "0x40005D6")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40005D7")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ChromaticAberrationSettings> _value;

    [Token(Token = "0x40005D8")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Aniso__BackingField;

    [Token(Token = "0x17000232")]
    public VolumeValue<ChromaticAberrationSettings> VolumeValue
    {
        [Token(Token = "0x6000513")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000513 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000233")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000514")]
        [Address(RVA = "0x4AA6C20", Offset = "0x4AA5620", VA = "0x184AA6C20", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000514 token=0x6000514 RVA=0x4AA6C20"); }
        [Token(Token = "0x6000515")]
        [Address(RVA = "0x4AA6C70", Offset = "0x4AA5670", VA = "0x184AA6C70", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000515 token=0x6000515 RVA=0x4AA6C70"); }
    }

    [Token(Token = "0x17000234")]
    public int Aniso
    {
        [Token(Token = "0x6000516")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000516 nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Aniso__BackingField;
        }
        [Token(Token = "0x6000517")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000517 nativeRVA=0x75EBA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Aniso__BackingField = value;
        }
    }

    [Token(Token = "0x17000235")]
    public float Shift
    {
        [Token(Token = "0x6000518")]
        [Address(RVA = "0x4AA6CF0", Offset = "0x4AA56F0", VA = "0x184AA6CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000518 token=0x6000518 RVA=0x4AA6CF0"); }
        [Token(Token = "0x6000519")]
        [Address(RVA = "0x4AA6D40", Offset = "0x4AA5740", VA = "0x184AA6D40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000519 token=0x6000519 RVA=0x4AA6D40"); }
    }

    [Token(Token = "0x600051A")]
    [Address(RVA = "0x4AA6DC0", Offset = "0x4AA57C0", VA = "0x184AA6DC0")]
    public ChromaticAberration(ImageEffectContext context, ChromaticAberrationProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051A token=0x600051A RVA=0x4AA6DC0");
    }

    [Token(Token = "0x600051B")]
    [Address(RVA = "0x4AA7290", Offset = "0x4AA5C90", VA = "0x184AA7290", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051B token=0x600051B RVA=0x4AA7290");
    }

    [Token(Token = "0x600051C")]
    [Address(RVA = "0x4AA73C0", Offset = "0x4AA5DC0", VA = "0x184AA73C0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051C token=0x600051C RVA=0x4AA73C0");
    }

    [Token(Token = "0x600051D")]
    [Address(RVA = "0x4AA75E0", Offset = "0x4AA5FE0", VA = "0x184AA75E0")]
    static ChromaticAberration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051D token=0x600051D RVA=0x4AA75E0");
    }
}
