// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200250F")]
public class HideoutProductionEnvironmentReaction : SerializedMonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2002510")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D105")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D106")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__14_0;

        [Token(Token = "0x600E8F6")]
        [Address(RVA = "0xD03890", Offset = "0xD02290", VA = "0x180D03890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F6 token=0x600E8F6 RVA=0xD03890");
        }

        [Token(Token = "0x600E8F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F7 token=0x600E8F7 RVA=0x6C2000");
        }

        [Token(Token = "0x600E8F8")]
        [Address(RVA = "0xD03930", Offset = "0xD02330", VA = "0x180D03930")]
        internal bool _003COnProduceStatusChanged_003Eb__14_0(ItemsProducerBase p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F8 token=0x600E8F8 RVA=0xD03930");
        }
    }

    [Token(Token = "0x400D0FA")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private EAreaType _areaType;

    [Token(Token = "0x400D0FB")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private HideoutArea _hideoutArea;

    [Token(Token = "0x400D0FC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AreaLevelAudio _audio;

    [Token(Token = "0x400D0FD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ILightSwitcher[] _lights;

    [Token(Token = "0x400D0FE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject[] _objects;

    [Token(Token = "0x400D0FF")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AudioClip[] _audioClipsOnEnable;

    [Token(Token = "0x400D100")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AudioClip[] _audioClipsOnDisable;

    [Token(Token = "0x400D101")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400D102")]
    [FieldOffset(Offset = "0xA0")]
    private AreaData _areaData;

    [Token(Token = "0x400D103")]
    [FieldOffset(Offset = "0xA8")]
    private List<ItemsProducerBase> _itemsProducers;

    [Token(Token = "0x400D104")]
    [FieldOffset(Offset = "0xB0")]
    private bool _isEnabled;

    [Token(Token = "0x600E8EB")]
    [Address(RVA = "0xD02520", Offset = "0xD00F20", VA = "0x180D02520")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8EB token=0x600E8EB RVA=0xD02520");
    }

    [Token(Token = "0x600E8EC")]
    [Address(RVA = "0xD02D00", Offset = "0xD01700", VA = "0x180D02D00")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8EC token=0x600E8EC RVA=0xD02D00");
    }

    [Token(Token = "0x600E8ED")]
    [Address(RVA = "0xD030D0", Offset = "0xD01AD0", VA = "0x180D030D0")]
    private void OnLightLevelChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8ED token=0x600E8ED RVA=0xD030D0");
    }

    [Token(Token = "0x600E8EE")]
    [Address(RVA = "0xD030E0", Offset = "0xD01AE0", VA = "0x180D030E0")]
    private void OnProduceStatusChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8EE token=0x600E8EE RVA=0xD030E0");
    }

    [Token(Token = "0x600E8EF")]
    [Address(RVA = "0xD03270", Offset = "0xD01C70", VA = "0x180D03270")]
    private void EnableReactions(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8EF token=0x600E8EF RVA=0xD03270");
    }

    [Token(Token = "0x600E8F0")]
    [Address(RVA = "0xD034F0", Offset = "0xD01EF0", VA = "0x180D034F0")]
    private void EnableAnimations(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F0 token=0x600E8F0 RVA=0xD034F0");
    }

    [Token(Token = "0x600E8F1")]
    [Address(RVA = "0xD03600", Offset = "0xD02000", VA = "0x180D03600")]
    private void PlayAudio(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F1 token=0x600E8F1 RVA=0xD03600");
    }

    [Token(Token = "0x600E8F2")]
    [Address(RVA = "0xD036B0", Offset = "0xD020B0", VA = "0x180D036B0")]
    private void EnableLight(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F2 token=0x600E8F2 RVA=0xD036B0");
    }

    [Token(Token = "0x600E8F3")]
    [Address(RVA = "0xD03760", Offset = "0xD02160", VA = "0x180D03760")]
    private void EnableObjects(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F3 token=0x600E8F3 RVA=0xD03760");
    }

    [Token(Token = "0x600E8F4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HideoutProductionEnvironmentReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F4 token=0x600E8F4 RVA=0x6C3700");
    }

    [Token(Token = "0x600E8F5")]
    [Address(RVA = "0xD03860", Offset = "0xD02260", VA = "0x180D03860")]
    [CompilerGenerated]
    private bool _003COnEnable_003Eb__11_0(AreaData d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8F5 token=0x600E8F5 RVA=0xD03860");
    }
}
