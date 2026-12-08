// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.EyeBurnStructure;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.EyeBurnStructure;

[Token(Token = "0x2000095")]
public class EyeBurn : IImageEffect
{
    [Token(Token = "0x400046F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int EyeBurnTexId;

    [Token(Token = "0x4000470")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int RotationId;

    [Token(Token = "0x4000471")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int CoefId;

    [Token(Token = "0x4000472")]
    [FieldOffset(Offset = "0x10")]
    private readonly ImageEffectContext _context;

    [Token(Token = "0x4000473")]
    [FieldOffset(Offset = "0x18")]
    private readonly EyeBurnProfile _profile;

    [Token(Token = "0x4000474")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<EyeBurnSpot> _flashes;

    [Token(Token = "0x4000475")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _eyeBurnRT;

    [Token(Token = "0x4000476")]
    [FieldOffset(Offset = "0x30")]
    private int _currentTexture;

    [Token(Token = "0x4000477")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000478")]
    [FieldOffset(Offset = "0x35")]
    [CompilerGenerated]
    private bool IsPaused__BackingField;

    [Token(Token = "0x170001AD")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003DD")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003DD nativeRVA=0xA1E640.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60003DE")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003DE nativeRVA=0xA1E650.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170001AE")]
    public bool IsPaused
    {
        [Token(Token = "0x60003DF")]
        [Address(RVA = "0x1D71E00", Offset = "0x1D70800", VA = "0x181D71E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003DF nativeRVA=0x1D71E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsPaused__BackingField;
        }
        [Token(Token = "0x60003E0")]
        [Address(RVA = "0x1D71E10", Offset = "0x1D70810", VA = "0x181D71E10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003E0 nativeRVA=0x1D71E10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsPaused__BackingField = value;
        }
    }

    [Token(Token = "0x60003E1")]
    [Address(RVA = "0x4A24890", Offset = "0x4A23290", VA = "0x184A24890")]
    public EyeBurn(EyeBurnProfile profile, ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E1 token=0x60003E1 RVA=0x4A24890");
    }

    [Token(Token = "0x60003E2")]
    [Address(RVA = "0x4A24A30", Offset = "0x4A23430", VA = "0x184A24A30", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E2 token=0x60003E2 RVA=0x4A24A30");
    }

    [Token(Token = "0x60003E3")]
    [Address(RVA = "0x4A24D00", Offset = "0x4A23700", VA = "0x184A24D00", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E3 token=0x60003E3 RVA=0x4A24D00");
    }

    [Token(Token = "0x60003E4")]
    [Address(RVA = "0x4A24D60", Offset = "0x4A23760", VA = "0x184A24D60")]
    public void Burn(Vector3 posWs, float strength, Vector2 deltaRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E4 token=0x60003E4 RVA=0x4A24D60");
    }

    [Token(Token = "0x60003E5")]
    [Address(RVA = "0x4A25090", Offset = "0x4A23A90", VA = "0x184A25090")]
    public void BurnMainSpot(Vector3 posWs, float strength, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E5 token=0x60003E5 RVA=0x4A25090");
    }

    [Token(Token = "0x60003E6")]
    [Address(RVA = "0x4A25380", Offset = "0x4A23D80", VA = "0x184A25380")]
    public void BurnMainSpotAtViewport(Vector2 viewportUv, float strength, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E6 token=0x60003E6 RVA=0x4A25380");
    }

    [Token(Token = "0x60003E7")]
    [Address(RVA = "0x4A254E0", Offset = "0x4A23EE0", VA = "0x184A254E0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E7 token=0x60003E7 RVA=0x4A254E0");
    }

    [Token(Token = "0x60003E8")]
    [Address(RVA = "0x4A25780", Offset = "0x4A24180", VA = "0x184A25780")]
    private void RenderFlashes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E8 token=0x60003E8 RVA=0x4A25780");
    }

    [Token(Token = "0x60003E9")]
    [Address(RVA = "0x4A25CE0", Offset = "0x4A246E0", VA = "0x184A25CE0")]
    private static void Draw(Vector3 position, Vector3 scale, float rotation, Material material, float coef, float scaleCoef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003E9 token=0x60003E9 RVA=0x4A25CE0");
    }

    [Token(Token = "0x60003EA")]
    [Address(RVA = "0x4A25FC0", Offset = "0x4A249C0", VA = "0x184A25FC0")]
    private void AddEyeBurn(Vector3 screenPosition, Vector3 scale, float eyeBurnTime, out Vector3 initBurnPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EA token=0x60003EA RVA=0x4A25FC0");
    }

    [Token(Token = "0x60003EB")]
    [Address(RVA = "0x4A262B0", Offset = "0x4A24CB0", VA = "0x184A262B0")]
    private void AddTrailEyeBurn(Vector3 direction, Vector3 scale, float eyeBurnTime, Vector3 initBurnPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EB token=0x60003EB RVA=0x4A262B0");
    }

    [Token(Token = "0x60003EC")]
    [Address(RVA = "0x4A268B0", Offset = "0x4A252B0", VA = "0x184A268B0")]
    private static bool IsScreenPositionCorrect(Vector3 screenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EC token=0x60003EC RVA=0x4A268B0");
    }

    [Token(Token = "0x60003ED")]
    [Address(RVA = "0x4A268F0", Offset = "0x4A252F0", VA = "0x184A268F0")]
    private static Vector3 ScreenPositionToUV(Vector3 screenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003ED token=0x60003ED RVA=0x4A268F0");
    }

    [Token(Token = "0x60003EE")]
    [Address(RVA = "0x4A26930", Offset = "0x4A25330", VA = "0x184A26930")]
    private void RecreateEyeBurnRt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EE token=0x60003EE RVA=0x4A26930");
    }

    [Token(Token = "0x60003EF")]
    [Address(RVA = "0x4A26B50", Offset = "0x4A25550", VA = "0x184A26B50")]
    static EyeBurn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EF token=0x60003EF RVA=0x4A26B50");
    }
}
