// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x2000A54")]
public class AutoexposureController : IAutoexposure
{
    [Token(Token = "0x4003D04")]
    [FieldOffset(Offset = "0x10")]
    private readonly CameraType _fpsCameraType;

    [Token(Token = "0x4003D05")]
    [FieldOffset(Offset = "0x18")]
    private Autoexposure _effect;

    [Token(Token = "0x4003D06")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float ExposureSpeed__BackingField;

    [Token(Token = "0x4003D07")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float ExposureMiddleGrey__BackingField;

    [Token(Token = "0x17000B6D")]
    public float ExposureSpeed
    {
        [Token(Token = "0x600492A")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600492A nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExposureSpeed__BackingField;
        }
        [Token(Token = "0x600492B")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600492B nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExposureSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17000B6E")]
    public float ExposureMiddleGrey
    {
        [Token(Token = "0x600492C")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600492C nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExposureMiddleGrey__BackingField;
        }
        [Token(Token = "0x600492D")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600492D nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExposureMiddleGrey__BackingField = value;
        }
    }

    [Token(Token = "0x600492E")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AutoexposureController(CameraType fpsCameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600492E token=0x600492E RVA=0x700780");
    }

    [Token(Token = "0x600492F")]
    [Address(RVA = "0x1DD5AE0", Offset = "0x1DD44E0", VA = "0x181DD5AE0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600492F token=0x600492F RVA=0x1DD5AE0");
    }

    [Token(Token = "0x6004930")]
    [Address(RVA = "0x1DD5B70", Offset = "0x1DD4570", VA = "0x181DD5B70")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004930 token=0x6004930 RVA=0x1DD5B70");
    }
}
