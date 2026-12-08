// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000969")]
public class PreviewPivot : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200096A")]
    public class IconSettings
    {
        [Token(Token = "0x4003786")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 position;

        [Token(Token = "0x4003787")]
        [FieldOffset(Offset = "0x1C")]
        public bool hasOffset;

        [Token(Token = "0x4003788")]
        [FieldOffset(Offset = "0x20")]
        public Quaternion rotation;

        [Token(Token = "0x4003789")]
        [FieldOffset(Offset = "0x30")]
        public float boundsScale;

        [Token(Token = "0x400378A")]
        [FieldOffset(Offset = "0x34")]
        public float perspective;

        [Token(Token = "0x400378B")]
        [FieldOffset(Offset = "0x38")]
        public bool orthographic;

        [Token(Token = "0x400378C")]
        [FieldOffset(Offset = "0x3C")]
        public float orthographicSize;

        [Token(Token = "0x400378D")]
        [FieldOffset(Offset = "0x40")]
        public Sprite overrideIcon;

        [Token(Token = "0x600443C")]
        [Address(RVA = "0x1D853C0", Offset = "0x1D83DC0", VA = "0x181D853C0")]
        public void Apply(IconSettings newSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443C token=0x600443C RVA=0x1D853C0");
        }

        [Token(Token = "0x600443D")]
        [Address(RVA = "0x1D85410", Offset = "0x1D83E10", VA = "0x181D85410")]
        public IconSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443D token=0x600443D RVA=0x1D85410");
        }
    }

    [Token(Token = "0x4003781")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 pivotPosition;

    [Token(Token = "0x4003782")]
    [FieldOffset(Offset = "0x2C")]
    public Quaternion pivotRotation;

    [Token(Token = "0x4003783")]
    [FieldOffset(Offset = "0x3C")]
    public Vector3 scale;

    [Token(Token = "0x4003784")]
    [FieldOffset(Offset = "0x48")]
    public Vector3 SpawnPosition;

    [Token(Token = "0x4003785")]
    [FieldOffset(Offset = "0x58")]
    public IconSettings Icon;

    [Token(Token = "0x600443A")]
    [Address(RVA = "0x1D851B0", Offset = "0x1D83BB0", VA = "0x181D851B0")]
    public void AutoAdjustPivot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443A token=0x600443A RVA=0x1D851B0");
    }

    [Token(Token = "0x600443B")]
    [Address(RVA = "0x1D851F0", Offset = "0x1D83BF0", VA = "0x181D851F0")]
    public PreviewPivot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600443B token=0x600443B RVA=0x1D851F0");
    }
}
