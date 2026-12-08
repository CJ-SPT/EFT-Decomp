// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000287")]
public class DynamicValues
{
    [Token(Token = "0x4001128")]
    [FieldOffset(Offset = "0x10")]
    private float _alphaMultiplier;

    [Token(Token = "0x4001129")]
    [FieldOffset(Offset = "0x14")]
    private float _sizeMultiplier;

    [Token(Token = "0x400112A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsNvEnabled__BackingField;

    [Token(Token = "0x170006BC")]
    public float AlphaMultiplier
    {
        [Token(Token = "0x6001104")]
        [Address(RVA = "0x4B5FD20", Offset = "0x4B5E720", VA = "0x184B5FD20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001104 token=0x6001104 RVA=0x4B5FD20"); }
    }

    [Token(Token = "0x170006BD")]
    public float SizeMultiplier
    {
        [Token(Token = "0x6001105")]
        [Address(RVA = "0x4B5FD40", Offset = "0x4B5E740", VA = "0x184B5FD40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001105 token=0x6001105 RVA=0x4B5FD40"); }
    }

    [Token(Token = "0x170006BE")]
    public bool IsNvEnabled
    {
        [Token(Token = "0x6001106")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001106 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsNvEnabled__BackingField;
        }
        [Token(Token = "0x6001107")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001107 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsNvEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x6001108")]
    [Address(RVA = "0x4B5FD60", Offset = "0x4B5E760", VA = "0x184B5FD60")]
    public void SetBlindnessProtectionFactor(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001108 token=0x6001108 RVA=0x4B5FD60");
    }

    [Token(Token = "0x6001109")]
    [Address(RVA = "0x1E40730", Offset = "0x1E3F130", VA = "0x181E40730")]
    public DynamicValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001109 token=0x6001109 RVA=0x1E40730");
    }
}
