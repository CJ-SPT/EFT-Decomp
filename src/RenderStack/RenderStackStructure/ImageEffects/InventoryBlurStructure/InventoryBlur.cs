// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ImageEffects.InventoryBlurStructure;

[Token(Token = "0x200006D")]
public class InventoryBlur : IImageEffect
{
    [Token(Token = "0x400033E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BlurTexId;

    [Token(Token = "0x400033F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ValueId;

    [Token(Token = "0x4000340")]
    [FieldOffset(Offset = "0x10")]
    private readonly InventoryBlurProfile _profile;

    [Token(Token = "0x4000341")]
    [FieldOffset(Offset = "0x18")]
    private float _value;

    [Token(Token = "0x4000342")]
    [FieldOffset(Offset = "0x1C")]
    private float _time;

    [Token(Token = "0x4000343")]
    [FieldOffset(Offset = "0x20")]
    private bool _enabling;

    [Token(Token = "0x4000344")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700012C")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002CA")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002CA nativeRVA=0x6C3770.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002CB")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002CB nativeRVA=0x6C3780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60002CC")]
    [Address(RVA = "0x4A18870", Offset = "0x4A17270", VA = "0x184A18870")]
    public InventoryBlur(InventoryBlurProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CC token=0x60002CC RVA=0x4A18870");
    }

    [Token(Token = "0x60002CD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CD token=0x60002CD RVA=0x6C2000");
    }

    [Token(Token = "0x60002CE")]
    [Address(RVA = "0x4A188F0", Offset = "0x4A172F0", VA = "0x184A188F0")]
    public void Enable(float time = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CE token=0x60002CE RVA=0x4A188F0");
    }

    [Token(Token = "0x60002CF")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CF token=0x60002CF RVA=0x174B3B0");
    }

    [Token(Token = "0x60002D0")]
    [Address(RVA = "0x4A18900", Offset = "0x4A17300", VA = "0x184A18900", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D0 token=0x60002D0 RVA=0x4A18900");
    }

    [Token(Token = "0x60002D1")]
    [Address(RVA = "0x4A18A20", Offset = "0x4A17420", VA = "0x184A18A20")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D1 token=0x60002D1 RVA=0x4A18A20");
    }

    [Token(Token = "0x60002D2")]
    [Address(RVA = "0x4A18B30", Offset = "0x4A17530", VA = "0x184A18B30")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D2 token=0x60002D2 RVA=0x4A18B30");
    }

    [Token(Token = "0x60002D3")]
    [Address(RVA = "0x4A19480", Offset = "0x4A17E80", VA = "0x184A19480")]
    static InventoryBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D3 token=0x60002D3 RVA=0x4A19480");
    }
}
