// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B89")]
public sealed class ShellExtractionData : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001B8A")]
    public struct ExtractionSettings
    {
        [Token(Token = "0x400A02F")]
        [FieldOffset(Offset = "0x0")]
        public Vector2 ShellsForceXRange;

        [Token(Token = "0x400A030")]
        [FieldOffset(Offset = "0x8")]
        public Vector2 ShellsForceYRange;

        [Token(Token = "0x400A031")]
        [FieldOffset(Offset = "0x10")]
        public Vector2 ShellsForceZRange;

        [Token(Token = "0x400A032")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 ShellsRotationRangeX;

        [Token(Token = "0x400A033")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 ShellsRotationRangeY;

        [Token(Token = "0x400A034")]
        [FieldOffset(Offset = "0x28")]
        public Vector2 ShellsRotationRangeZ;

        [Token(Token = "0x400A035")]
        [FieldOffset(Offset = "0x30")]
        public float ShellForceMultiplier;

        [Token(Token = "0x600B44C")]
        [Address(RVA = "0x861630", Offset = "0x860030", VA = "0x180861630")]
        public Vector3 GetRandomForce()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44C token=0x600B44C RVA=0x861630");
        }

        [Token(Token = "0x600B44D")]
        [Address(RVA = "0x8616B0", Offset = "0x8600B0", VA = "0x1808616B0")]
        public Vector3 GetRandomRotation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44D token=0x600B44D RVA=0x8616B0");
        }
    }

    [Token(Token = "0x400A02B")]
    [FieldOffset(Offset = "0x20")]
    public ExtractionSettings ShotSettings;

    [Token(Token = "0x400A02C")]
    [FieldOffset(Offset = "0x54")]
    public ExtractionSettings MisfireSettings;

    [Token(Token = "0x400A02D")]
    [FieldOffset(Offset = "0x88")]
    public ExtractionSettings JamSettings;

    [Token(Token = "0x400A02E")]
    [FieldOffset(Offset = "0xBC")]
    public ExtractionSettings PatronExtractionSettings;

    [Token(Token = "0x600B43F")]
    [Address(RVA = "0x8611B0", Offset = "0x85FBB0", VA = "0x1808611B0")]
    public Vector3 GetMisfireRotationVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B43F token=0x600B43F RVA=0x8611B0");
    }

    [Token(Token = "0x600B440")]
    [Address(RVA = "0x861230", Offset = "0x85FC30", VA = "0x180861230")]
    public Vector3 GetMisfireAdditionalForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B440 token=0x600B440 RVA=0x861230");
    }

    [Token(Token = "0x600B441")]
    [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
    public float GetMisfireShellForceMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B441 token=0x600B441 RVA=0x8612B0");
    }

    [Token(Token = "0x600B442")]
    [Address(RVA = "0x8612C0", Offset = "0x85FCC0", VA = "0x1808612C0")]
    public Vector3 GetShotRotationVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B442 token=0x600B442 RVA=0x8612C0");
    }

    [Token(Token = "0x600B443")]
    [Address(RVA = "0x861340", Offset = "0x85FD40", VA = "0x180861340")]
    public Vector3 GetShotAdditionalForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B443 token=0x600B443 RVA=0x861340");
    }

    [Token(Token = "0x600B444")]
    [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
    public float GetShotShellForceMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B444 token=0x600B444 RVA=0x8613C0");
    }

    [Token(Token = "0x600B445")]
    [Address(RVA = "0x8613D0", Offset = "0x85FDD0", VA = "0x1808613D0")]
    public Vector3 GetJamRotationVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B445 token=0x600B445 RVA=0x8613D0");
    }

    [Token(Token = "0x600B446")]
    [Address(RVA = "0x861460", Offset = "0x85FE60", VA = "0x180861460")]
    public Vector3 GetJamAdditionalForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B446 token=0x600B446 RVA=0x861460");
    }

    [Token(Token = "0x600B447")]
    [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0")]
    public float GetJamShellForceMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B447 token=0x600B447 RVA=0x8614F0");
    }

    [Token(Token = "0x600B448")]
    [Address(RVA = "0x861500", Offset = "0x85FF00", VA = "0x180861500")]
    public Vector3 PatronExtractionVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B448 token=0x600B448 RVA=0x861500");
    }

    [Token(Token = "0x600B449")]
    [Address(RVA = "0x861590", Offset = "0x85FF90", VA = "0x180861590")]
    public Vector3 PatronExtractionAdditionalForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B449 token=0x600B449 RVA=0x861590");
    }

    [Token(Token = "0x600B44A")]
    [Address(RVA = "0x861620", Offset = "0x860020", VA = "0x180861620")]
    public float PatronExtractionForceMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44A token=0x600B44A RVA=0x861620");
    }

    [Token(Token = "0x600B44B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ShellExtractionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44B token=0x600B44B RVA=0x6C3700");
    }
}
