// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200028A")]
public class BotsPlantedMinesController
{
    [Token(Token = "0x4000D15")]
    [FieldOffset(Offset = "0x10")]
    private AICoversData _data;

    [Token(Token = "0x4000D16")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo> _planted;

    [Token(Token = "0x4000D17")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private PlantedAIMineDelegate m_OnAdd;

    [Token(Token = "0x4000D18")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private PlantedAIMineDelegate m_OnRemove;

    [Token(Token = "0x14000013")]
    public event PlantedAIMineDelegate OnAdd
    {
        [Token(Token = "0x6000EC2")]
        [Address(RVA = "0x22BDC00", Offset = "0x22BC600", VA = "0x1822BDC00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC2 token=0x6000EC2 RVA=0x22BDC00"); }
        [Token(Token = "0x6000EC3")]
        [Address(RVA = "0x22BDCF0", Offset = "0x22BC6F0", VA = "0x1822BDCF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC3 token=0x6000EC3 RVA=0x22BDCF0"); }
    }

    [Token(Token = "0x14000014")]
    public event PlantedAIMineDelegate OnRemove
    {
        [Token(Token = "0x6000EC4")]
        [Address(RVA = "0x22BDDE0", Offset = "0x22BC7E0", VA = "0x1822BDDE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC4 token=0x6000EC4 RVA=0x22BDDE0"); }
        [Token(Token = "0x6000EC5")]
        [Address(RVA = "0x22BDED0", Offset = "0x22BC8D0", VA = "0x1822BDED0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC5 token=0x6000EC5 RVA=0x22BDED0"); }
    }

    [Token(Token = "0x6000EC6")]
    [Address(RVA = "0x22BDFC0", Offset = "0x22BC9C0", VA = "0x1822BDFC0")]
    public BotsPlantedMinesController(AICoversData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC6 token=0x6000EC6 RVA=0x22BDFC0");
    }

    [Token(Token = "0x6000EC7")]
    [Address(RVA = "0x22BE0E0", Offset = "0x22BCAE0", VA = "0x1822BE0E0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC7 token=0x6000EC7 RVA=0x22BE0E0");
    }

    [Token(Token = "0x6000EC8")]
    [Address(RVA = "0x22BE3E0", Offset = "0x22BCDE0", VA = "0x1822BE3E0")]
    private void OnDeactivateTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC8 token=0x6000EC8 RVA=0x22BE3E0");
    }

    [Token(Token = "0x6000EC9")]
    [Address(RVA = "0x22BE4F0", Offset = "0x22BCEF0", VA = "0x1822BE4F0")]
    private void OnPlantTripwireDestroyed(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC9 token=0x6000EC9 RVA=0x22BE4F0");
    }

    [Token(Token = "0x6000ECA")]
    [Address(RVA = "0x22BE600", Offset = "0x22BD000", VA = "0x1822BE600")]
    private void OnPlantTripwire(TripwireSynchronizableObject tripwire, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECA token=0x6000ECA RVA=0x22BE600");
    }

    [Token(Token = "0x6000ECB")]
    [Address(RVA = "0x22BEB80", Offset = "0x22BD580", VA = "0x1822BEB80")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECB token=0x6000ECB RVA=0x22BEB80");
    }
}
