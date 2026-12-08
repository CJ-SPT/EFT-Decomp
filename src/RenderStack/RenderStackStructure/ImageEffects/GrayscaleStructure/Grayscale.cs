// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ImageEffects.GrayscaleStructure;

[Token(Token = "0x2000078")]
public class Grayscale : IImageEffect
{
    [Token(Token = "0x4000389")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int EffectAmountId;

    [Token(Token = "0x400038A")]
    [FieldOffset(Offset = "0x10")]
    private readonly GrayscaleProfile _profile;

    [Token(Token = "0x400038B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000150")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000318")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000318 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000319")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000319 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x600031A")]
    [Address(RVA = "0x4A1B040", Offset = "0x4A19A40", VA = "0x184A1B040")]
    public Grayscale(GrayscaleProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031A token=0x600031A RVA=0x4A1B040");
    }

    [Token(Token = "0x600031B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031B token=0x600031B RVA=0x6C2000");
    }

    [Token(Token = "0x600031C")]
    [Address(RVA = "0x4A1B0B0", Offset = "0x4A19AB0", VA = "0x184A1B0B0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031C token=0x600031C RVA=0x4A1B0B0");
    }

    [Token(Token = "0x600031D")]
    [Address(RVA = "0x4A1B2E0", Offset = "0x4A19CE0", VA = "0x184A1B2E0")]
    static Grayscale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031D token=0x600031D RVA=0x4A1B2E0");
    }
}
