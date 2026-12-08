// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Data;

[Serializable]
[Token(Token = "0x20003A3")]
public class QualitySettings<TData, TQuality> : ISerializationCallbackReceiver
    where TData : class, new()
    where TQuality : struct, Enum
{
    [Serializable]
    [Token(Token = "0x20003A4")]
    private class Container
    {
        [Token(Token = "0x4001882")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private TQuality _quality;

        [Token(Token = "0x4001883")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private TData _data;

        [Token(Token = "0x17000912")]
        public TData Data
        {
            [Token(Token = "0x600188A")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188A token=0x600188A RVA=unavailable"); }
        }

        [Token(Token = "0x600188B")]
        public Container(TQuality quality)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188B token=0x600188B RVA=unavailable");
        }

        [Token(Token = "0x600188C")]
        public bool Matches(TQuality quality)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188C token=0x600188C RVA=unavailable");
        }
    }

    [Token(Token = "0x4001880")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TQuality _default;

    [Token(Token = "0x4001881")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Container[] _containers;

    [Token(Token = "0x17000911")]
    public TQuality Default
    {
        [Token(Token = "0x6001884")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001884 token=0x6001884 RVA=unavailable"); }
    }

    [Token(Token = "0x6001885")]
    public TData Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001885 token=0x6001885 RVA=unavailable");
    }

    [Token(Token = "0x6001886")]
    public TData Get(TQuality key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001886 token=0x6001886 RVA=unavailable");
    }

    [Token(Token = "0x6001887")]
    public void OnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001887 token=0x6001887 RVA=unavailable");
    }

    [Token(Token = "0x6001888")]
    public void OnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001888 token=0x6001888 RVA=unavailable");
    }

    [Token(Token = "0x6001889")]
    public QualitySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001889 token=0x6001889 RVA=unavailable");
    }
}
