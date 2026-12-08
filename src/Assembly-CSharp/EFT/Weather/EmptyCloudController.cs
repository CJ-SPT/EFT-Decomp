// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using UnityEngine.Rendering;

namespace EFT.Weather;

[Token(Token = "0x200274D")]
public class EmptyCloudController : ICloudController
{
    [Token(Token = "0x400DBC5")]
    [FieldOffset(Offset = "0x10")]
    private readonly IClouds _feature;

    [Token(Token = "0x400DBC6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private CloudLayer Settings__BackingField;

    [Token(Token = "0x17002378")]
    public CloudLayer Settings
    {
        [Token(Token = "0x600F549")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F549 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
        [Token(Token = "0x600F54A")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54A token=0x600F54A RVA=0x759C30"); }
    }

    [Token(Token = "0x600F54B")]
    [Address(RVA = "0xE16BA0", Offset = "0xE155A0", VA = "0x180E16BA0")]
    public EmptyCloudController(CloudLayer layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54B token=0x600F54B RVA=0xE16BA0");
    }

    [Token(Token = "0x600F54C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54C token=0x600F54C RVA=0x6C2000");
    }

    [Token(Token = "0x600F54D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54D token=0x600F54D RVA=0x6C2000");
    }

    [Token(Token = "0x600F54E")]
    [Address(RVA = "0xE16CA0", Offset = "0xE156A0", VA = "0x180E16CA0", Slot = "6")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54E token=0x600F54E RVA=0xE16CA0");
    }

    [Token(Token = "0x600F54F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateAmbient(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F54F token=0x600F54F RVA=0x6C2000");
    }
}
