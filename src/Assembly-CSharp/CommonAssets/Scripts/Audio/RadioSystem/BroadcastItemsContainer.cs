// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Serializable]
[Token(Token = "0x200160E")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/BroadcastGridContainer", fileName = "BroadcastGridContainer")]
public class BroadcastItemsContainer : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200160F")]
    public class BroadcastItemsData : SerializableEnumDictionary<EBroadcastItemType, BroadcastItemsDataContainer>
    {
        [Token(Token = "0x6008DFD")]
        [Address(RVA = "0x247B370", Offset = "0x2479D70", VA = "0x18247B370")]
        public BroadcastItemsData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFD token=0x6008DFD RVA=0x247B370");
        }
    }

    [Serializable]
    [Token(Token = "0x2001610")]
    public class BroadcastItemsDataContainer : IEnumerable<BroadcastItemData>, IEnumerable
    {
        [Token(Token = "0x4008475")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private List<BroadcastItemData> _data;

        [Token(Token = "0x4008476")]
        [FieldOffset(Offset = "0x18")]
        private readonly ExclusiveObjectsRandomizer<BroadcastItemData> _exclusiveRandomizer;

        [Token(Token = "0x170014A9")]
        public BroadcastItemData this[int i]
        {
            [Token(Token = "0x6008DFE")]
            [Address(RVA = "0x247B3B0", Offset = "0x2479DB0", VA = "0x18247B3B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFE token=0x6008DFE RVA=0x247B3B0"); }
        }

        [Token(Token = "0x170014AA")]
        public int Count
        {
            [Token(Token = "0x6008DFF")]
            [Address(RVA = "0x247B430", Offset = "0x2479E30", VA = "0x18247B430")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFF token=0x6008DFF RVA=0x247B430"); }
        }

        [Token(Token = "0x6008E00")]
        [Address(RVA = "0x247B480", Offset = "0x2479E80", VA = "0x18247B480")]
        public void Add(BroadcastItemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E00 token=0x6008E00 RVA=0x247B480");
        }

        [Token(Token = "0x6008E01")]
        [Address(RVA = "0x247B520", Offset = "0x2479F20", VA = "0x18247B520")]
        public bool Remove(BroadcastItemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E01 token=0x6008E01 RVA=0x247B520");
        }

        [Token(Token = "0x6008E02")]
        [Address(RVA = "0x247B580", Offset = "0x2479F80", VA = "0x18247B580")]
        public bool TryGetRandomData(out BroadcastItemData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E02 token=0x6008E02 RVA=0x247B580");
        }

        [Token(Token = "0x6008E03")]
        [Address(RVA = "0x247B670", Offset = "0x247A070", VA = "0x18247B670", Slot = "4")]
        public IEnumerator<BroadcastItemData> GetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E03 token=0x6008E03 RVA=0x247B670");
        }

        [Token(Token = "0x6008E04")]
        [Address(RVA = "0x247B670", Offset = "0x247A070", VA = "0x18247B670", Slot = "5")]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E04 token=0x6008E04 RVA=0x247B670");
        }

        [Token(Token = "0x6008E05")]
        [Address(RVA = "0x247B760", Offset = "0x247A160", VA = "0x18247B760")]
        public BroadcastItemsDataContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E05 token=0x6008E05 RVA=0x247B760");
        }
    }

    [Token(Token = "0x4008474")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private BroadcastItemsData _broadcastItemsData;

    [Token(Token = "0x6008DF5")]
    [Address(RVA = "0x247A890", Offset = "0x2479290", VA = "0x18247A890")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF5 token=0x6008DF5 RVA=0x247A890");
    }

    [Token(Token = "0x6008DF6")]
    [Address(RVA = "0x247A8A0", Offset = "0x24792A0", VA = "0x18247A8A0")]
    public void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF6 token=0x6008DF6 RVA=0x247A8A0");
    }

    [Token(Token = "0x6008DF7")]
    [Address(RVA = "0x247A890", Offset = "0x2479290", VA = "0x18247A890")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF7 token=0x6008DF7 RVA=0x247A890");
    }

    [Token(Token = "0x6008DF8")]
    [Address(RVA = "0x247A8B0", Offset = "0x24792B0", VA = "0x18247A8B0")]
    private void UpdateData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF8 token=0x6008DF8 RVA=0x247A8B0");
    }

    [Token(Token = "0x6008DF9")]
    [Address(RVA = "0x247AC50", Offset = "0x2479650", VA = "0x18247AC50")]
    private void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF9 token=0x6008DF9 RVA=0x247AC50");
    }

    [Token(Token = "0x6008DFA")]
    [Address(RVA = "0x247AFD0", Offset = "0x24799D0", VA = "0x18247AFD0")]
    public bool TryGetContent(EBroadcastItemType broadcastItemType, int index, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFA token=0x6008DFA RVA=0x247AFD0");
    }

    [Token(Token = "0x6008DFB")]
    [Address(RVA = "0x247B1C0", Offset = "0x2479BC0", VA = "0x18247B1C0")]
    public bool TryGetRandomBroadcastData(EBroadcastItemType broadcastItemType, out BroadcastItemData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFB token=0x6008DFB RVA=0x247B1C0");
    }

    [Token(Token = "0x6008DFC")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public BroadcastItemsContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DFC token=0x6008DFC RVA=0x9624C0");
    }
}
