// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.UnditheringStructure;

[Token(Token = "0x200012A")]
public class Undithering : IFeature
{
    [Token(Token = "0x400094D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly UnditheringProfile Profile__BackingField;

    [Token(Token = "0x1700036B")]
    public UnditheringProfile Profile
    {
        [Token(Token = "0x6000815")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000815 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x6000816")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public Undithering(UnditheringProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000816 token=0x6000816 RVA=0x700780");
    }

    [Token(Token = "0x6000817")]
    [Address(RVA = "0x4ADCDC0", Offset = "0x4ADB7C0", VA = "0x184ADCDC0", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000817 token=0x6000817 RVA=0x4ADCDC0");
    }

    [Token(Token = "0x6000818")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000818 token=0x6000818 RVA=0x6C2000");
    }

    [Token(Token = "0x6000819")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000819 token=0x6000819 RVA=0x6C2000");
    }

    [Token(Token = "0x600081A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081A token=0x600081A RVA=0x6C2000");
    }

    [Token(Token = "0x600081B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081B token=0x600081B RVA=0x6C2000");
    }
}
