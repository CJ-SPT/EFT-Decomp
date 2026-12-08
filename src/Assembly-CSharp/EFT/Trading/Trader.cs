// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Repairing;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Trading;

[Token(Token = "0x2002440")]
public sealed class Trader : IDisposable, IRepairer
{
    [Token(Token = "0x2002441")]
    public readonly struct ItemPrice
    {
        [Token(Token = "0x400CD95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly MongoID? CurrencyId;

        [Token(Token = "0x400CD96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly int Amount;

        [Token(Token = "0x600E4FB")]
        [Address(RVA = "0xCB8130", Offset = "0xCB6B30", VA = "0x180CB8130")]
        public ItemPrice(MongoID? currencyId, int amount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FB token=0x600E4FB RVA=0xCB8130");
        }
    }

    [Serializable]
    [Token(Token = "0x2002442")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CD97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CD98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ItemPrice?, bool> _003C_003E9__50_0;

        [Token(Token = "0x400CD99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ItemPrice?, ItemPrice> _003C_003E9__50_1;

        [Token(Token = "0x400CD9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ItemPrice, int> _003C_003E9__50_2;

        [Token(Token = "0x400CD9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<MongoID, AvailableCustomization> _003C_003E9__66_0;

        [Token(Token = "0x600E4FC")]
        [Address(RVA = "0xCB81A0", Offset = "0xCB6BA0", VA = "0x180CB81A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FC token=0x600E4FC RVA=0xCB81A0");
        }

        [Token(Token = "0x600E4FD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FD token=0x600E4FD RVA=0x6C2000");
        }

        [Token(Token = "0x600E4FE")]
        [Address(RVA = "0xCB8240", Offset = "0xCB6C40", VA = "0x180CB8240")]
        internal bool _003CGetAssortmentPrice_003Eb__50_0(ItemPrice? price)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FE token=0x600E4FE RVA=0xCB8240");
        }

        [Token(Token = "0x600E4FF")]
        [Address(RVA = "0xCB8280", Offset = "0xCB6C80", VA = "0x180CB8280")]
        internal ItemPrice _003CGetAssortmentPrice_003Eb__50_1(ItemPrice? price)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FF token=0x600E4FF RVA=0xCB8280");
        }

        [Token(Token = "0x600E500")]
        [Address(RVA = "0xCB82F0", Offset = "0xCB6CF0", VA = "0x180CB82F0")]
        internal int _003CGetAssortmentPrice_003Eb__50_2(ItemPrice price)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E500 token=0x600E500 RVA=0xCB82F0");
        }

        [Token(Token = "0x600E501")]
        [Address(RVA = "0xCB8300", Offset = "0xCB6D00", VA = "0x180CB8300")]
        internal AvailableCustomization _003CApplyWear_003Eb__66_0(MongoID suite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E501 token=0x600E501 RVA=0xCB8300");
        }
    }

    [Token(Token = "0x2002443")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass64_0
    {
        [Token(Token = "0x400CD9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Trader _003C_003E4__this;

        [Token(Token = "0x400CD9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string side;

        [Token(Token = "0x400CD9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TaskCompletionSource<CustomizationOffer[]> result;

        [Token(Token = "0x600E502")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass64_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E502 token=0x600E502 RVA=0x6C2000");
        }

        [Token(Token = "0x600E503")]
        [Address(RVA = "0xCB83B0", Offset = "0xCB6DB0", VA = "0x180CB83B0")]
        internal void _003CGetOffers_003Eb__0(Result<CustomizationOffer[]> offers)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E503 token=0x600E503 RVA=0xCB83B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002444")]
    [CompilerGenerated]
    private struct _003CApplyWear_003Ed__66 : IAsyncStateMachine
    {
        [Token(Token = "0x400CD9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CDA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CustomizationSuite[] customizationSuites;

        [Token(Token = "0x400CDA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Trader _003C_003E4__this;

        [Token(Token = "0x400CDA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEftSession _003Csession_003E5__2;

        [Token(Token = "0x400CDA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private BodyCustomization _003ColdCustomization_003E5__3;

        [Token(Token = "0x400CDA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E504")]
        [Address(RVA = "0xCB8560", Offset = "0xCB6F60", VA = "0x180CB8560", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E504 token=0x600E504 RVA=0xCB8560");
        }

        [Token(Token = "0x600E505")]
        [Address(RVA = "0xCB9150", Offset = "0xCB7B50", VA = "0x180CB9150", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E505 token=0x600E505 RVA=0xCB9150");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002445")]
    [CompilerGenerated]
    private struct _003CRefreshAssortment_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x400CDA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CDA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Trader _003C_003E4__this;

        [Token(Token = "0x400CDA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool createIfNotExists;

        [Token(Token = "0x400CDAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool ignoreTimeout;

        [Token(Token = "0x400CDAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<Result<TraderAssortment>> _003CinitialAssortmentTask_003E5__2;

        [Token(Token = "0x400CDAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Result<SupplyData> _003CsupplyDataResult_003E5__3;

        [Token(Token = "0x400CDAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Result<SupplyData>> _003C_003Eu__1;

        [Token(Token = "0x400CDAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Result<TraderAssortment>> _003C_003Eu__2;

        [Token(Token = "0x400CDAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600E506")]
        [Address(RVA = "0xCB91B0", Offset = "0xCB7BB0", VA = "0x180CB91B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E506 token=0x600E506 RVA=0xCB91B0");
        }

        [Token(Token = "0x600E507")]
        [Address(RVA = "0xCB9E40", Offset = "0xCB8840", VA = "0x180CB9E40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E507 token=0x600E507 RVA=0xCB9E40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002446")]
    [CompilerGenerated]
    private struct _003CTransferItemsToArena_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x400CDB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CDB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Trader _003C_003E4__this;

        [Token(Token = "0x400CDB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArenaEftTransferItem[] items;

        [Token(Token = "0x400CDB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int transferTax;

        [Token(Token = "0x400CDB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E508")]
        [Address(RVA = "0xCB9EB0", Offset = "0xCB88B0", VA = "0x180CB9EB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E508 token=0x600E508 RVA=0xCB9EB0");
        }

        [Token(Token = "0x600E509")]
        [Address(RVA = "0xCBA210", Offset = "0xCB8C10", VA = "0x180CBA210", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E509 token=0x600E509 RVA=0xCBA210");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002447")]
    [CompilerGenerated]
    private struct _003CUpdateAssortment_003Ed__67 : IAsyncStateMachine
    {
        [Token(Token = "0x400CDB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderAssortment>> _003C_003Et__builder;

        [Token(Token = "0x400CDB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Trader _003C_003E4__this;

        [Token(Token = "0x400CDB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool ignoreTimeout;

        [Token(Token = "0x400CDBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<TraderAssortment>> _003C_003Eu__1;

        [Token(Token = "0x600E50A")]
        [Address(RVA = "0xCBA280", Offset = "0xCB8C80", VA = "0x180CBA280", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E50A token=0x600E50A RVA=0xCBA280");
        }

        [Token(Token = "0x600E50B")]
        [Address(RVA = "0xCBAA00", Offset = "0xCB9400", VA = "0x180CBAA00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E50B token=0x600E50B RVA=0xCBAA00");
        }
    }

    [Token(Token = "0x400CD85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly BindableEvent AssortmentChanged;

    [Token(Token = "0x400CD86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly BindableEvent AssortmentLoadingChanged;

    [Token(Token = "0x400CD87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly ItemController TraderController;

    [Token(Token = "0x400CD88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly string Id;

    [Token(Token = "0x400CD89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly ITradingSession _trading;

    [Token(Token = "0x400CD8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DateTime _lastAssortmentUpdate;

    [Token(Token = "0x400CD8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _lastClothingUpdate;

    [Token(Token = "0x400CD8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private string _lastClothingSide;

    [Token(Token = "0x400CD8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private CustomizationOffer[] _availableOffers;

    [Token(Token = "0x400CD8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private SupplyData _supplyData;

    [Token(Token = "0x400CD8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Assortment CurrentAssortment__BackingField;

    [Token(Token = "0x400CD90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly GlobalConfiguration.TraderSettings Settings__BackingField;

    [Token(Token = "0x400CD91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly Profile.TraderInfo Info__BackingField;

    [Token(Token = "0x400CD92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Task<Result<TraderAssortment>> _assortmentTask;

    [Token(Token = "0x400CD93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Task<Result<SupplyData>> _pricesTask;

    [Token(Token = "0x400CD94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _disposed;

    [Token(Token = "0x17002103")]
    public string RepairerId
    {
        [Token(Token = "0x600E4D3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600E4D3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x17002104")]
    public string LocalizedName
    {
        [Token(Token = "0x600E4D4")]
        [Address(RVA = "0xCB51C0", Offset = "0xCB3BC0", VA = "0x180CB51C0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D4 token=0x600E4D4 RVA=0xCB51C0"); }
    }

    [Token(Token = "0x17002105")]
    public MongoID[] Targets
    {
        [Token(Token = "0x600E4D5")]
        [Address(RVA = "0xCB5280", Offset = "0xCB3C80", VA = "0x180CB5280", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D5 token=0x600E4D5 RVA=0xCB5280"); }
    }

    [Token(Token = "0x17002106")]
    public double Standing
    {
        [Token(Token = "0x600E4D6")]
        [Address(RVA = "0xCB52B0", Offset = "0xCB3CB0", VA = "0x180CB52B0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D6 token=0x600E4D6 RVA=0xCB52B0"); }
    }

    [Token(Token = "0x17002107")]
    public int LoyaltyLevel
    {
        [Token(Token = "0x600E4D7")]
        [Address(RVA = "0xCB52D0", Offset = "0xCB3CD0", VA = "0x180CB52D0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D7 token=0x600E4D7 RVA=0xCB52D0"); }
    }

    [Token(Token = "0x17002108")]
    public int MaxLoyaltyLevel
    {
        [Token(Token = "0x600E4D8")]
        [Address(RVA = "0xCB52F0", Offset = "0xCB3CF0", VA = "0x180CB52F0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D8 token=0x600E4D8 RVA=0xCB52F0"); }
    }

    [Token(Token = "0x17002109")]
    public float CurrencyCoefficient
    {
        [Token(Token = "0x600E4D9")]
        [Address(RVA = "0xCB5310", Offset = "0xCB3D10", VA = "0x180CB5310", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4D9 token=0x600E4D9 RVA=0xCB5310"); }
    }

    [Token(Token = "0x1700210A")]
    private Dictionary<string, double> CurrencyCourses
    {
        [Token(Token = "0x600E4DB")]
        [Address(RVA = "0xCB5370", Offset = "0xCB3D70", VA = "0x180CB5370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4DB token=0x600E4DB RVA=0xCB5370"); }
    }

    [Token(Token = "0x1700210B")]
    public bool AssortmentUpdateTimeout
    {
        [Token(Token = "0x600E4DC")]
        [Address(RVA = "0xCB5390", Offset = "0xCB3D90", VA = "0x180CB5390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4DC token=0x600E4DC RVA=0xCB5390"); }
    }

    [Token(Token = "0x1700210C")]
    public TimeSpan DelayBeforeAssortmentUpdate
    {
        [Token(Token = "0x600E4DD")]
        [Address(RVA = "0xCB5400", Offset = "0xCB3E00", VA = "0x180CB5400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4DD token=0x600E4DD RVA=0xCB5400"); }
    }

    [Token(Token = "0x1700210D")]
    public Assortment CurrentAssortment
    {
        [Token(Token = "0x600E4DE")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E4DE nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentAssortment__BackingField;
        }
        [Token(Token = "0x600E4DF")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4DF token=0x600E4DF RVA=0x7227D0"); }
    }

    [Token(Token = "0x1700210E")]
    public GlobalConfiguration.TraderSettings Settings
    {
        [Token(Token = "0x600E4E0")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E4E0 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
    }

    [Token(Token = "0x1700210F")]
    public Profile.TraderInfo Info
    {
        [Token(Token = "0x600E4E1")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E4E1 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Info__BackingField;
        }
    }

    [Token(Token = "0x17002110")]
    public bool AssortmentLoading
    {
        [Token(Token = "0x600E4E2")]
        [Address(RVA = "0xCB5520", Offset = "0xCB3F20", VA = "0x180CB5520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E2 token=0x600E4E2 RVA=0xCB5520"); }
    }

    [Token(Token = "0x17002111")]
    public bool PricesLoaded
    {
        [Token(Token = "0x600E4E3")]
        [Address(RVA = "0xCB55C0", Offset = "0xCB3FC0", VA = "0x180CB55C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E3 token=0x600E4E3 RVA=0xCB55C0"); }
    }

    [Token(Token = "0x600E4DA")]
    [Address(RVA = "0xCB5340", Offset = "0xCB3D40", VA = "0x180CB5340", Slot = "14")]
    public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4DA token=0x600E4DA RVA=0xCB5340");
    }

    [Token(Token = "0x600E4E4")]
    [Address(RVA = "0xCB55D0", Offset = "0xCB3FD0", VA = "0x180CB55D0")]
    public Trader(ITradingSession trading, Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E4 token=0x600E4E4 RVA=0xCB55D0");
    }

    [Token(Token = "0x600E4E5")]
    [Address(RVA = "0xCB59A0", Offset = "0xCB43A0", VA = "0x180CB59A0")]
    public ItemPrice? GetAssortmentPrice(Stash stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E5 token=0x600E4E5 RVA=0xCB59A0");
    }

    [Token(Token = "0x600E4E6")]
    [Address(RVA = "0xCB6260", Offset = "0xCB4C60", VA = "0x180CB6260")]
    public ItemPrice? GetUserItemPrice(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E6 token=0x600E4E6 RVA=0xCB6260");
    }

    [Token(Token = "0x600E4E7")]
    [Address(RVA = "0xCB66E0", Offset = "0xCB50E0", VA = "0x180CB66E0")]
    public int GetItemPriceOnScavSell(Item item, bool allowProhibited)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E7 token=0x600E4E7 RVA=0xCB66E0");
    }

    [Token(Token = "0x600E4E8")]
    [Address(RVA = "0xCB6E00", Offset = "0xCB5800", VA = "0x180CB6E00", Slot = "16")]
    public Task<IResult> RepairItems(RepairItem repairItem, RepairKit draggedRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E8 token=0x600E4E8 RVA=0xCB6E00");
    }

    [Token(Token = "0x600E4E9")]
    [Address(RVA = "0xCB6EE0", Offset = "0xCB58E0", VA = "0x180CB6EE0", Slot = "17")]
    public Vector2 GetDegradationValues(RepairableComponent repairable, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4E9 token=0x600E4E9 RVA=0xCB6EE0");
    }

    [Token(Token = "0x600E4EA")]
    [Address(RVA = "0xCB6FD0", Offset = "0xCB59D0", VA = "0x180CB6FD0")]
    public void InsureItems(string[] items, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4EA token=0x600E4EA RVA=0xCB6FD0");
    }

    [Token(Token = "0x600E4EB")]
    [Address(RVA = "0xCB70C0", Offset = "0xCB5AC0", VA = "0x180CB70C0")]
    [AsyncStateMachine(typeof(_003CTransferItemsToArena_003Ed__56))]
    public Task<IResult> TransferItemsToArena(ArenaEftTransferItem[] items, int transferTax)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4EB token=0x600E4EB RVA=0xCB70C0");
    }

    [Token(Token = "0x600E4EC")]
    [Address(RVA = "0xCB72C0", Offset = "0xCB5CC0", VA = "0x180CB72C0")]
    [AsyncStateMachine(typeof(_003CRefreshAssortment_003Ed__57))]
    public Task<IResult> RefreshAssortment(bool createIfNotExists, bool ignoreTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4EC token=0x600E4EC RVA=0xCB72C0");
    }

    [Token(Token = "0x600E4ED")]
    [Address(RVA = "0xCB7490", Offset = "0xCB5E90", VA = "0x180CB7490", Slot = "15")]
    public float GetRepairQuality(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4ED token=0x600E4ED RVA=0xCB7490");
    }

    [Token(Token = "0x600E4EE")]
    [Address(RVA = "0xCB74C0", Offset = "0xCB5EC0", VA = "0x180CB74C0", Slot = "8")]
    public double GetRepairPriceCoefficient(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4EE token=0x600E4EE RVA=0xCB74C0");
    }

    [Token(Token = "0x600E4EF")]
    [Address(RVA = "0xCB7520", Offset = "0xCB5F20", VA = "0x180CB7520", Slot = "9")]
    public bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4EF token=0x600E4EF RVA=0xCB7520");
    }

    [Token(Token = "0x600E4F0")]
    [Address(RVA = "0xCB7530", Offset = "0xCB5F30", VA = "0x180CB7530")]
    public Task<CustomizationOffer[]> GetOffers(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F0 token=0x600E4F0 RVA=0xCB7530");
    }

    [Token(Token = "0x600E4F1")]
    [Address(RVA = "0xCB7570", Offset = "0xCB5F70", VA = "0x180CB7570")]
    public Task<CustomizationOffer[]> GetAllOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F1 token=0x600E4F1 RVA=0xCB7570");
    }

    [Token(Token = "0x600E4F2")]
    [Address(RVA = "0xCB75E0", Offset = "0xCB5FE0", VA = "0x180CB75E0")]
    private string GetSideStr(bool usec, bool bear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F2 token=0x600E4F2 RVA=0xCB75E0");
    }

    [Token(Token = "0x600E4F3")]
    [Address(RVA = "0xCB7670", Offset = "0xCB6070", VA = "0x180CB7670")]
    private Task<CustomizationOffer[]> GetOffers(string side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F3 token=0x600E4F3 RVA=0xCB7670");
    }

    [Token(Token = "0x600E4F4")]
    [Address(RVA = "0xCB7A20", Offset = "0xCB6420", VA = "0x180CB7A20")]
    public void BuyWear(string offerId, IEnumerable<ItemToHandover> requirements, Callback onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F4 token=0x600E4F4 RVA=0xCB7A20");
    }

    [Token(Token = "0x600E4F5")]
    [Address(RVA = "0xCB7B10", Offset = "0xCB6510", VA = "0x180CB7B10")]
    [AsyncStateMachine(typeof(_003CApplyWear_003Ed__66))]
    public Task ApplyWear(CustomizationSuite[] customizationSuites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F5 token=0x600E4F5 RVA=0xCB7B10");
    }

    [Token(Token = "0x600E4F6")]
    [Address(RVA = "0xCB7D20", Offset = "0xCB6720", VA = "0x180CB7D20")]
    [AsyncStateMachine(typeof(_003CUpdateAssortment_003Ed__67))]
    public Task<Result<TraderAssortment>> UpdateAssortment(bool ignoreTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F6 token=0x600E4F6 RVA=0xCB7D20");
    }

    [Token(Token = "0x600E4F7")]
    [Address(RVA = "0xCB7EB0", Offset = "0xCB68B0", VA = "0x180CB7EB0")]
    private Task<Texture2D> LoadAvatar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F7 token=0x600E4F7 RVA=0xCB7EB0");
    }

    [Token(Token = "0x600E4F8")]
    [Address(RVA = "0xCB8000", Offset = "0xCB6A00", VA = "0x180CB8000")]
    public void ResetAssortmentTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F8 token=0x600E4F8 RVA=0xCB8000");
    }

    [Token(Token = "0x600E4F9")]
    [Address(RVA = "0xCB8060", Offset = "0xCB6A60", VA = "0x180CB8060", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4F9 token=0x600E4F9 RVA=0xCB8060");
    }

    [Token(Token = "0x600E4FA")]
    [Address(RVA = "0xCB8100", Offset = "0xCB6B00", VA = "0x180CB8100", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4FA token=0x600E4FA RVA=0xCB8100");
    }
}
