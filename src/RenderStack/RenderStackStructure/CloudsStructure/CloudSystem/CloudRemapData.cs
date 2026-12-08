// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x2000359")]
[CreateAssetMenu(menuName = "Settings/Clouds/Create Cloud Remap Data", fileName = "CloudRemapData", order = 99)]
public class CloudRemapData : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200035A")]
    private struct Opacity
    {
        [Token(Token = "0x4001662")]
        [FieldOffset(Offset = "0x0")]
        public AnimationCurve R;

        [Token(Token = "0x4001663")]
        [FieldOffset(Offset = "0x8")]
        public AnimationCurve G;

        [Token(Token = "0x4001664")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve B;

        [Token(Token = "0x4001665")]
        [FieldOffset(Offset = "0x18")]
        public AnimationCurve A;
    }

    [Token(Token = "0x4001661")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Opacity Layer1;

    [Token(Token = "0x600168F")]
    [Address(RVA = "0xC087F0", Offset = "0xC071F0", VA = "0x180C087F0")]
    public CloudRemapRecord RemapCloudValue(float normalizedCloudiness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168F token=0x600168F RVA=0xC087F0");
    }

    [Token(Token = "0x6001690")]
    [Address(RVA = "0xC08A20", Offset = "0xC07420", VA = "0x180C08A20")]
    public void SetRemapCloudValue(float time, CloudRemapRecord record)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001690 token=0x6001690 RVA=0xC08A20");
    }

    [Token(Token = "0x6001691")]
    [Address(RVA = "0xC08C20", Offset = "0xC07620", VA = "0x180C08C20")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001691 token=0x6001691 RVA=0xC08C20");
    }

    [Token(Token = "0x6001692")]
    [Address(RVA = "0xC08E70", Offset = "0xC07870", VA = "0x180C08E70")]
    [ContextMenu("Make Reset")]
    private void MakeReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001692 token=0x6001692 RVA=0xC08E70");
    }

    [Token(Token = "0x6001693")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CloudRemapData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001693 token=0x6001693 RVA=0x9624C0");
    }
}
