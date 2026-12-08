// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002252")]
[CreateAssetMenu(menuName = "Settings/Clouds/Create Cloud Remap Data", fileName = "CloudRemapData", order = 99)]
public class CloudRemapData : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2002253")]
    private struct Opacity
    {
        [Token(Token = "0x400C5BB")]
        [FieldOffset(Offset = "0x0")]
        public AnimationCurve R;

        [Token(Token = "0x400C5BC")]
        [FieldOffset(Offset = "0x8")]
        public AnimationCurve G;

        [Token(Token = "0x400C5BD")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve B;

        [Token(Token = "0x400C5BE")]
        [FieldOffset(Offset = "0x18")]
        public AnimationCurve A;
    }

    [Token(Token = "0x400C5BA")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Opacity Layer1;

    [Token(Token = "0x600DCC4")]
    [Address(RVA = "0xC087F0", Offset = "0xC071F0", VA = "0x180C087F0")]
    public CloudRemapRecord RemapCloudValue(float normalizedCloudiness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC4 token=0x600DCC4 RVA=0xC087F0");
    }

    [Token(Token = "0x600DCC5")]
    [Address(RVA = "0xC08A20", Offset = "0xC07420", VA = "0x180C08A20")]
    public void SetRemapCloudValue(float time, CloudRemapRecord record)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC5 token=0x600DCC5 RVA=0xC08A20");
    }

    [Token(Token = "0x600DCC6")]
    [Address(RVA = "0xC08C20", Offset = "0xC07620", VA = "0x180C08C20")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC6 token=0x600DCC6 RVA=0xC08C20");
    }

    [Token(Token = "0x600DCC7")]
    [Address(RVA = "0xC08E70", Offset = "0xC07870", VA = "0x180C08E70")]
    [ContextMenu("Make Reset")]
    private void MakeReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC7 token=0x600DCC7 RVA=0xC08E70");
    }

    [Token(Token = "0x600DCC8")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CloudRemapData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCC8 token=0x600DCC8 RVA=0x9624C0");
    }
}
