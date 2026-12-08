// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.SsrStructure;

[Token(Token = "0x200015E")]
public class ScreenSpaceReflections : IScreenSpaceReflections, IFeature
{
    [Token(Token = "0x4000AAF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int SsrEnabledId;

    [Token(Token = "0x4000AB0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly ScreenSpaceReflectionsProfile Profile__BackingField;

    [Token(Token = "0x4000AB1")]
    [FieldOffset(Offset = "0x18")]
    private bool _isEnabled;

    [Token(Token = "0x4000AB2")]
    [FieldOffset(Offset = "0x1C")]
    private Quality _quality;

    [Token(Token = "0x4000AB3")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Quality> m_QualityChanged;

    [Token(Token = "0x4000AB4")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<bool> m_EnabledChanged;

    [Token(Token = "0x170003F0")]
    public ScreenSpaceReflectionsProfile Profile
    {
        [Token(Token = "0x6000969")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000969 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170003F1")]
    public bool IsEnabled
    {
        [Token(Token = "0x600096A")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600096A nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
        [Token(Token = "0x600096B")]
        [Address(RVA = "0x4AEF610", Offset = "0x4AEE010", VA = "0x184AEF610", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600096B token=0x600096B RVA=0x4AEF610"); }
    }

    [Token(Token = "0x170003F2")]
    public Quality Quality
    {
        [Token(Token = "0x600096C")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600096C nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._quality;
        }
        [Token(Token = "0x600096D")]
        [Address(RVA = "0x4AEF710", Offset = "0x4AEE110", VA = "0x184AEF710", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600096D token=0x600096D RVA=0x4AEF710"); }
    }

    [Token(Token = "0x1400000E")]
    public event Action<Quality> QualityChanged
    {
        [Token(Token = "0x600096E")]
        [Address(RVA = "0x4AEF740", Offset = "0x4AEE140", VA = "0x184AEF740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600096E token=0x600096E RVA=0x4AEF740"); }
        [Token(Token = "0x600096F")]
        [Address(RVA = "0x4AEF850", Offset = "0x4AEE250", VA = "0x184AEF850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600096F token=0x600096F RVA=0x4AEF850"); }
    }

    [Token(Token = "0x1400000F")]
    public event Action<bool> EnabledChanged
    {
        [Token(Token = "0x6000970")]
        [Address(RVA = "0x4AEF960", Offset = "0x4AEE360", VA = "0x184AEF960")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000970 token=0x6000970 RVA=0x4AEF960"); }
        [Token(Token = "0x6000971")]
        [Address(RVA = "0x4AEFA70", Offset = "0x4AEE470", VA = "0x184AEFA70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000971 token=0x6000971 RVA=0x4AEFA70"); }
    }

    [Token(Token = "0x6000972")]
    [Address(RVA = "0x4AEFB80", Offset = "0x4AEE580", VA = "0x184AEFB80")]
    public ScreenSpaceReflections(ScreenSpaceReflectionsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000972 token=0x6000972 RVA=0x4AEFB80");
    }

    [Token(Token = "0x6000973")]
    [Address(RVA = "0x4AEFCD0", Offset = "0x4AEE6D0", VA = "0x184AEFCD0", Slot = "12")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000973 token=0x6000973 RVA=0x4AEFCD0");
    }

    [Token(Token = "0x6000974")]
    [Address(RVA = "0x4AEFE20", Offset = "0x4AEE820", VA = "0x184AEFE20", Slot = "8")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000974 token=0x6000974 RVA=0x4AEFE20");
    }

    [Token(Token = "0x6000975")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000975 token=0x6000975 RVA=0x6C2000");
    }

    [Token(Token = "0x6000976")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000976 token=0x6000976 RVA=0x6C2000");
    }

    [Token(Token = "0x6000977")]
    [Address(RVA = "0x4AEFE90", Offset = "0x4AEE890", VA = "0x184AEFE90")]
    static ScreenSpaceReflections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000977 token=0x6000977 RVA=0x4AEFE90");
    }
}
