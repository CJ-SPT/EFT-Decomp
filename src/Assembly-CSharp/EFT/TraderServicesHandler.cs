// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CF1")]
public sealed class TraderServicesHandler
{
    [Token(Token = "0x2001CF2")]
    [CompilerGenerated]
    private sealed class _003CGetEligibleServices_003Ed__1
        : IEnumerable<GlobalConfiguration.ServiceData>,
            IEnumerable,
            IEnumerator<GlobalConfiguration.ServiceData>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400AA08")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400AA09")]
        [FieldOffset(Offset = "0x18")]
        private GlobalConfiguration.ServiceData _003C_003E2__current;

        [Token(Token = "0x400AA0A")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400AA0B")]
        [FieldOffset(Offset = "0x28")]
        private MongoID traderId;

        [Token(Token = "0x400AA0C")]
        [FieldOffset(Offset = "0x40")]
        public MongoID _003C_003E3__traderId;

        [Token(Token = "0x400AA0D")]
        [FieldOffset(Offset = "0x58")]
        public TraderServicesHandler _003C_003E4__this;

        [Token(Token = "0x400AA0E")]
        [FieldOffset(Offset = "0x60")]
        private QuestController questControllerServer;

        [Token(Token = "0x400AA0F")]
        [FieldOffset(Offset = "0x68")]
        public QuestController _003C_003E3__questControllerServer;

        [Token(Token = "0x400AA10")]
        [FieldOffset(Offset = "0x70")]
        private Dictionary<MongoID, Profile.TraderInfo> traderInfos;

        [Token(Token = "0x400AA11")]
        [FieldOffset(Offset = "0x78")]
        public Dictionary<MongoID, Profile.TraderInfo> _003C_003E3__traderInfos;

        [Token(Token = "0x400AA12")]
        [FieldOffset(Offset = "0x80")]
        private Dictionary<ETraderServiceType, GlobalConfiguration.ServiceData>.ValueCollection.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17001C9D")]
        private GlobalConfiguration.ServiceData System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EGlobalConfiguration_002EServiceData_003E_002ECurrent
        {
            [Token(Token = "0x600BF2B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2B token=0x600BF2B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001C9E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600BF2D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2D token=0x600BF2D RVA=0x765DD0"); }
        }

        [Token(Token = "0x600BF27")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetEligibleServices_003Ed__1(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF27 token=0x600BF27 RVA=0x76B320");
        }

        [Token(Token = "0x600BF28")]
        [Address(RVA = "0x938E80", Offset = "0x937880", VA = "0x180938E80", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF28 token=0x600BF28 RVA=0x938E80");
        }

        [Token(Token = "0x600BF29")]
        [Address(RVA = "0x938F50", Offset = "0x937950", VA = "0x180938F50", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF29 token=0x600BF29 RVA=0x938F50");
        }

        [Token(Token = "0x600BF2A")]
        [Address(RVA = "0x9393B0", Offset = "0x937DB0", VA = "0x1809393B0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2A token=0x600BF2A RVA=0x9393B0");
        }

        [Token(Token = "0x600BF2C")]
        [Address(RVA = "0x939400", Offset = "0x937E00", VA = "0x180939400", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2C token=0x600BF2C RVA=0x939400");
        }

        [Token(Token = "0x600BF2E")]
        [Address(RVA = "0x939440", Offset = "0x937E40", VA = "0x180939440", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<GlobalConfiguration.ServiceData> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EGlobalConfiguration_002EServiceData_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2E token=0x600BF2E RVA=0x939440");
        }

        [Token(Token = "0x600BF2F")]
        [Address(RVA = "0x939630", Offset = "0x938030", VA = "0x180939630", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF2F token=0x600BF2F RVA=0x939630");
        }
    }

    [Token(Token = "0x600BF24")]
    [Address(RVA = "0x938210", Offset = "0x936C10", VA = "0x180938210")]
    private bool IsServiceEligible(
        GlobalConfiguration.ServiceData service,
        QuestController questControllerServer,
        Dictionary<MongoID, Profile.TraderInfo> traderInfos
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF24 token=0x600BF24 RVA=0x938210");
    }

    [Token(Token = "0x600BF25")]
    [Address(RVA = "0x938CA0", Offset = "0x9376A0", VA = "0x180938CA0")]
    [IteratorStateMachine(typeof(_003CGetEligibleServices_003Ed__1))]
    public IEnumerable<GlobalConfiguration.ServiceData> GetEligibleServices(
        MongoID traderId,
        QuestController questControllerServer,
        Dictionary<MongoID, Profile.TraderInfo> traderInfos
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF25 token=0x600BF25 RVA=0x938CA0");
    }

    [Token(Token = "0x600BF26")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderServicesHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF26 token=0x600BF26 RVA=0x6C2000");
    }
}
