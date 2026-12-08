// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003535")]
public class CommonTransportee : MonoBehaviour, MovingPlatform.IPlatformTransportee
{
    [Token(Token = "0x4011040")]
    [FieldOffset(Offset = "0x20")]
    private Transform _parentTransform;

    [Token(Token = "0x4011041")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MovingPlatform Platform__BackingField;

    [Token(Token = "0x17003531")]
    public MovingPlatform Platform
    {
        [Token(Token = "0x6014613")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014613 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Platform__BackingField;
        }
        [Token(Token = "0x6014614")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014614 token=0x6014614 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003532")]
    public Transform ParentTransform
    {
        [Token(Token = "0x6014615")]
        [Address(RVA = "0x136DA30", Offset = "0x136C430", VA = "0x18136DA30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014615 token=0x6014615 RVA=0x136DA30"); }
        [Token(Token = "0x6014616")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014616 token=0x6014616 RVA=0x710A20"); }
    }

    [Token(Token = "0x6014617")]
    [Address(RVA = "0x136DB20", Offset = "0x136C520", VA = "0x18136DB20", Slot = "4")]
    public void Board(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014617 token=0x6014617 RVA=0x136DB20");
    }

    [Token(Token = "0x6014618")]
    [Address(RVA = "0x136DBC0", Offset = "0x136C5C0", VA = "0x18136DBC0", Slot = "5")]
    public void GetOff(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014618 token=0x6014618 RVA=0x136DBC0");
    }

    [Token(Token = "0x6014619")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CommonTransportee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014619 token=0x6014619 RVA=0x6C3700");
    }
}
