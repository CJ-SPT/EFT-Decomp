// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.Expansions;

[Token(Token = "0x2002366")]
public sealed class ExpansionsPlayerInfo
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002367")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x400CAFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CAFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CAFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExpansionsPlayerInfo _003C_003E4__this;

        [Token(Token = "0x400CAFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ExpansionsPlayerData _003CshopData_003E5__2;

        [Token(Token = "0x400CAFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<ExpansionsPlayerData>> _003C_003Eu__1;

        [Token(Token = "0x600E1BC")]
        [Address(RVA = "0xC81F90", Offset = "0xC80990", VA = "0x180C81F90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BC token=0x600E1BC RVA=0xC81F90");
        }

        [Token(Token = "0x600E1BD")]
        [Address(RVA = "0xC82950", Offset = "0xC81350", VA = "0x180C82950", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BD token=0x600E1BD RVA=0xC82950");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002368")]
    [CompilerGenerated]
    private struct _003CRefreshExpansionsPlayerDataAsync_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x400CB00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CB01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CB02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExpansionsPlayerInfo _003C_003E4__this;

        [Token(Token = "0x400CB03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<ExpansionsPlayerData>> _003C_003Eu__1;

        [Token(Token = "0x600E1BE")]
        [Address(RVA = "0xC829B0", Offset = "0xC813B0", VA = "0x180C829B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BE token=0x600E1BE RVA=0xC829B0");
        }

        [Token(Token = "0x600E1BF")]
        [Address(RVA = "0xC82D90", Offset = "0xC81790", VA = "0x180C82D90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BF token=0x600E1BF RVA=0xC82D90");
        }
    }

    [Token(Token = "0x400CAF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IEftSession _session;

    [Token(Token = "0x400CAF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Action _unsubscribeExpansionsBrowserPageOpened;

    [Token(Token = "0x400CAF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Action _unsubscribeNotificationReceived;

    [Token(Token = "0x400CAF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_dataUpdated;

    [Token(Token = "0x400CAF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsExpansionsEnabled__BackingField;

    [Token(Token = "0x400CAF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool IsExpansionsAvailable__BackingField;

    [Token(Token = "0x400CAF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int TarcoinsCount__BackingField;

    [Token(Token = "0x400CAF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int NewOffersCount__BackingField;

    [Token(Token = "0x400CAF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private int FreeOffersCount__BackingField;

    [Token(Token = "0x400CAFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private int SaleOffersCount__BackingField;

    [Token(Token = "0x17002014")]
    public bool IsExpansionsEnabled
    {
        [Token(Token = "0x600E1A3")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1A3 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsExpansionsEnabled__BackingField;
        }
        [Token(Token = "0x600E1A4")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1A4 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsExpansionsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17002015")]
    public bool IsExpansionsAvailable
    {
        [Token(Token = "0x600E1A5")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1A5 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsExpansionsAvailable__BackingField;
        }
        [Token(Token = "0x600E1A6")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1A6 nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsExpansionsAvailable__BackingField = value;
        }
    }

    [Token(Token = "0x17002016")]
    public int TarcoinsCount
    {
        [Token(Token = "0x600E1A7")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1A7 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TarcoinsCount__BackingField;
        }
        [Token(Token = "0x600E1A8")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1A8 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TarcoinsCount__BackingField = value;
        }
    }

    [Token(Token = "0x17002017")]
    public int NewOffersCount
    {
        [Token(Token = "0x600E1A9")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1A9 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NewOffersCount__BackingField;
        }
        [Token(Token = "0x600E1AA")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1AA nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NewOffersCount__BackingField = value;
        }
    }

    [Token(Token = "0x17002018")]
    public int FreeOffersCount
    {
        [Token(Token = "0x600E1AB")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1AB nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FreeOffersCount__BackingField;
        }
        [Token(Token = "0x600E1AC")]
        [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1AC nativeRVA=0x871A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FreeOffersCount__BackingField = value;
        }
    }

    [Token(Token = "0x17002019")]
    public int SaleOffersCount
    {
        [Token(Token = "0x600E1AD")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E1AD nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SaleOffersCount__BackingField;
        }
        [Token(Token = "0x600E1AE")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E1AE nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SaleOffersCount__BackingField = value;
        }
    }

    [Token(Token = "0x14000289")]
    public event Action dataUpdated
    {
        [Token(Token = "0x600E1A1")]
        [Address(RVA = "0xC812F0", Offset = "0xC7FCF0", VA = "0x180C812F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1A1 token=0x600E1A1 RVA=0xC812F0"); }
        [Token(Token = "0x600E1A2")]
        [Address(RVA = "0xC813E0", Offset = "0xC7FDE0", VA = "0x180C813E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1A2 token=0x600E1A2 RVA=0xC813E0"); }
    }

    [Token(Token = "0x600E1AF")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ExpansionsPlayerInfo(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1AF token=0x600E1AF RVA=0x700780");
    }

    [Token(Token = "0x600E1B0")]
    [Address(RVA = "0xC814F0", Offset = "0xC7FEF0", VA = "0x180C814F0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__31))]
    public Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B0 token=0x600E1B0 RVA=0xC814F0");
    }

    [Token(Token = "0x600E1B1")]
    [Address(RVA = "0xC816A0", Offset = "0xC800A0", VA = "0x180C816A0")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B1 token=0x600E1B1 RVA=0xC816A0");
    }

    [Token(Token = "0x600E1B2")]
    [Address(RVA = "0xC81760", Offset = "0xC80160", VA = "0x180C81760")]
    [AsyncStateMachine(typeof(_003CRefreshExpansionsPlayerDataAsync_003Ed__33))]
    private Task RefreshExpansionsPlayerDataAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B2 token=0x600E1B2 RVA=0xC81760");
    }

    [Token(Token = "0x600E1B3")]
    [Address(RVA = "0xC81910", Offset = "0xC80310", VA = "0x180C81910")]
    private void ApplyExpansionsNotification(NotificationExpansions notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B3 token=0x600E1B3 RVA=0xC81910");
    }

    [Token(Token = "0x600E1B4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnExpansionsBrowserPageOpened()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B4 token=0x600E1B4 RVA=0x6C2000");
    }

    [Token(Token = "0x600E1B5")]
    [Address(RVA = "0xC81C60", Offset = "0xC80660", VA = "0x180C81C60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B5 token=0x600E1B5 RVA=0xC81C60");
    }

    [Token(Token = "0x600E1B6")]
    [Address(RVA = "0xC81D60", Offset = "0xC80760", VA = "0x180C81D60")]
    private void SetUniversalDocumentsCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B6 token=0x600E1B6 RVA=0xC81D60");
    }

    [Token(Token = "0x600E1B7")]
    [Address(RVA = "0xC81DF0", Offset = "0xC807F0", VA = "0x180C81DF0")]
    private void SetTarcoinsCount(int tarcoinsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B7 token=0x600E1B7 RVA=0xC81DF0");
    }

    [Token(Token = "0x600E1B8")]
    [Address(RVA = "0xC81E10", Offset = "0xC80810", VA = "0x180C81E10")]
    private void OnOffersUpdated(int newOffersCount, int freeOffersCount, int saleOffersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B8 token=0x600E1B8 RVA=0xC81E10");
    }

    [Token(Token = "0x600E1B9")]
    [Address(RVA = "0xC81E40", Offset = "0xC80840", VA = "0x180C81E40")]
    public void OnDataUpdated(ExpansionsPlayerData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1B9 token=0x600E1B9 RVA=0xC81E40");
    }

    [Token(Token = "0x600E1BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [CompilerGenerated]
    private void _003CInit_003Eb__31_0(ExpansionsBrowserPageOpenedEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BA token=0x600E1BA RVA=0x6C2000");
    }

    [Token(Token = "0x600E1BB")]
    [Address(RVA = "0xC81EB0", Offset = "0xC808B0", VA = "0x180C81EB0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__31_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1BB token=0x600E1BB RVA=0xC81EB0");
    }
}
