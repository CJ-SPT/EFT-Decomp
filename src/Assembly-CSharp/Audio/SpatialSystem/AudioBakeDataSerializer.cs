// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001137")]
public class AudioBakeDataSerializer
{
    [Token(Token = "0x2001138")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4006984")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<Exception> onError;

        [Token(Token = "0x6007165")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007165 token=0x6007165 RVA=0x6C2000");
        }

        [Token(Token = "0x6007166")]
        [Address(RVA = "0x21D18A0", Offset = "0x21D02A0", VA = "0x1821D18A0")]
        internal void _003CReadAndWriteToDataContainerAsync_003Eb__0(Exception ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007166 token=0x6007166 RVA=0x21D18A0");
        }
    }

    [Token(Token = "0x4006982")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly AudioBakeDataWriter _bakeDataWriter;

    [Token(Token = "0x4006983")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioBakeDataReader _bakeDataReader;

    [Token(Token = "0x6007162")]
    [Address(RVA = "0x21D1510", Offset = "0x21CFF10", VA = "0x1821D1510")]
    public AudioBakeDataSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007162 token=0x6007162 RVA=0x21D1510");
    }

    [Token(Token = "0x6007163")]
    [Address(RVA = "0x21D1630", Offset = "0x21D0030", VA = "0x1821D1630")]
    public void Write(SerializableAudioRoutesBakeData bakeDataSo, string pathToSave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007163 token=0x6007163 RVA=0x21D1630");
    }

    [Token(Token = "0x6007164")]
    [Address(RVA = "0x21D1650", Offset = "0x21D0050", VA = "0x1821D1650")]
    public Coroutine ReadAndWriteToDataContainerAsync(
        MonoBehaviour runner,
        string bakeDataPath,
        SpatialAudioDataContainer dataContainer,
        CancellationToken cancellationToken,
        [Optional] Action onDone,
        [Optional] Action<Exception> onError
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007164 token=0x6007164 RVA=0x21D1650");
    }
}
