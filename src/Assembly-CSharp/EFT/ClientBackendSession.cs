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
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Builds;
using EFT.Counters;
using EFT.Customization;
using EFT.HandBook;
using EFT.Trading;
using EFT.UI.Chat;
using EFT.UI.Insurance;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

[Token(Token = "0x2001F48")]
internal abstract class ClientBackendSession : Backend, ITradingSession, IImageLoader
{
    [Serializable]
    [Token(Token = "0x2001F49")]
    private sealed class QueueData
    {
        [Token(Token = "0x400B75F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("profileChanges")]
        public Dictionary<string, ProfileChanges> ProfileChanges;

        [Token(Token = "0x400B760")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("warnings")]
        public InventoryWarning[] InventoryWarnings;

        [Token(Token = "0x600CB5D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public QueueData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB5D token=0x600CB5D RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001F4A")]
    private sealed class InventoryWarning : IInventoryWarning
    {
        [Serializable]
        [Token(Token = "0x2001F4B")]
        private struct InsufficientNumberOfItemsData
        {
            [Token(Token = "0x400B765")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            [JsonProperty("itemId")]
            public string ItemId;

            [Token(Token = "0x400B766")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            [JsonProperty("requestedCount")]
            public int RequestedCount;

            [Token(Token = "0x400B767")]
            [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
            [JsonProperty("actualCount")]
            public int ActualCount;

            [Token(Token = "0x17001DAF")]
            public string LocalizedMessage
            {
                [Token(Token = "0x600CB69")]
                [Address(RVA = "0xAB4560", Offset = "0xAB2F60", VA = "0x180AB4560")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB69 token=0x600CB69 RVA=0xAB4560"); }
            }
        }

        [Serializable]
        [Token(Token = "0x2001F4C")]
        private struct IncorrectClientPriceData
        {
            [Token(Token = "0x400B768")]
            private const string INCORRECT_CLIENT_PRICE = "Trading/IncorrectClientPrice{0}{1}";

            [Token(Token = "0x400B769")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            [CompilerGenerated]
            private string TraderCurrencyId__BackingField;

            [Token(Token = "0x400B76A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            [CompilerGenerated]
            private int RequestedCount__BackingField;

            [Token(Token = "0x400B76B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
            [CompilerGenerated]
            private int ActualCount__BackingField;

            [Token(Token = "0x17001DB0")]
            [JsonProperty("traderCurrency")]
            public string TraderCurrencyId
            {
                [Token(Token = "0x600CB6A")]
                [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
                [CompilerGenerated]
                readonly get
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6A token=0x600CB6A RVA=0x9B4CF0");
                }
                [Token(Token = "0x600CB6B")]
                [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6B token=0x600CB6B RVA=0xAB4690");
                }
            }

            [Token(Token = "0x17001DB1")]
            [JsonProperty("requestedCount")]
            public int RequestedCount
            {
                [Token(Token = "0x600CB6C")]
                [Address(RVA = "0xAB46F0", Offset = "0xAB30F0", VA = "0x180AB46F0")]
                [CompilerGenerated]
                readonly get
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6C token=0x600CB6C RVA=0xAB46F0");
                }
                [Token(Token = "0x600CB6D")]
                [Address(RVA = "0xAB4700", Offset = "0xAB3100", VA = "0x180AB4700")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6D token=0x600CB6D RVA=0xAB4700");
                }
            }

            [Token(Token = "0x17001DB2")]
            [JsonProperty("actualCount")]
            public int ActualCount
            {
                [Token(Token = "0x600CB6E")]
                [Address(RVA = "0xAB4710", Offset = "0xAB3110", VA = "0x180AB4710")]
                [CompilerGenerated]
                readonly get
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6E token=0x600CB6E RVA=0xAB4710");
                }
                [Token(Token = "0x600CB6F")]
                [Address(RVA = "0xAB4720", Offset = "0xAB3120", VA = "0x180AB4720")]
                [CompilerGenerated]
                private set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB6F token=0x600CB6F RVA=0xAB4720");
                }
            }

            [Token(Token = "0x17001DB3")]
            public string LocalizedMessage
            {
                [Token(Token = "0x600CB70")]
                [Address(RVA = "0xAB4730", Offset = "0xAB3130", VA = "0x180AB4730")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB70 token=0x600CB70 RVA=0xAB4730"); }
            }
        }

        [Token(Token = "0x400B761")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private int RequestIndex__BackingField;

        [Token(Token = "0x400B762")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private string ErrorMessage__BackingField;

        [Token(Token = "0x400B763")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string ErrorCode__BackingField;

        [Token(Token = "0x400B764")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("data")]
        private UnparsedData _data;

        [Token(Token = "0x17001DAA")]
        [JsonProperty("index")]
        public int RequestIndex
        {
            [Token(Token = "0x600CB5E")]
            [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600CB5E nativeRVA=0x804E20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.RequestIndex__BackingField;
            }
            [Token(Token = "0x600CB5F")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600CB5F nativeRVA=0x6C2010.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.RequestIndex__BackingField = value;
            }
        }

        [Token(Token = "0x17001DAB")]
        [JsonProperty("errmsg")]
        public string ErrorMessage
        {
            [Token(Token = "0x600CB60")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600CB60 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ErrorMessage__BackingField;
            }
            [Token(Token = "0x600CB61")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB61 token=0x600CB61 RVA=0x759C30"); }
        }

        [Token(Token = "0x17001DAC")]
        [JsonProperty("code")]
        public string ErrorCode
        {
            [Token(Token = "0x600CB62")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600CB62 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ErrorCode__BackingField;
            }
            [Token(Token = "0x600CB63")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB63 token=0x600CB63 RVA=0x710A20"); }
        }

        [Token(Token = "0x17001DAD")]
        private int EFT_002EIInventoryWarning_002EErrorCode
        {
            [Token(Token = "0x600CB64")]
            [Address(RVA = "0xAB3CF0", Offset = "0xAB26F0", VA = "0x180AB3CF0", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB64 token=0x600CB64 RVA=0xAB3CF0"); }
        }

        [Token(Token = "0x17001DAE")]
        [JsonProperty("msg")]
        private string Message
        {
            [Token(Token = "0x600CB65")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB65 token=0x600CB65 RVA=0x759C30"); }
        }

        [Token(Token = "0x600CB66")]
        [Address(RVA = "0xAB3DD0", Offset = "0xAB27D0", VA = "0x180AB3DD0", Slot = "5")]
        public bool TryGetMessage(out string header, out string description)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB66 token=0x600CB66 RVA=0xAB3DD0");
        }

        [Token(Token = "0x600CB67")]
        [Address(RVA = "0xAB42A0", Offset = "0xAB2CA0", VA = "0x180AB42A0")]
        public IResult ToResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB67 token=0x600CB67 RVA=0xAB42A0");
        }

        [Token(Token = "0x600CB68")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public InventoryWarning()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB68 token=0x600CB68 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F4D")]
    private sealed class QueuedCommand : OperationWithCallback
    {
        [Token(Token = "0x400B76C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback Callback;

        [Token(Token = "0x400B76D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<Callback> Execute;

        [Token(Token = "0x600CB71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public QueuedCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB71 token=0x600CB71 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F4E")]
    private sealed class ImmediateCommand : OperationWithCallback
    {
        [Token(Token = "0x400B76E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback Callback;

        [Token(Token = "0x600CB72")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ImmediateCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB72 token=0x600CB72 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F4F")]
    private sealed class BackendQueueLogger : AbstractLogger
    {
        [Token(Token = "0x600CB73")]
        [Address(RVA = "0xAB4980", Offset = "0xAB3380", VA = "0x180AB4980")]
        public BackendQueueLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB73 token=0x600CB73 RVA=0xAB4980");
        }
    }

    [Token(Token = "0x2001F50")]
    protected class OperationWithCallback
    {
        [Token(Token = "0x400B76F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object Operation;

        [Token(Token = "0x600CB74")]
        [Address(RVA = "0xAB4A00", Offset = "0xAB3400", VA = "0x180AB4A00", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB74 token=0x600CB74 RVA=0xAB4A00");
        }

        [Token(Token = "0x600CB75")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public OperationWithCallback()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB75 token=0x600CB75 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F51")]
    private sealed class ClientProfileSettingsRequest
    {
        [Token(Token = "0x400B770")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("squadInviteRestriction")]
        public bool? SquadInviteRestriction;

        [Token(Token = "0x400B771")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [JsonProperty("memberCategory")]
        public int? MemberCategory;

        [Token(Token = "0x400B772")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("prestigeGameMode", NullValueHandling = NullValueHandling.Ignore)]
        public string PrestigeGameMode;

        [Token(Token = "0x600CB76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ClientProfileSettingsRequest()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB76 token=0x600CB76 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F52")]
    public sealed class ProfileDTO
    {
        [Token(Token = "0x400B773")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("profile")]
        public ProfileDescriptor profile;

        [Token(Token = "0x600CB77")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProfileDTO()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB77 token=0x600CB77 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001F53")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B774")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B775")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<Callback> _003C_003E9__60_0;

        [Token(Token = "0x400B776")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Callback<QueueData> _003C_003E9__72_0;

        [Token(Token = "0x400B777")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ProfileChanges, bool> _003C_003E9__73_0;

        [Token(Token = "0x400B778")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Trader, bool> _003C_003E9__166_0;

        [Token(Token = "0x400B779")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Trader, bool> _003C_003E9__168_0;

        [Token(Token = "0x400B77A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Trader, bool> _003C_003E9__170_0;

        [Token(Token = "0x400B77B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Trader, bool> _003C_003E9__176_0;

        [Token(Token = "0x400B77C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Callback<SupplyData> _003C_003E9__187_0;

        [Token(Token = "0x400B77D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Callback<TraderAssortment> _003C_003E9__188_0;

        [Token(Token = "0x400B77E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Callback<AirdropContainerData> _003C_003E9__190_0;

        [Token(Token = "0x400B77F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Callback<AirdropContainerData> _003C_003E9__191_0;

        [Token(Token = "0x400B780")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<TradingItemReference, _003C_003Ef__AnonymousType12<string, int>> _003C_003E9__193_0;

        [Token(Token = "0x400B781")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<TradingItemReference, _003C_003Ef__AnonymousType14<string, int, int>> _003C_003E9__194_0;

        [Token(Token = "0x400B782")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Callback _003C_003E9__212_2;

        [Token(Token = "0x400B783")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Callback _003C_003E9__216_0;

        [Token(Token = "0x400B784")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Callback _003C_003E9__219_0;

        [Token(Token = "0x400B785")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Callback<ClientMetricsConfig> _003C_003E9__227_0;

        [Token(Token = "0x400B786")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<CountTypeBotWave, int> _003C_003E9__234_0;

        [Token(Token = "0x400B787")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Func<CountTypeBotWave, int> _003C_003E9__234_1;

        [Token(Token = "0x400B788")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Func<ProfileDescriptor, Profile> _003C_003E9__234_2;

        [Token(Token = "0x400B789")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Callback _003C_003E9__251_1;

        [Token(Token = "0x400B78A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Callback<OtherPlayerProfileDescriptor> _003C_003E9__278_0;

        [Token(Token = "0x400B78B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Callback<ChatRoomInformation[]> _003C_003E9__279_0;

        [Token(Token = "0x400B78C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public static Callback<ChatContacts> _003C_003E9__293_0;

        [Token(Token = "0x400B78D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public static Callback<SteamFriendsResponse> _003C_003E9__302_0;

        [Token(Token = "0x400B78E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public static Func<Profile, bool> _003C_003E9__340_0;

        [Token(Token = "0x600CB78")]
        [Address(RVA = "0xAB4AC0", Offset = "0xAB34C0", VA = "0x180AB4AC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB78 token=0x600CB78 RVA=0xAB4AC0");
        }

        [Token(Token = "0x600CB79")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB79 token=0x600CB79 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB7A")]
        [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420")]
        internal void _003CSendOperationQueued_003Eb__60_0(Callback operationCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7A token=0x600CB7A RVA=0xA8F420");
        }

        [Token(Token = "0x600CB7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSendCommands_003Eb__72_0(Result<QueueData> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7B token=0x600CB7B RVA=0x6C2000");
        }

        [Token(Token = "0x600CB7C")]
        [Address(RVA = "0xAB4B60", Offset = "0xAB3560", VA = "0x180AB4B60")]
        internal bool _003CSendCallback_003Eb__73_0(ProfileChanges changes)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7C token=0x600CB7C RVA=0xAB4B60");
        }

        [Token(Token = "0x600CB7D")]
        [Address(RVA = "0xA96DD0", Offset = "0xA957D0", VA = "0x180A96DD0")]
        internal bool _003Cget_DisplayableTraders_003Eb__166_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7D token=0x600CB7D RVA=0xA96DD0");
        }

        [Token(Token = "0x600CB7E")]
        [Address(RVA = "0xA96E10", Offset = "0xA95810", VA = "0x180A96E10")]
        internal bool _003Cget_Insurers_003Eb__168_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7E token=0x600CB7E RVA=0xA96E10");
        }

        [Token(Token = "0x600CB7F")]
        [Address(RVA = "0xA96E60", Offset = "0xA95860", VA = "0x180A96E60")]
        internal bool _003Cget_Repairers_003Eb__170_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB7F token=0x600CB7F RVA=0xA96E60");
        }

        [Token(Token = "0x600CB80")]
        [Address(RVA = "0xA96EB0", Offset = "0xA958B0", VA = "0x180A96EB0")]
        internal bool _003Cget_Medic_003Eb__176_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB80 token=0x600CB80 RVA=0xA96EB0");
        }

        [Token(Token = "0x600CB81")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetSupplyData_003Eb__187_0(Result<SupplyData> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB81 token=0x600CB81 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB82")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetTraderAssortment_003Eb__188_0(Result<TraderAssortment> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB82 token=0x600CB82 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CInternalLoadLootContainerData_003Eb__190_0(Result<AirdropContainerData> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB83 token=0x600CB83 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CInternalLoadLootContainerData_003Eb__191_0(Result<AirdropContainerData> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB84 token=0x600CB84 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB85")]
        [Address(RVA = "0xAB4B70", Offset = "0xAB3570", VA = "0x180AB4B70")]
        internal _003C_003Ef__AnonymousType12<string, int> _003CConfirmPurchase_003Eb__193_0(TradingItemReference item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB85 token=0x600CB85 RVA=0xAB4B70");
        }

        [Token(Token = "0x600CB86")]
        [Address(RVA = "0xAB4C40", Offset = "0xAB3640", VA = "0x180AB4C40")]
        internal _003C_003Ef__AnonymousType14<string, int, int> _003CConfirmSell_003Eb__194_0(TradingItemReference item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB86 token=0x600CB86 RVA=0xAB4C40");
        }

        [Token(Token = "0x600CB87")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCancelMatchmaking_003Eb__212_2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB87 token=0x600CB87 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB88")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CParseMatchingResult_003Eb__216_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB88 token=0x600CB88 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CParseMatchingAbortResult_003Eb__219_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB89 token=0x600CB89 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB8A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetMetricsConfig_003Eb__227_0(Result<ClientMetricsConfig> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8A token=0x600CB8A RVA=0x6C2000");
        }

        [Token(Token = "0x600CB8B")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CLoadBots_003Eb__234_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8B token=0x600CB8B RVA=0xAB4E10");
        }

        [Token(Token = "0x600CB8C")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CLoadBots_003Eb__234_1(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8C token=0x600CB8C RVA=0xAB4E10");
        }

        [Token(Token = "0x600CB8D")]
        [Address(RVA = "0xAB4E30", Offset = "0xAB3830", VA = "0x180AB4E30")]
        internal Profile _003CLoadBots_003Eb__234_2(ProfileDescriptor descriptor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8D token=0x600CB8D RVA=0xAB4E30");
        }

        [Token(Token = "0x600CB8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CAwaitMatching_003Eb__251_1(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8E token=0x600CB8E RVA=0x6C2000");
        }

        [Token(Token = "0x600CB8F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetOtherPlayerProfile_003Eb__278_0(Result<OtherPlayerProfileDescriptor> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB8F token=0x600CB8F RVA=0x6C2000");
        }

        [Token(Token = "0x600CB90")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CChatGetDialogList_003Eb__279_0(Result<ChatRoomInformation[]> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB90 token=0x600CB90 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB91")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetFriendsList_003Eb__293_0(Result<ChatContacts> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB91 token=0x600CB91 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB92")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSyncPlatformFriends_003Eb__302_0(Result<SteamFriendsResponse> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB92 token=0x600CB92 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB93")]
        [Address(RVA = "0xAB4E90", Offset = "0xAB3890", VA = "0x180AB4E90")]
        internal bool _003CGetTutorialProfile_003Eb__340_0(Profile x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB93 token=0x600CB93 RVA=0xAB4E90");
        }
    }

    [Token(Token = "0x2001F54")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass116_0
    {
        [Token(Token = "0x400B78F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x600CB94")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass116_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB94 token=0x600CB94 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB95")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003Cget_ActivePetStatus_003Eb__0(ProfileStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB95 token=0x600CB95 RVA=0xA96F00");
        }
    }

    [Token(Token = "0x2001F55")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass186_0
    {
        [Token(Token = "0x400B790")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string traderId;

        [Token(Token = "0x600CB96")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass186_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB96 token=0x600CB96 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB97")]
        [Address(RVA = "0x9CE420", Offset = "0x9CCE20", VA = "0x1809CE420")]
        internal bool _003CEFT_002ETrading_002EITradingSession_002EGetTrader_003Eb__0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB97 token=0x600CB97 RVA=0x9CE420");
        }
    }

    [Token(Token = "0x2001F56")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass200_0
    {
        [Token(Token = "0x400B791")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> taskCompletionSource;

        [Token(Token = "0x600CB98")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass200_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB98 token=0x600CB98 RVA=0x6C2000");
        }

        [Token(Token = "0x600CB99")]
        [Address(RVA = "0xAB4EC0", Offset = "0xAB38C0", VA = "0x180AB4EC0")]
        internal void _003CCreateProfile_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB99 token=0x600CB99 RVA=0xAB4EC0");
        }
    }

    [Token(Token = "0x2001F57")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass208_0
    {
        [Token(Token = "0x400B792")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B793")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool isPet;

        [Token(Token = "0x600CB9A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass208_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9A token=0x600CB9A RVA=0x6C2000");
        }

        [Token(Token = "0x600CB9B")]
        [Address(RVA = "0xAB4F20", Offset = "0xAB3920", VA = "0x180AB4F20")]
        internal void _003CSendRefreshRequest_003Eb__0(Result<ProfileStatusData> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9B token=0x600CB9B RVA=0xAB4F20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F58")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass211_0
    {
        [Token(Token = "0x400B794")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B795")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool isPet;
    }

    [Token(Token = "0x2001F59")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass212_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001F5A")]
        private struct _003C_003CCancelMatchmaking_003Eg__CheckProfileStatus_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400B798")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400B799")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400B79A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass212_0 _003C_003E4__this;

            [Token(Token = "0x400B79B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<ProfileStatusData> _003C_003Eu__1;

            [Token(Token = "0x600CB9F")]
            [Address(RVA = "0xAB53A0", Offset = "0xAB3DA0", VA = "0x180AB53A0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9F token=0x600CB9F RVA=0xAB53A0");
            }

            [Token(Token = "0x600CBA0")]
            [Address(RVA = "0xAB59B0", Offset = "0xAB43B0", VA = "0x180AB59B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA0 token=0x600CBA0 RVA=0xAB59B0");
            }
        }

        [Token(Token = "0x400B796")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B797")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool isPet;

        [Token(Token = "0x600CB9C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass212_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9C token=0x600CB9C RVA=0x6C2000");
        }

        [Token(Token = "0x600CB9D")]
        [Address(RVA = "0xAB4F60", Offset = "0xAB3960", VA = "0x180AB4F60")]
        internal bool _003CCancelMatchmaking_003Eg__IsFinished_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9D token=0x600CB9D RVA=0xAB4F60");
        }

        [Token(Token = "0x600CB9E")]
        [Address(RVA = "0xAB51F0", Offset = "0xAB3BF0", VA = "0x180AB51F0")]
        [AsyncStateMachine(typeof(_003C_003CCancelMatchmaking_003Eg__CheckProfileStatus_007C1_003Ed))]
        internal Task _003CCancelMatchmaking_003Eg__CheckProfileStatus_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB9E token=0x600CB9E RVA=0xAB51F0");
        }
    }

    [Token(Token = "0x2001F5B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass220_0
    {
        [Token(Token = "0x400B79C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x600CBA1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass220_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA1 token=0x600CBA1 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBA2")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CGetProfileStatus_003Eb__0(ProfileStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA2 token=0x600CBA2 RVA=0xA96F00");
        }
    }

    [Token(Token = "0x2001F5C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass240_0
    {
        [Token(Token = "0x400B79D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> source;

        [Token(Token = "0x600CBA3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass240_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA3 token=0x600CBA3 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBA4")]
        [Address(RVA = "0xAB5A10", Offset = "0xAB4410", VA = "0x180AB5A10")]
        internal void _003CApplyCustomization_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA4 token=0x600CBA4 RVA=0xAB5A10");
        }
    }

    [Token(Token = "0x2001F5D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass242_0
    {
        [Token(Token = "0x400B79E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B79F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string profileId;

        [Token(Token = "0x400B7A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string nick;

        [Token(Token = "0x400B7A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback<ChangeNicknameStatus> callback;

        [Token(Token = "0x400B7A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<Profile, bool> _003C_003E9__1;

        [Token(Token = "0x600CBA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass242_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA5 token=0x600CBA5 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBA6")]
        [Address(RVA = "0xAB5A70", Offset = "0xAB4470", VA = "0x180AB5A70")]
        internal void _003CChangeNickname_003Eb__0(Result<ChangeNicknameStatus> status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA6 token=0x600CBA6 RVA=0xAB5A70");
        }

        [Token(Token = "0x600CBA7")]
        [Address(RVA = "0x9C0720", Offset = "0x9BF120", VA = "0x1809C0720")]
        internal bool _003CChangeNickname_003Eb__1(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA7 token=0x600CBA7 RVA=0x9C0720");
        }
    }

    [Token(Token = "0x2001F5E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass247_0
    {
        [Token(Token = "0x400B7A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<MatchingData> completionSource;

        [Token(Token = "0x600CBA8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass247_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA8 token=0x600CBA8 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBA9")]
        [Address(RVA = "0xAB5C50", Offset = "0xAB4650", VA = "0x180AB5C50")]
        internal void _003CStartMatching_003Eb__0(Result<MatchingData> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBA9 token=0x600CBA9 RVA=0xAB5C50");
        }
    }

    [Token(Token = "0x2001F5F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass250_0
    {
        [Token(Token = "0x400B7A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> source;

        [Token(Token = "0x400B7A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool isPet;

        [Token(Token = "0x600CBAA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass250_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAA token=0x600CBAA RVA=0x6C2000");
        }

        [Token(Token = "0x600CBAB")]
        [Address(RVA = "0xAB5E10", Offset = "0xAB4810", VA = "0x180AB5E10")]
        internal void _003CCancelGameSearching_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAB token=0x600CBAB RVA=0xAB5E10");
        }
    }

    [Token(Token = "0x2001F60")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass251_0
    {
        [Token(Token = "0x400B7A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool isPet;

        [Token(Token = "0x400B7A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<MatchingData> callback;

        [Token(Token = "0x400B7AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TaskCompletionSource<Result<int>> taskSource;

        [Token(Token = "0x600CBAC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass251_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAC token=0x600CBAC RVA=0x6C2000");
        }

        [Token(Token = "0x600CBAD")]
        [Address(RVA = "0xAB5EB0", Offset = "0xAB48B0", VA = "0x180AB5EB0")]
        internal void _003CAwaitMatching_003Eb__0(Result<ProfileStatusData> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAD token=0x600CBAD RVA=0xAB5EB0");
        }
    }

    [Token(Token = "0x2001F61")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass252_0
    {
        [Token(Token = "0x400B7AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IResult result;

        [Token(Token = "0x600CBAE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass252_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAE token=0x600CBAE RVA=0x6C2000");
        }

        [Token(Token = "0x600CBAF")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        internal void _003CAbortMatchingAsync_003Eb__0(IResult value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBAF token=0x600CBAF RVA=0x700780");
        }
    }

    [Token(Token = "0x2001F62")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass274_0
    {
        [Token(Token = "0x400B7AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string id;

        [Token(Token = "0x400B7AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EReportType reportType;

        [Token(Token = "0x400B7AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback callback;

        [Token(Token = "0x600CBB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass274_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB0 token=0x600CBB0 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBB1")]
        [Address(RVA = "0xAB64B0", Offset = "0xAB4EB0", VA = "0x180AB64B0")]
        internal void _003CSendReport_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB1 token=0x600CBB1 RVA=0xAB64B0");
        }
    }

    [Token(Token = "0x2001F63")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass277_0
    {
        [Token(Token = "0x400B7B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback<ChatServerState[]> callback;

        [Token(Token = "0x600CBB2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass277_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB2 token=0x600CBB2 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBB3")]
        [Address(RVA = "0xAB65E0", Offset = "0xAB4FE0", VA = "0x180AB65E0")]
        internal void _003CGetChatServers_003Eb__0(Result<ChatServerState[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB3 token=0x600CBB3 RVA=0xAB65E0");
        }
    }

    [Token(Token = "0x2001F64")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass326_0
    {
        [Token(Token = "0x400B7B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<bool> completion;

        [Token(Token = "0x600CBB4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass326_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB4 token=0x600CBB4 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBB5")]
        [Address(RVA = "0xAB66C0", Offset = "0xAB50C0", VA = "0x180AB66C0")]
        internal void _003COnHttpTransportLost_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB5 token=0x600CBB5 RVA=0xAB66C0");
        }
    }

    [Token(Token = "0x2001F65")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass329_0
    {
        [Token(Token = "0x400B7B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EBackendErrorCode errorCode;

        [Token(Token = "0x400B7B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string errorMessage;

        [Token(Token = "0x600CBB6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass329_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB6 token=0x600CBB6 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBB7")]
        [Address(RVA = "0xAB6740", Offset = "0xAB5140", VA = "0x180AB6740")]
        internal void _003COnSessionErrorHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB7 token=0x600CBB7 RVA=0xAB6740");
        }
    }

    [Token(Token = "0x2001F66")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x400B7B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public QueuedCommand queuedOperation;

        [Token(Token = "0x400B7B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int generation;

        [Token(Token = "0x600CBB8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB8 token=0x600CBB8 RVA=0x6C2000");
        }

        [Token(Token = "0x600CBB9")]
        [Address(RVA = "0xAB6790", Offset = "0xAB5190", VA = "0x180AB6790")]
        internal void _003CReadWaitingQueue_003Eb__0(IResult executeResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBB9 token=0x600CBB9 RVA=0xAB6790");
        }
    }

    [Token(Token = "0x2001F67")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_0
    {
        [Token(Token = "0x400B7BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object[] commandsToSend;

        [Token(Token = "0x600CBBA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBA token=0x600CBBA RVA=0x6C2000");
        }

        [Token(Token = "0x600CBBB")]
        [Address(RVA = "0xAB6A90", Offset = "0xAB5490", VA = "0x180AB6A90")]
        internal bool _003CSendCallback_003Eb__1(InventoryWarning warning)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBB token=0x600CBBB RVA=0xAB6A90");
        }

        [Token(Token = "0x600CBBC")]
        [Address(RVA = "0xAB6AD0", Offset = "0xAB54D0", VA = "0x180AB6AD0")]
        internal bool _003CSendCallback_003Eb__2(InventoryWarning warning)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBC token=0x600CBBC RVA=0xAB6AD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F68")]
    [CompilerGenerated]
    private struct _003CAbortMatchingAsync_003Ed__252 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B7BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B7BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass252_0 _003C_003E8__1;

        [Token(Token = "0x400B7C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CBBD")]
        [Address(RVA = "0xAB6B00", Offset = "0xAB5500", VA = "0x180AB6B00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBD token=0x600CBBD RVA=0xAB6B00");
        }

        [Token(Token = "0x600CBBE")]
        [Address(RVA = "0xAB6FA0", Offset = "0xAB59A0", VA = "0x180AB6FA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBE token=0x600CBBE RVA=0xAB6FA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F69")]
    [CompilerGenerated]
    private struct _003CCancelMatchmaking_003Ed__212 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B7C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B7C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass212_0 _003C_003E8__1;

        [Token(Token = "0x400B7C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CBBF")]
        [Address(RVA = "0xAB7000", Offset = "0xAB5A00", VA = "0x180AB7000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBBF token=0x600CBBF RVA=0xAB7000");
        }

        [Token(Token = "0x600CBC0")]
        [Address(RVA = "0xAB79D0", Offset = "0xAB63D0", VA = "0x180AB79D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC0 token=0x600CBC0 RVA=0xAB79D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6A")]
    [CompilerGenerated]
    private struct _003CChatDeleteAllMessages_003Ed__307 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B7C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string dialogId;

        [Token(Token = "0x400B7CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CBC1")]
        [Address(RVA = "0xAB7A30", Offset = "0xAB6430", VA = "0x180AB7A30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC1 token=0x600CBC1 RVA=0xAB7A30");
        }

        [Token(Token = "0x600CBC2")]
        [Address(RVA = "0xAB7F70", Offset = "0xAB6970", VA = "0x180AB7F70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC2 token=0x600CBC2 RVA=0xAB7F70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6B")]
    [CompilerGenerated]
    private struct _003CChatGetDialogList_003Ed__279 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ChatRoomInformation[]>> _003C_003Et__builder;

        [Token(Token = "0x400B7CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int limit;

        [Token(Token = "0x400B7D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int offset;

        [Token(Token = "0x400B7D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<ChatRoomInformation[]>> _003C_003Eu__1;

        [Token(Token = "0x600CBC3")]
        [Address(RVA = "0xAB7FE0", Offset = "0xAB69E0", VA = "0x180AB7FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC3 token=0x600CBC3 RVA=0xAB7FE0");
        }

        [Token(Token = "0x600CBC4")]
        [Address(RVA = "0xAB8700", Offset = "0xAB7100", VA = "0x180AB8700", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC4 token=0x600CBC4 RVA=0xAB8700");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6C")]
    [CompilerGenerated]
    private struct _003CDeleteDialog_003Ed__308 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B7D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string dialogId;

        [Token(Token = "0x400B7D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CBC5")]
        [Address(RVA = "0xAB8770", Offset = "0xAB7170", VA = "0x180AB8770", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC5 token=0x600CBC5 RVA=0xAB8770");
        }

        [Token(Token = "0x600CBC6")]
        [Address(RVA = "0xAB8CB0", Offset = "0xAB76B0", VA = "0x180AB8CB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC6 token=0x600CBC6 RVA=0xAB8CB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6D")]
    [CompilerGenerated]
    private struct _003CDestroy_003Ed__342 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B7D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CBC7")]
        [Address(RVA = "0xAB8D20", Offset = "0xAB7720", VA = "0x180AB8D20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC7 token=0x600CBC7 RVA=0xAB8D20");
        }

        [Token(Token = "0x600CBC8")]
        [Address(RVA = "0xAB9580", Offset = "0xAB7F80", VA = "0x180AB9580", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC8 token=0x600CBC8 RVA=0xAB9580");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6E")]
    [CompilerGenerated]
    private struct _003CDownloadTexture2D_003Ed__238 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<Texture2D>> _003C_003Et__builder;

        [Token(Token = "0x400B7DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string url;

        [Token(Token = "0x400B7DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Result<Texture2D> _003Cresult_003E5__2;

        [Token(Token = "0x400B7DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private UnityWebRequest _003Cuwr_003E5__3;

        [Token(Token = "0x400B7E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CBC9")]
        [Address(RVA = "0xAB95E0", Offset = "0xAB7FE0", VA = "0x180AB95E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBC9 token=0x600CBC9 RVA=0xAB95E0");
        }

        [Token(Token = "0x600CBCA")]
        [Address(RVA = "0xABA170", Offset = "0xAB8B70", VA = "0x180ABA170", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCA token=0x600CBCA RVA=0xABA170");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F6F")]
    [CompilerGenerated]
    private struct _003CGetAllCustomizations_003Ed__232 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Dictionary<MongoID, BaseCustomizationItem>> _003C_003Et__builder;

        [Token(Token = "0x400B7E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<MongoID, BaseCustomizationItem> returnInCaseOfCache;

        [Token(Token = "0x400B7E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Dictionary<MongoID, BaseCustomizationItem>> _003C_003Eu__1;

        [Token(Token = "0x600CBCB")]
        [Address(RVA = "0xABA1E0", Offset = "0xAB8BE0", VA = "0x180ABA1E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCB token=0x600CBCB RVA=0xABA1E0");
        }

        [Token(Token = "0x600CBCC")]
        [Address(RVA = "0xABA720", Offset = "0xAB9120", VA = "0x180ABA720", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCC token=0x600CBCC RVA=0xABA720");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F70")]
    [CompilerGenerated]
    private struct _003CGetAvailableCustomizationsStorage_003Ed__233 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<AvailableCustomizationsResponse> _003C_003Et__builder;

        [Token(Token = "0x400B7E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<AvailableCustomizationsResponse> _003C_003Eu__1;

        [Token(Token = "0x600CBCD")]
        [Address(RVA = "0xABA790", Offset = "0xAB9190", VA = "0x180ABA790", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCD token=0x600CBCD RVA=0xABA790");
        }

        [Token(Token = "0x600CBCE")]
        [Address(RVA = "0xABABE0", Offset = "0xAB95E0", VA = "0x180ABABE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCE token=0x600CBCE RVA=0xABABE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F71")]
    [CompilerGenerated]
    private struct _003CGetFriendsList_003Ed__293 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ChatContacts>> _003C_003Et__builder;

        [Token(Token = "0x400B7EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<ChatContacts>> _003C_003Eu__1;

        [Token(Token = "0x600CBCF")]
        [Address(RVA = "0xABAC50", Offset = "0xAB9650", VA = "0x180ABAC50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBCF token=0x600CBCF RVA=0xABAC50");
        }

        [Token(Token = "0x600CBD0")]
        [Address(RVA = "0xABB2E0", Offset = "0xAB9CE0", VA = "0x180ABB2E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD0 token=0x600CBD0 RVA=0xABB2E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F72")]
    [CompilerGenerated]
    private struct _003CGetLocalization_003Ed__204 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

        [Token(Token = "0x400B7F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string locale;

        [Token(Token = "0x400B7F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Dictionary<string, string>> _003C_003Eu__1;

        [Token(Token = "0x600CBD1")]
        [Address(RVA = "0xABB350", Offset = "0xAB9D50", VA = "0x180ABB350", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD1 token=0x600CBD1 RVA=0xABB350");
        }

        [Token(Token = "0x600CBD2")]
        [Address(RVA = "0xABB820", Offset = "0xABA220", VA = "0x180ABB820", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD2 token=0x600CBD2 RVA=0xABB820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F73")]
    [CompilerGenerated]
    private struct _003CGetMetricsConfig_003Ed__227 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ClientMetricsConfig> _003C_003Et__builder;

        [Token(Token = "0x400B7F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<ClientMetricsConfig>> _003C_003Eu__1;

        [Token(Token = "0x600CBD3")]
        [Address(RVA = "0xABB890", Offset = "0xABA290", VA = "0x180ABB890", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD3 token=0x600CBD3 RVA=0xABB890");
        }

        [Token(Token = "0x600CBD4")]
        [Address(RVA = "0xABBF10", Offset = "0xABA910", VA = "0x180ABBF10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD4 token=0x600CBD4 RVA=0xABBF10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F74")]
    [CompilerGenerated]
    private struct _003CGetTutorialProfile_003Ed__340 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile> _003C_003Et__builder;

        [Token(Token = "0x400B7F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ProfileDTO> _003C_003Eu__1;

        [Token(Token = "0x600CBD5")]
        [Address(RVA = "0xABBF80", Offset = "0xABA980", VA = "0x180ABBF80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD5 token=0x600CBD5 RVA=0xABBF80");
        }

        [Token(Token = "0x600CBD6")]
        [Address(RVA = "0xABC830", Offset = "0xABB230", VA = "0x180ABC830", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD6 token=0x600CBD6 RVA=0xABC830");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F75")]
    [CompilerGenerated]
    private struct _003CLoadBots_003Ed__234 : IAsyncStateMachine
    {
        [Token(Token = "0x400B7FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B7FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile[]> _003C_003Et__builder;

        [Token(Token = "0x400B7FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<CountTypeBotWave> conditions;

        [Token(Token = "0x400B7FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B7FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<ProfileDescriptor[]> _003C_003Eu__1;

        [Token(Token = "0x600CBD7")]
        [Address(RVA = "0xABC8A0", Offset = "0xABB2A0", VA = "0x180ABC8A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD7 token=0x600CBD7 RVA=0xABC8A0");
        }

        [Token(Token = "0x600CBD8")]
        [Address(RVA = "0xABD400", Offset = "0xABBE00", VA = "0x180ABD400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD8 token=0x600CBD8 RVA=0xABD400");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F76")]
    [CompilerGenerated]
    private struct _003CLoadTexture_003Ed__239 : IAsyncStateMachine
    {
        [Token(Token = "0x400B800")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B801")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<Texture2D>> _003C_003Et__builder;

        [Token(Token = "0x400B802")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string url;

        [Token(Token = "0x400B803")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<Texture2D>> _003C_003Eu__1;

        [Token(Token = "0x600CBD9")]
        [Address(RVA = "0xABD470", Offset = "0xABBE70", VA = "0x180ABD470", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBD9 token=0x600CBD9 RVA=0xABD470");
        }

        [Token(Token = "0x600CBDA")]
        [Address(RVA = "0xABD7B0", Offset = "0xABC1B0", VA = "0x180ABD7B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDA token=0x600CBDA RVA=0xABD7B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F77")]
    [CompilerGenerated]
    private struct _003CLoadTextureMain_003Ed__236 : IAsyncStateMachine
    {
        [Token(Token = "0x400B804")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B805")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

        [Token(Token = "0x400B806")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B807")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string url;

        [Token(Token = "0x400B808")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Texture2D> _003C_003Eu__1;

        [Token(Token = "0x600CBDB")]
        [Address(RVA = "0xABD820", Offset = "0xABC220", VA = "0x180ABD820", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDB token=0x600CBDB RVA=0xABD820");
        }

        [Token(Token = "0x600CBDC")]
        [Address(RVA = "0xABDB00", Offset = "0xABC500", VA = "0x180ABDB00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDC token=0x600CBDC RVA=0xABDB00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F78")]
    [CompilerGenerated]
    private struct _003CLoadTextureWithCache_003Ed__237 : IAsyncStateMachine
    {
        [Token(Token = "0x400B809")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B80A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

        [Token(Token = "0x400B80B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string url;

        [Token(Token = "0x400B80C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string baseUrl;

        [Token(Token = "0x400B80D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string _003CdiskPath_003E5__2;

        [Token(Token = "0x400B80E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Result<Texture2D>> _003C_003Eu__1;

        [Token(Token = "0x600CBDD")]
        [Address(RVA = "0xABDB70", Offset = "0xABC570", VA = "0x180ABDB70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDD token=0x600CBDD RVA=0xABDB70");
        }

        [Token(Token = "0x600CBDE")]
        [Address(RVA = "0xABE5E0", Offset = "0xABCFE0", VA = "0x180ABE5E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDE token=0x600CBDE RVA=0xABE5E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F79")]
    [CompilerGenerated]
    private struct _003CProbeBackendOnce_003Ed__324 : IAsyncStateMachine
    {
        [Token(Token = "0x400B80F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B810")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B811")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B812")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<object>> _003C_003Eu__1;

        [Token(Token = "0x600CBDF")]
        [Address(RVA = "0xABE650", Offset = "0xABD050", VA = "0x180ABE650", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBDF token=0x600CBDF RVA=0xABE650");
        }

        [Token(Token = "0x600CBE0")]
        [Address(RVA = "0xABEB30", Offset = "0xABD530", VA = "0x180ABEB30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE0 token=0x600CBE0 RVA=0xABEB30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7A")]
    [CompilerGenerated]
    private struct _003CRetryAfterCaptcha_003Ed__68 : IAsyncStateMachine
    {
        [Token(Token = "0x400B813")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B814")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B815")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B816")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ImmediateCommand command;

        [Token(Token = "0x400B817")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int generation;

        [Token(Token = "0x400B818")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task<Result<ECaptchaResult>> _003Crequest_003E5__2;

        [Token(Token = "0x400B819")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B81A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<ECaptchaResult>> _003C_003Eu__2;

        [Token(Token = "0x600CBE1")]
        [Address(RVA = "0xABEBA0", Offset = "0xABD5A0", VA = "0x180ABEBA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE1 token=0x600CBE1 RVA=0xABEBA0");
        }

        [Token(Token = "0x600CBE2")]
        [Address(RVA = "0xABF870", Offset = "0xABE270", VA = "0x180ABF870", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE2 token=0x600CBE2 RVA=0xABF870");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7B")]
    [CompilerGenerated]
    private struct _003CSendCommands_003Ed__72 : IAsyncStateMachine
    {
        [Token(Token = "0x400B81B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B81C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B81D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B81E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int generation;

        [Token(Token = "0x400B81F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private object[] _003CcommandsToSend_003E5__2;

        [Token(Token = "0x400B820")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B821")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Result<QueueData>> _003C_003Eu__2;

        [Token(Token = "0x600CBE3")]
        [Address(RVA = "0xABF8D0", Offset = "0xABE2D0", VA = "0x180ABF8D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE3 token=0x600CBE3 RVA=0xABF8D0");
        }

        [Token(Token = "0x600CBE4")]
        [Address(RVA = "0xAC08F0", Offset = "0xABF2F0", VA = "0x180AC08F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE4 token=0x600CBE4 RVA=0xAC08F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7C")]
    [CompilerGenerated]
    private struct _003CSendExitMatchRequestTask_003Ed__223 : IAsyncStateMachine
    {
        [Token(Token = "0x400B822")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B823")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B824")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B825")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback callback;

        [Token(Token = "0x400B826")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CBE5")]
        [Address(RVA = "0xAC0950", Offset = "0xABF350", VA = "0x180AC0950", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE5 token=0x600CBE5 RVA=0xAC0950");
        }

        [Token(Token = "0x600CBE6")]
        [Address(RVA = "0xAC0D80", Offset = "0xABF780", VA = "0x180AC0D80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE6 token=0x600CBE6 RVA=0xAC0D80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7D")]
    [CompilerGenerated]
    private struct _003CStartMatching_003Ed__247 : IAsyncStateMachine
    {
        [Token(Token = "0x400B827")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B828")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<MatchingData> _003C_003Et__builder;

        [Token(Token = "0x400B829")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B82A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B82B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string locationId;

        [Token(Token = "0x400B82C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EDateTime dateTime;

        [Token(Token = "0x400B82D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string keyId;

        [Token(Token = "0x400B82E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Action<int> estimateTimeSetter;

        [Token(Token = "0x400B82F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private _003C_003Ec__DisplayClass247_0 _003C_003E8__1;

        [Token(Token = "0x400B830")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Result<int>> _003C_003Eu__1;

        [Token(Token = "0x400B831")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<MatchingData> _003C_003Eu__2;

        [Token(Token = "0x600CBE7")]
        [Address(RVA = "0xAC0DE0", Offset = "0xABF7E0", VA = "0x180AC0DE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE7 token=0x600CBE7 RVA=0xAC0DE0");
        }

        [Token(Token = "0x600CBE8")]
        [Address(RVA = "0xAC1660", Offset = "0xAC0060", VA = "0x180AC1660", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE8 token=0x600CBE8 RVA=0xAC1660");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7E")]
    [CompilerGenerated]
    private struct _003CSyncPlatformFriends_003Ed__302 : IAsyncStateMachine
    {
        [Token(Token = "0x400B832")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B833")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<SteamFriendsResponse>> _003C_003Et__builder;

        [Token(Token = "0x400B834")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B835")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELinkedPlatform platform;

        [Token(Token = "0x400B836")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<SteamFriendsResponse>> _003C_003Eu__1;

        [Token(Token = "0x600CBE9")]
        [Address(RVA = "0xAC16D0", Offset = "0xAC00D0", VA = "0x180AC16D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBE9 token=0x600CBE9 RVA=0xAC16D0");
        }

        [Token(Token = "0x600CBEA")]
        [Address(RVA = "0xAC1DA0", Offset = "0xAC07A0", VA = "0x180AC1DA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBEA token=0x600CBEA RVA=0xAC1DA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F7F")]
    [CompilerGenerated]
    private struct _003CTryWaitForAppropriateStatus_003Ed__210 : IAsyncStateMachine
    {
        [Token(Token = "0x400B837")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B838")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B839")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B83A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B83B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CBEB")]
        [Address(RVA = "0xAC1E10", Offset = "0xAC0810", VA = "0x180AC1E10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBEB token=0x600CBEB RVA=0xAC1E10");
        }

        [Token(Token = "0x600CBEC")]
        [Address(RVA = "0xAC2480", Offset = "0xAC0E80", VA = "0x180AC2480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBEC token=0x600CBEC RVA=0xAC2480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F80")]
    [CompilerGenerated]
    private struct _003CWaitForAppropriateStatus_003Ed__211 : IAsyncStateMachine
    {
        [Token(Token = "0x400B83C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B83D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B83E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B83F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B840")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass211_0 _003C_003E8__1;

        [Token(Token = "0x400B841")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003CtimeOutAccumulator_003E5__2;

        [Token(Token = "0x400B842")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B843")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<ProfileStatusData> _003C_003Eu__2;

        [Token(Token = "0x600CBED")]
        [Address(RVA = "0xAC24E0", Offset = "0xAC0EE0", VA = "0x180AC24E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBED token=0x600CBED RVA=0xAC24E0");
        }

        [Token(Token = "0x600CBEE")]
        [Address(RVA = "0xAC2DB0", Offset = "0xAC17B0", VA = "0x180AC2DB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBEE token=0x600CBEE RVA=0xAC2DB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F81")]
    [CompilerGenerated]
    private struct _003CWaitForProfileStatus_003Ed__206 : IAsyncStateMachine
    {
        [Token(Token = "0x400B844")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B845")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B846")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B847")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B848")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public EProfileStatus interruptStatus;

        [Token(Token = "0x400B849")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EProfileStatus status;

        [Token(Token = "0x400B84A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<ProfileStatusData> _003C_003Eu__1;

        [Token(Token = "0x600CBEF")]
        [Address(RVA = "0xAC2E10", Offset = "0xAC1810", VA = "0x180AC2E10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBEF token=0x600CBEF RVA=0xAC2E10");
        }

        [Token(Token = "0x600CBF0")]
        [Address(RVA = "0xAC3350", Offset = "0xAC1D50", VA = "0x180AC3350", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CBF0 token=0x600CBF0 RVA=0xAC3350");
        }
    }

    [Token(Token = "0x400B718")]
    private const int COMMAND_BATCH_THRESHOLD = 50;

    [Token(Token = "0x400B719")]
    private const float COMMAND_BATCH_INTERVAL_SECONDS = 60f;

    [Token(Token = "0x400B71A")]
    private const int ITEMS_MOVING_TM = 6;

    [Token(Token = "0x400B71B")]
    private const int ITEMS_MOVING_RELOAD = 9;

    [Token(Token = "0x400B71C")]
    private const string INSUFFICIENT_NUMBER_IN_STOCK = "Trading/InsufficientNumberOfItemsInStock{}{}";

    [Token(Token = "0x400B71D")]
    private const string BASE_INVENTORY_ERROR_TEXT = "Error: Inventory queue failed on the following commands";

    [Token(Token = "0x400B71E")]
    private const string PURCHASE_ITEM_IS_OUT_OF_STOCK = "Item is out of stock";

    [Token(Token = "0x400B71F")]
    private const string OFFER_NOT_FOUND_WARNING = "Request error: 1503 - Offer not found 1503";

    [Token(Token = "0x400B720")]
    private const string EXAMINATION_FAILED_WARNING = "Warnings/Inventory/ExaminationFailed";

    [Token(Token = "0x400B721")]
    private const string PRICE_CHANGED_WARNING = "Price changed error";

    [Token(Token = "0x400B722")]
    private const string NOT_ENOUGH_SPACE_IN_STASH = "Warnings/Inventory/NotEnoughSpaceInStash";

    [Token(Token = "0x400B723")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<int, string> m_InventoryErrorHappened;

    [Token(Token = "0x400B724")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_ProfileRecoveryRequired;

    [Token(Token = "0x400B725")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<IInventoryWarning> m_InventoryWarningHappened;

    [Token(Token = "0x400B726")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _lastSentTime;

    [Token(Token = "0x400B727")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly BackendQueueLogger _queueLogger;

    [Token(Token = "0x400B728")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Queue<OperationWithCallback> _incomingOperations;

    [Token(Token = "0x400B729")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private OperationWithCallback _waitingOperation;

    [Token(Token = "0x400B72A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private QueuedCommand _executingOperation;

    [Token(Token = "0x400B72B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly List<object> _unsentCommands;

    [Token(Token = "0x400B72C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private TaskCompletionSource<IResult> _flushingJobCompletionSource;

    [Token(Token = "0x400B72D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private int _queueGeneration;

    [Token(Token = "0x400B72E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private bool _acceptRecoveryOperations;

    [Token(Token = "0x400B72F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private ICaptchaHandler _captchaHandler;

    [Token(Token = "0x400B730")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly List<ImmediateCommand> _captchaOperations;

    [Token(Token = "0x400B731")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private CancellationTokenSource _captchaCancellation;

    [Token(Token = "0x400B732")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly Dictionary<string, IProfileUpdatesHandler> _profileUpdaters;

    [Token(Token = "0x400B733")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    protected SemaphoreSlim _itemsMovingSemaphore;

    [Token(Token = "0x400B734")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private Action<MongoID> ExamineRequestFailed__BackingField;

    [Token(Token = "0x400B735")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private bool IsFlushing__BackingField;

    [Token(Token = "0x400B736")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    [CompilerGenerated]
    private EOperationQueueStatus QueueStatus__BackingField;

    [Token(Token = "0x400B737")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<EBackendErrorCode, string> m_OnSessionError;

    [Token(Token = "0x400B738")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    protected BackendUrls _backendUrls;

    [Token(Token = "0x400B739")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    protected DateTime _startingDateTime;

    [Token(Token = "0x400B73A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private Task _waitForStatusChanged;

    [Token(Token = "0x400B73B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private CancellationTokenSource _keepAliveCTS;

    [Token(Token = "0x400B73C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    protected int _pinging;

    [Token(Token = "0x400B73D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly Dictionary<string, HashSet<EReportType>> _reportedProfiles;

    [Token(Token = "0x400B73E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Callback<ProfileStatus[]> _refreshCallback;

    [Token(Token = "0x400B73F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Callback<MatchingData> _matchStartCallback;

    [Token(Token = "0x400B740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    protected Callback _matchAbortCallback;

    [Token(Token = "0x400B741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Task _matchingCancellationTask;

    [Token(Token = "0x400B742")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    protected readonly List<Trader> _traders;

    [Token(Token = "0x400B743")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private readonly GameModeDescriptor GameModeDescriptor__BackingField;

    [Token(Token = "0x400B744")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private readonly BindableEvent QueueStatusChanged__BackingField;

    [Token(Token = "0x400B745")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private Profile[] AllProfiles__BackingField;

    [Token(Token = "0x400B746")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Profile _profile;

    [Token(Token = "0x400B747")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private CountersCollection OverallAccountStats__BackingField;

    [Token(Token = "0x400B748")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private ProfileStatus[] AllProfileStatus__BackingField;

    [Token(Token = "0x400B749")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private GlobalConfigurationResponse BackEndConfig__BackingField;

    [Token(Token = "0x400B74A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private readonly SocialNetwork SocialNetwork__BackingField;

    [Token(Token = "0x400B74B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private ChatServerState[] ChatServers__BackingField;

    [Token(Token = "0x400B74C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private readonly ELinkedPlatform[] LinkedPlatforms__BackingField;

    [Token(Token = "0x400B74D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private GameServerPing[] GameServers__BackingField;

    [Token(Token = "0x400B74E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private bool LimitedServersAvailability__BackingField;

    [Token(Token = "0x400B74F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    [CompilerGenerated]
    private PlayerVisualRepresentation LastPlayerState__BackingField;

    [Token(Token = "0x400B750")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    [CompilerGenerated]
    private ProfileStats LastPlayerStats__BackingField;

    [Token(Token = "0x400B751")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [CompilerGenerated]
    private long TotalInGameTime__BackingField;

    [Token(Token = "0x400B752")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [CompilerGenerated]
    private bool ReportAvailable__BackingField;

    [Token(Token = "0x400B753")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    [CompilerGenerated]
    private Dictionary<EGame, bool> PurchasedGames__BackingField;

    [Token(Token = "0x400B754")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    [CompilerGenerated]
    private bool IsGameSynced__BackingField;

    [Token(Token = "0x400B755")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    [CompilerGenerated]
    private InsuranceCompany InsuranceCompany__BackingField;

    [Token(Token = "0x400B756")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    [CompilerGenerated]
    private LocationSettings LocationSettings__BackingField;

    [Token(Token = "0x400B757")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly TimeSpan MatchingAbortRetryInterval;

    [Token(Token = "0x400B758")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [CompilerGenerated]
    private Action m_OnTransportLost;

    [Token(Token = "0x400B759")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [CompilerGenerated]
    private Action m_OnTransportRestored;

    [Token(Token = "0x400B75A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private readonly object _transportRecoveryLock;

    [Token(Token = "0x400B75B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private TaskCompletionSource<bool> _transportRestoreCompletion;

    [Token(Token = "0x400B75C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private bool _transportRecoveryStopped;

    [Token(Token = "0x400B75D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private Task<bool> _probeTask;

    [Token(Token = "0x400B75E")]
    private const int CONNECTION_PROBE_TIMEOUT_SECONDS = 5;

    [Token(Token = "0x17001D89")]
    public Action<MongoID> ExamineRequestFailed
    {
        [Token(Token = "0x600CA77")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "34")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA77 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExamineRequestFailed__BackingField;
        }
        [Token(Token = "0x600CA78")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0", Slot = "35")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA78 token=0x600CA78 RVA=0x722DF0"); }
    }

    [Token(Token = "0x17001D8A")]
    public bool IsFlushing
    {
        [Token(Token = "0x600CA79")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA79 nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFlushing__BackingField;
        }
        [Token(Token = "0x600CA7A")]
        [Address(RVA = "0xA991B0", Offset = "0xA97BB0", VA = "0x180A991B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CA7A nativeRVA=0xA991B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFlushing__BackingField = value;
        }
    }

    [Token(Token = "0x17001D8B")]
    public EOperationQueueStatus QueueStatus
    {
        [Token(Token = "0x600CA7B")]
        [Address(RVA = "0x729AD0", Offset = "0x7284D0", VA = "0x180729AD0", Slot = "37")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA7B nativeRVA=0x729AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QueueStatus__BackingField;
        }
        [Token(Token = "0x600CA7C")]
        [Address(RVA = "0x729AE0", Offset = "0x7284E0", VA = "0x180729AE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CA7C nativeRVA=0x729AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.QueueStatus__BackingField = value;
        }
    }

    [Token(Token = "0x17001D8C")]
    public int InventoryGeneration
    {
        [Token(Token = "0x600CA7D")]
        [Address(RVA = "0x7298F0", Offset = "0x7282F0", VA = "0x1807298F0", Slot = "38")]
        get
        {
            // Reimplemented token=0x0600CA7D nativeRVA=0x7298F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._queueGeneration;
        }
    }

    [Token(Token = "0x17001D8D")]
    public EGameMode GameMode
    {
        [Token(Token = "0x600CA97")]
        [Address(RVA = "0xA9CDF0", Offset = "0xA9B7F0", VA = "0x180A9CDF0", Slot = "53")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA97 token=0x600CA97 RVA=0xA9CDF0"); }
    }

    [Token(Token = "0x17001D8E")]
    public GameModeDescriptor GameModeDescriptor
    {
        [Token(Token = "0x600CA98")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0", Slot = "54")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA98 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameModeDescriptor__BackingField;
        }
    }

    [Token(Token = "0x17001D8F")]
    public BindableEvent QueueStatusChanged
    {
        [Token(Token = "0x600CA99")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "55")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA99 nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QueueStatusChanged__BackingField;
        }
    }

    [Token(Token = "0x17001D90")]
    public Profile[] AllProfiles
    {
        [Token(Token = "0x600CA9A")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "56")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA9A nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllProfiles__BackingField;
        }
        [Token(Token = "0x600CA9B")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA9B token=0x600CA9B RVA=0x8096A0"); }
    }

    [Token(Token = "0x17001D91")]
    public Profile Profile
    {
        [Token(Token = "0x600CA9C")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "57")]
        get
        {
            // Reimplemented token=0x0600CA9C nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profile;
        }
        [Token(Token = "0x600CA9D")]
        [Address(RVA = "0xA9CE10", Offset = "0xA9B810", VA = "0x180A9CE10")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA9D token=0x600CA9D RVA=0xA9CE10"); }
    }

    [Token(Token = "0x17001D92")]
    public CountersCollection OverallAccountStats
    {
        [Token(Token = "0x600CA9E")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "58")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA9E nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OverallAccountStats__BackingField;
        }
        [Token(Token = "0x600CA9F")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA9F token=0x600CA9F RVA=0x809780"); }
    }

    [Token(Token = "0x17001D93")]
    public ProfileStatus[] AllProfileStatus
    {
        [Token(Token = "0x600CAA0")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0", Slot = "59")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA0 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllProfileStatus__BackingField;
        }
        [Token(Token = "0x600CAA1")]
        [Address(RVA = "0x8097F0", Offset = "0x8081F0", VA = "0x1808097F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAA1 token=0x600CAA1 RVA=0x8097F0"); }
    }

    [Token(Token = "0x17001D94")]
    public ProfileStatus ActivePetStatus
    {
        [Token(Token = "0x600CAA2")]
        [Address(RVA = "0xA9CF40", Offset = "0xA9B940", VA = "0x180A9CF40", Slot = "60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAA2 token=0x600CAA2 RVA=0xA9CF40"); }
    }

    [Token(Token = "0x17001D95")]
    public GlobalConfigurationResponse BackEndConfig
    {
        [Token(Token = "0x600CAA3")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0", Slot = "61")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA3 nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackEndConfig__BackingField;
        }
        [Token(Token = "0x600CAA4")]
        [Address(RVA = "0x809850", Offset = "0x808250", VA = "0x180809850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAA4 token=0x600CAA4 RVA=0x809850"); }
    }

    [Token(Token = "0x17001D96")]
    public SocialNetwork SocialNetwork
    {
        [Token(Token = "0x600CAA5")]
        [Address(RVA = "0x8098B0", Offset = "0x8082B0", VA = "0x1808098B0", Slot = "62")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA5 nativeRVA=0x8098B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SocialNetwork__BackingField;
        }
    }

    [Token(Token = "0x17001D97")]
    public ChatServerState[] ChatServers
    {
        [Token(Token = "0x600CAA6")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920", Slot = "63")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA6 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChatServers__BackingField;
        }
        [Token(Token = "0x600CAA7")]
        [Address(RVA = "0x809930", Offset = "0x808330", VA = "0x180809930")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAA7 token=0x600CAA7 RVA=0x809930"); }
    }

    [Token(Token = "0x17001D98")]
    public ELinkedPlatform[] LinkedPlatforms
    {
        [Token(Token = "0x600CAA8")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990", Slot = "64")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA8 nativeRVA=0x809990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LinkedPlatforms__BackingField;
        }
    }

    [Token(Token = "0x17001D99")]
    public GameServerPing[] GameServers
    {
        [Token(Token = "0x600CAA9")]
        [Address(RVA = "0x809A00", Offset = "0x808400", VA = "0x180809A00", Slot = "65")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAA9 nativeRVA=0x809A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameServers__BackingField;
        }
        [Token(Token = "0x600CAAA")]
        [Address(RVA = "0x809A10", Offset = "0x808410", VA = "0x180809A10")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAAA token=0x600CAAA RVA=0x809A10"); }
    }

    [Token(Token = "0x17001D9A")]
    public bool LimitedServersAvailability
    {
        [Token(Token = "0x600CAAB")]
        [Address(RVA = "0xA9D090", Offset = "0xA9BA90", VA = "0x180A9D090", Slot = "66")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAAB nativeRVA=0xA9D090.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LimitedServersAvailability__BackingField;
        }
        [Token(Token = "0x600CAAC")]
        [Address(RVA = "0xA9D0A0", Offset = "0xA9BAA0", VA = "0x180A9D0A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CAAC nativeRVA=0xA9D0A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LimitedServersAvailability__BackingField = value;
        }
    }

    [Token(Token = "0x17001D9B")]
    public PlayerVisualRepresentation LastPlayerState
    {
        [Token(Token = "0x600CAAD")]
        [Address(RVA = "0x760E80", Offset = "0x75F880", VA = "0x180760E80", Slot = "67")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAAD nativeRVA=0x760E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPlayerState__BackingField;
        }
        [Token(Token = "0x600CAAE")]
        [Address(RVA = "0x809A70", Offset = "0x808470", VA = "0x180809A70", Slot = "68")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAAE token=0x600CAAE RVA=0x809A70"); }
    }

    [Token(Token = "0x17001D9C")]
    public ProfileStats LastPlayerStats
    {
        [Token(Token = "0x600CAAF")]
        [Address(RVA = "0x7E2DB0", Offset = "0x7E17B0", VA = "0x1807E2DB0", Slot = "69")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAAF nativeRVA=0x7E2DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPlayerStats__BackingField;
        }
        [Token(Token = "0x600CAB0")]
        [Address(RVA = "0x809AD0", Offset = "0x8084D0", VA = "0x180809AD0", Slot = "70")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAB0 token=0x600CAB0 RVA=0x809AD0"); }
    }

    [Token(Token = "0x17001D9D")]
    public long TotalInGameTime
    {
        [Token(Token = "0x600CAB1")]
        [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30", Slot = "71")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAB1 token=0x600CAB1 RVA=0x809B30"); }
        [Token(Token = "0x600CAB2")]
        [Address(RVA = "0xA9D0B0", Offset = "0xA9BAB0", VA = "0x180A9D0B0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAB2 token=0x600CAB2 RVA=0xA9D0B0"); }
    }

    [Token(Token = "0x17001D9E")]
    public bool ReportAvailable
    {
        [Token(Token = "0x600CAB3")]
        [Address(RVA = "0x879B60", Offset = "0x878560", VA = "0x180879B60", Slot = "72")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAB3 nativeRVA=0x879B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReportAvailable__BackingField;
        }
        [Token(Token = "0x600CAB4")]
        [Address(RVA = "0x879B70", Offset = "0x878570", VA = "0x180879B70")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600CAB4 nativeRVA=0x879B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReportAvailable__BackingField = value;
        }
    }

    [Token(Token = "0x17001D9F")]
    public Dictionary<EGame, bool> PurchasedGames
    {
        [Token(Token = "0x600CAB5")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10", Slot = "73")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAB5 nativeRVA=0x809C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PurchasedGames__BackingField;
        }
        [Token(Token = "0x600CAB6")]
        [Address(RVA = "0x809C20", Offset = "0x808620", VA = "0x180809C20")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAB6 token=0x600CAB6 RVA=0x809C20"); }
    }

    [Token(Token = "0x17001DA0")]
    public bool IsGameSynced
    {
        [Token(Token = "0x600CAB7")]
        [Address(RVA = "0xA9D0C0", Offset = "0xA9BAC0", VA = "0x180A9D0C0", Slot = "74")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAB7 nativeRVA=0xA9D0C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsGameSynced__BackingField;
        }
        [Token(Token = "0x600CAB8")]
        [Address(RVA = "0xA9D0D0", Offset = "0xA9BAD0", VA = "0x180A9D0D0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600CAB8 nativeRVA=0xA9D0D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsGameSynced__BackingField = value;
        }
    }

    [Token(Token = "0x17001DA1")]
    public IEnumerable<Trader> Traders
    {
        [Token(Token = "0x600CAB9")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAB9 token=0x600CAB9 RVA=0x809540"); }
    }

    [Token(Token = "0x17001DA2")]
    public IEnumerable<Trader> DisplayableTraders
    {
        [Token(Token = "0x600CABA")]
        [Address(RVA = "0xA9D0E0", Offset = "0xA9BAE0", VA = "0x180A9D0E0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CABA token=0x600CABA RVA=0xA9D0E0"); }
    }

    [Token(Token = "0x17001DA3")]
    public IEnumerable<Trader> Insurers
    {
        [Token(Token = "0x600CABB")]
        [Address(RVA = "0xA9D250", Offset = "0xA9BC50", VA = "0x180A9D250", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CABB token=0x600CABB RVA=0xA9D250"); }
    }

    [Token(Token = "0x17001DA4")]
    public IEnumerable<Trader> Repairers
    {
        [Token(Token = "0x600CABC")]
        [Address(RVA = "0xA9D3C0", Offset = "0xA9BDC0", VA = "0x180A9D3C0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CABC token=0x600CABC RVA=0xA9D3C0"); }
    }

    [Token(Token = "0x17001DA5")]
    public InsuranceCompany InsuranceCompany
    {
        [Token(Token = "0x600CABD")]
        [Address(RVA = "0x809C80", Offset = "0x808680", VA = "0x180809C80", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CABD nativeRVA=0x809C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InsuranceCompany__BackingField;
        }
        [Token(Token = "0x600CABE")]
        [Address(RVA = "0x809C90", Offset = "0x808690", VA = "0x180809C90")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CABE token=0x600CABE RVA=0x809C90"); }
    }

    [Token(Token = "0x17001DA6")]
    public Trader Medic
    {
        [Token(Token = "0x600CABF")]
        [Address(RVA = "0xA9D530", Offset = "0xA9BF30", VA = "0x180A9D530", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CABF token=0x600CABF RVA=0xA9D530"); }
    }

    [Token(Token = "0x17001DA7")]
    public ProfileStatus ActiveProfileStatus
    {
        [Token(Token = "0x600CAC0")]
        [Address(RVA = "0xA9D6A0", Offset = "0xA9C0A0", VA = "0x180A9D6A0", Slot = "75")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC0 token=0x600CAC0 RVA=0xA9D6A0"); }
    }

    [Token(Token = "0x17001DA8")]
    public Profile ProfileOfPet
    {
        [Token(Token = "0x600CAC1")]
        [Address(RVA = "0xA9D760", Offset = "0xA9C160", VA = "0x180A9D760", Slot = "76")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC1 token=0x600CAC1 RVA=0xA9D760"); }
    }

    [Token(Token = "0x17001DA9")]
    public LocationSettings LocationSettings
    {
        [Token(Token = "0x600CAC2")]
        [Address(RVA = "0x809CF0", Offset = "0x8086F0", VA = "0x180809CF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CAC2 nativeRVA=0x809CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LocationSettings__BackingField;
        }
        [Token(Token = "0x600CAC3")]
        [Address(RVA = "0x809D00", Offset = "0x808700", VA = "0x180809D00")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC3 token=0x600CAC3 RVA=0x809D00"); }
    }

    [Token(Token = "0x14000256")]
    public event Action<int, string> InventoryErrorHappened
    {
        [Token(Token = "0x600CA71")]
        [Address(RVA = "0xA98B80", Offset = "0xA97580", VA = "0x180A98B80", Slot = "28")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA71 token=0x600CA71 RVA=0xA98B80"); }
        [Token(Token = "0x600CA72")]
        [Address(RVA = "0xA98C90", Offset = "0xA97690", VA = "0x180A98C90", Slot = "29")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA72 token=0x600CA72 RVA=0xA98C90"); }
    }

    [Token(Token = "0x14000257")]
    public event Action ProfileRecoveryRequired
    {
        [Token(Token = "0x600CA73")]
        [Address(RVA = "0xA98DA0", Offset = "0xA977A0", VA = "0x180A98DA0", Slot = "30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA73 token=0x600CA73 RVA=0xA98DA0"); }
        [Token(Token = "0x600CA74")]
        [Address(RVA = "0xA98E90", Offset = "0xA97890", VA = "0x180A98E90", Slot = "31")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA74 token=0x600CA74 RVA=0xA98E90"); }
    }

    [Token(Token = "0x14000258")]
    public event Action<IInventoryWarning> InventoryWarningHappened
    {
        [Token(Token = "0x600CA75")]
        [Address(RVA = "0xA98F80", Offset = "0xA97980", VA = "0x180A98F80", Slot = "32")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA75 token=0x600CA75 RVA=0xA98F80"); }
        [Token(Token = "0x600CA76")]
        [Address(RVA = "0xA99090", Offset = "0xA97A90", VA = "0x180A99090", Slot = "33")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA76 token=0x600CA76 RVA=0xA99090"); }
    }

    [Token(Token = "0x14000259")]
    public event Action<EBackendErrorCode, string> OnSessionError
    {
        [Token(Token = "0x600CA95")]
        [Address(RVA = "0xA9CBB0", Offset = "0xA9B5B0", VA = "0x180A9CBB0", Slot = "51")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA95 token=0x600CA95 RVA=0xA9CBB0"); }
        [Token(Token = "0x600CA96")]
        [Address(RVA = "0xA9CCD0", Offset = "0xA9B6D0", VA = "0x180A9CCD0", Slot = "52")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA96 token=0x600CA96 RVA=0xA9CCD0"); }
    }

    [Token(Token = "0x1400025A")]
    public event Action OnTransportLost
    {
        [Token(Token = "0x600CB41")]
        [Address(RVA = "0xAB1890", Offset = "0xAB0290", VA = "0x180AB1890", Slot = "165")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB41 token=0x600CB41 RVA=0xAB1890"); }
        [Token(Token = "0x600CB42")]
        [Address(RVA = "0xAB1990", Offset = "0xAB0390", VA = "0x180AB1990", Slot = "166")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB42 token=0x600CB42 RVA=0xAB1990"); }
    }

    [Token(Token = "0x1400025B")]
    public event Action OnTransportRestored
    {
        [Token(Token = "0x600CB43")]
        [Address(RVA = "0xAB1A90", Offset = "0xAB0490", VA = "0x180AB1A90", Slot = "167")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB43 token=0x600CB43 RVA=0xAB1A90"); }
        [Token(Token = "0x600CB44")]
        [Address(RVA = "0xAB1B90", Offset = "0xAB0590", VA = "0x180AB1B90", Slot = "168")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB44 token=0x600CB44 RVA=0xAB1B90"); }
    }

    [Token(Token = "0x600CA7E")]
    [Address(RVA = "0xA991C0", Offset = "0xA97BC0", VA = "0x180A991C0", Slot = "39")]
    public void ClearProfileUpdaters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA7E token=0x600CA7E RVA=0xA991C0");
    }

    [Token(Token = "0x600CA7F")]
    [Address(RVA = "0xA99210", Offset = "0xA97C10", VA = "0x180A99210", Slot = "40")]
    public void RegisterProfileUpdater(string profileId, IProfileUpdatesHandler profileUpdater)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA7F token=0x600CA7F RVA=0xA99210");
    }

    [Token(Token = "0x600CA80")]
    [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0", Slot = "41")]
    public void RegisterCaptchaHandler(ICaptchaHandler captchaHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA80 token=0x600CA80 RVA=0x722BD0");
    }

    [Token(Token = "0x600CA81")]
    [Address(RVA = "0xA992A0", Offset = "0xA97CA0", VA = "0x180A992A0", Slot = "8")]
    public Task<Result<ECaptchaResult>> RequestCaptcha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA81 token=0x600CA81 RVA=0xA992A0");
    }

    [Token(Token = "0x600CA82")]
    [Address(RVA = "0xA994B0", Offset = "0xA97EB0", VA = "0x180A994B0", Slot = "42")]
    public void SendOperationRightNow(object operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA82 token=0x600CA82 RVA=0xA994B0");
    }

    [Token(Token = "0x600CA83")]
    [Address(RVA = "0xA99820", Offset = "0xA98220", VA = "0x180A99820")]
    private void ReadWaitingQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA83 token=0x600CA83 RVA=0xA99820");
    }

    [Token(Token = "0x600CA84")]
    [Address(RVA = "0xA99E20", Offset = "0xA98820", VA = "0x180A99E20", Slot = "43")]
    public Task<IResult> FlushOperationQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA84 token=0x600CA84 RVA=0xA99E20");
    }

    [Token(Token = "0x600CA85")]
    [Address(RVA = "0xA9A060", Offset = "0xA98A60", VA = "0x180A9A060")]
    protected void SendOperationQueued(object operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA85 token=0x600CA85 RVA=0xA9A060");
    }

    [Token(Token = "0x600CA86")]
    [Address(RVA = "0xA9A1E0", Offset = "0xA98BE0", VA = "0x180A9A1E0", Slot = "44")]
    public void SendOperationQueued(object operation, Action<Callback> execute, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA86 token=0x600CA86 RVA=0xA9A1E0");
    }

    [Token(Token = "0x600CA87")]
    [Address(RVA = "0xA9A540", Offset = "0xA98F40", VA = "0x180A9A540", Slot = "45")]
    public int BeginProfileRecovery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA87 token=0x600CA87 RVA=0xA9A540");
    }

    [Token(Token = "0x600CA88")]
    [Address(RVA = "0xA9A590", Offset = "0xA98F90", VA = "0x180A9A590", Slot = "46")]
    public void PrepareProfileRecovery(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA88 token=0x600CA88 RVA=0xA9A590");
    }

    [Token(Token = "0x600CA89")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    protected virtual void OnProfileRecoveryPrepared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA89 token=0x600CA89 RVA=0x6C2000");
    }

    [Token(Token = "0x600CA8A")]
    [Address(RVA = "0xA9A5F0", Offset = "0xA98FF0", VA = "0x180A9A5F0", Slot = "48")]
    public void CompleteProfileRecovery(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8A token=0x600CA8A RVA=0xA9A5F0");
    }

    [Token(Token = "0x600CA8B")]
    [Address(RVA = "0xA9A680", Offset = "0xA99080", VA = "0x180A9A680")]
    public void AbortQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8B token=0x600CA8B RVA=0xA9A680");
    }

    [Token(Token = "0x600CA8C")]
    [Address(RVA = "0xA9A6A0", Offset = "0xA990A0", VA = "0x180A9A6A0")]
    private void DiscardOperations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8C token=0x600CA8C RVA=0xA9A6A0");
    }

    [Token(Token = "0x600CA8D")]
    [Address(RVA = "0xA9ABA0", Offset = "0xA995A0", VA = "0x180A9ABA0")]
    [AsyncStateMachine(typeof(_003CRetryAfterCaptcha_003Ed__68))]
    private Task RetryAfterCaptcha(ImmediateCommand command, int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8D token=0x600CA8D RVA=0xA9ABA0");
    }

    [Token(Token = "0x600CA8E")]
    [Address(RVA = "0xA9ADD0", Offset = "0xA997D0", VA = "0x180A9ADD0")]
    private static void CompleteOperation(OperationWithCallback operation, IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8E token=0x600CA8E RVA=0xA9ADD0");
    }

    [Token(Token = "0x600CA8F")]
    [Address(RVA = "0xA9AF60", Offset = "0xA99960", VA = "0x180A9AF60")]
    private void RaiseBindEvents([Optional] Result<QueueData> queueResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA8F token=0x600CA8F RVA=0xA9AF60");
    }

    [Token(Token = "0x600CA90")]
    [Address(RVA = "0xA9B180", Offset = "0xA99B80", VA = "0x180A9B180", Slot = "49")]
    public void TrySendCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA90 token=0x600CA90 RVA=0xA9B180");
    }

    [Token(Token = "0x600CA91")]
    [Address(RVA = "0xA9B500", Offset = "0xA99F00", VA = "0x180A9B500")]
    [AsyncStateMachine(typeof(_003CSendCommands_003Ed__72))]
    private Task SendCommands(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA91 token=0x600CA91 RVA=0xA9B500");
    }

    [Token(Token = "0x600CA92")]
    [Address(RVA = "0xA9B6D0", Offset = "0xA9A0D0", VA = "0x180A9B6D0")]
    private void SendCallback(object[] commandsToSend, Result<QueueData> result, int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA92 token=0x600CA92 RVA=0xA9B6D0");
    }

    [Token(Token = "0x600CA93")]
    [Address(RVA = "0xA9C740", Offset = "0xA9B140", VA = "0x180A9C740")]
    private void ApplyProfileChanges(Result<QueueData> queueResult, int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA93 token=0x600CA93 RVA=0xA9C740");
    }

    [Token(Token = "0x600CA94")]
    [Address(RVA = "0xA9CB50", Offset = "0xA9B550", VA = "0x180A9CB50", Slot = "50")]
    public void RequireProfileRecovery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA94 token=0x600CA94 RVA=0xA9CB50");
    }

    [Token(Token = "0x600CAC4")]
    [Address(RVA = "0xA9D820", Offset = "0xA9C220", VA = "0x180A9D820")]
    protected ClientBackendSession(
        HTTPTransportManager httpTransport,
        WsTransportManager wsTransport,
        LoginDataResponse loginData,
        GameModeDescriptor gameModeDescriptor,
        [Optional] BackendCache cache
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC4 token=0x600CAC4 RVA=0xA9D820");
    }

    [Token(Token = "0x600CAC5")]
    [Address(RVA = "0xA9E5A0", Offset = "0xA9CFA0", VA = "0x180A9E5A0", Slot = "21")]
    private Trader EFT_002ETrading_002EITradingSession_002EGetTrader(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC5 token=0x600CAC5 RVA=0xA9E5A0");
    }

    [Token(Token = "0x600CAC6")]
    [Address(RVA = "0xA9E6D0", Offset = "0xA9D0D0", VA = "0x180A9E6D0", Slot = "10")]
    public Task<Result<SupplyData>> GetSupplyData(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC6 token=0x600CAC6 RVA=0xA9E6D0");
    }

    [Token(Token = "0x600CAC7")]
    [Address(RVA = "0xA9EA70", Offset = "0xA9D470", VA = "0x180A9EA70", Slot = "9")]
    public Task<Result<TraderAssortment>> GetTraderAssortment(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC7 token=0x600CAC7 RVA=0xA9EA70");
    }

    [Token(Token = "0x600CAC8")]
    [Address(RVA = "0xA9EE10", Offset = "0xA9D810", VA = "0x180A9EE10")]
    public Task<Result<AirdropContainerData>> LoadLootContainerData(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC8 token=0x600CAC8 RVA=0xA9EE10");
    }

    [Token(Token = "0x600CAC9")]
    [Address(RVA = "0xA9EE30", Offset = "0xA9D830", VA = "0x180A9EE30")]
    private Task<Result<AirdropContainerData>> InternalLoadLootContainerData(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAC9 token=0x600CAC9 RVA=0xA9EE30");
    }

    [Token(Token = "0x600CACA")]
    [Address(RVA = "0xA9F260", Offset = "0xA9DC60", VA = "0x180A9F260")]
    private Task<Result<AirdropContainerData>> InternalLoadLootContainerData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACA token=0x600CACA RVA=0xA9F260");
    }

    [Token(Token = "0x600CACB")]
    [Address(RVA = "0xA9F590", Offset = "0xA9DF90", VA = "0x180A9F590", Slot = "22")]
    public void GetOffers(string traderId, string side, Callback<CustomizationOffer[]> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACB token=0x600CACB RVA=0xA9F590");
    }

    [Token(Token = "0x600CACC")]
    [Address(RVA = "0xA9F8D0", Offset = "0xA9E2D0", VA = "0x180A9F8D0", Slot = "14")]
    public Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACC token=0x600CACC RVA=0xA9F8D0");
    }

    [Token(Token = "0x600CACD")]
    [Address(RVA = "0xA9FC70", Offset = "0xA9E670", VA = "0x180A9FC70", Slot = "11")]
    public void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACD token=0x600CACD RVA=0xA9FC70");
    }

    [Token(Token = "0x600CACE")]
    [Address(RVA = "0xAA0070", Offset = "0xA9EA70", VA = "0x180AA0070", Slot = "12")]
    public Task<IResult> SellAllFromSavage(string playerId, string petId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACE token=0x600CACE RVA=0xAA0070");
    }

    [Token(Token = "0x600CACF")]
    [Address(RVA = "0xAA03A0", Offset = "0xA9EDA0", VA = "0x180AA03A0", Slot = "13")]
    public void BuyCustomizationWear(string offer, IEnumerable<ItemToHandover> items, Callback onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CACF token=0x600CACF RVA=0xAA03A0");
    }

    [Token(Token = "0x600CAD0")]
    [Address(RVA = "0xAA0540", Offset = "0xA9EF40", VA = "0x180AA0540", Slot = "23")]
    public Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD0 token=0x600CAD0 RVA=0xAA0540");
    }

    [Token(Token = "0x600CAD1")]
    [Address(RVA = "0xAA0810", Offset = "0xA9F210", VA = "0x180AA0810", Slot = "26")]
    public void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD1 token=0x600CAD1 RVA=0xAA0810");
    }

    [Token(Token = "0x600CAD2")]
    [Address(RVA = "0xAA0BE0", Offset = "0xA9F5E0", VA = "0x180AA0BE0", Slot = "24")]
    public void InsureItems(string[] items, string traderId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD2 token=0x600CAD2 RVA=0xAA0BE0");
    }

    [Token(Token = "0x600CAD3")]
    [Address(RVA = "0xAA0D80", Offset = "0xA9F780", VA = "0x180AA0D80", Slot = "77")]
    public Task<IResult> CreateProfile(
        EPlayerSide profileSide,
        string profileNickname,
        string headId,
        string voiceId,
        IReadOnlyCollection<MongoID> selectedPerkIds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD3 token=0x600CAD3 RVA=0xAA0D80");
    }

    [Token(Token = "0x600CAD4")]
    [Address(RVA = "0xAA1420", Offset = "0xA9FE20", VA = "0x180AA1420", Slot = "78")]
    public Task LoadMainMenuLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD4 token=0x600CAD4 RVA=0xAA1420");
    }

    [Token(Token = "0x600CAD5")]
    [Address(RVA = "0xAA14B0", Offset = "0xA9FEB0", VA = "0x180AA14B0", Slot = "79")]
    public Task LoadLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD5 token=0x600CAD5 RVA=0xAA14B0");
    }

    [Token(Token = "0x600CAD6")]
    [Address(RVA = "0xAA1540", Offset = "0xA9FF40", VA = "0x180AA1540")]
    private Task<BackendMenuLocale> GetMainMenuLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD6 token=0x600CAD6 RVA=0xAA1540");
    }

    [Token(Token = "0x600CAD7")]
    [Address(RVA = "0xAA17B0", Offset = "0xAA01B0", VA = "0x180AA17B0")]
    [AsyncStateMachine(typeof(_003CGetLocalization_003Ed__204))]
    private Task<Dictionary<string, string>> GetLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD7 token=0x600CAD7 RVA=0xAA17B0");
    }

    [Token(Token = "0x600CAD8")]
    [Address(RVA = "0xAA1990", Offset = "0xAA0390", VA = "0x180AA1990", Slot = "80")]
    public void ChangeProfileStatus(ProfileStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD8 token=0x600CAD8 RVA=0xAA1990");
    }

    [Token(Token = "0x600CAD9")]
    [Address(RVA = "0xAA1B80", Offset = "0xAA0580", VA = "0x180AA1B80", Slot = "81")]
    [AsyncStateMachine(typeof(_003CWaitForProfileStatus_003Ed__206))]
    public Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAD9 token=0x600CAD9 RVA=0xAA1B80");
    }

    [Token(Token = "0x600CADA")]
    [Address(RVA = "0xAA1D40", Offset = "0xAA0740", VA = "0x180AA1D40", Slot = "82")]
    public void RefreshProfileStatuses(bool isPet, [Optional] Callback<ProfileStatus[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADA token=0x600CADA RVA=0xAA1D40");
    }

    [Token(Token = "0x600CADB")]
    [Address(RVA = "0xAA1EE0", Offset = "0xAA08E0", VA = "0x180AA1EE0")]
    private void SendRefreshRequest(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADB token=0x600CADB RVA=0xAA1EE0");
    }

    [Token(Token = "0x600CADC")]
    [Address(RVA = "0xAA22B0", Offset = "0xAA0CB0", VA = "0x180AA22B0")]
    private void ChangeProfilesStatuses(bool isPet, Result<ProfileStatusData> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADC token=0x600CADC RVA=0xAA22B0");
    }

    [Token(Token = "0x600CADD")]
    [Address(RVA = "0xAA26E0", Offset = "0xAA10E0", VA = "0x180AA26E0")]
    [AsyncStateMachine(typeof(_003CTryWaitForAppropriateStatus_003Ed__210))]
    private Task TryWaitForAppropriateStatus(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADD token=0x600CADD RVA=0xAA26E0");
    }

    [Token(Token = "0x600CADE")]
    [Address(RVA = "0xAA28A0", Offset = "0xAA12A0", VA = "0x180AA28A0")]
    [AsyncStateMachine(typeof(_003CWaitForAppropriateStatus_003Ed__211))]
    private Task WaitForAppropriateStatus(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADE token=0x600CADE RVA=0xAA28A0");
    }

    [Token(Token = "0x600CADF")]
    [Address(RVA = "0xAA2A80", Offset = "0xAA1480", VA = "0x180AA2A80")]
    [AsyncStateMachine(typeof(_003CCancelMatchmaking_003Ed__212))]
    private Task CancelMatchmaking(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CADF token=0x600CADF RVA=0xAA2A80");
    }

    [Token(Token = "0x600CAE0")]
    public abstract string GetSessionId(bool isPet);

    [Token(Token = "0x600CAE1")]
    public abstract Profile GetProfileBySide(ESideType side);

    [Token(Token = "0x600CAE2")]
    [Address(RVA = "0xAA2C50", Offset = "0xAA1650", VA = "0x180AA2C50")]
    private bool ParseMatchingResult(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE2 token=0x600CAE2 RVA=0xAA2C50");
    }

    [Token(Token = "0x600CAE3")]
    [Address(RVA = "0xAA3170", Offset = "0xAA1B70", VA = "0x180AA3170")]
    private bool GetMatchingAbortResult(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE3 token=0x600CAE3 RVA=0xAA3170");
    }

    [Token(Token = "0x600CAE4")]
    [Address(RVA = "0xAA32B0", Offset = "0xAA1CB0", VA = "0x180AA32B0")]
    private bool GetMatchingAbortResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE4 token=0x600CAE4 RVA=0xAA32B0");
    }

    [Token(Token = "0x600CAE5")]
    [Address(RVA = "0xAA33E0", Offset = "0xAA1DE0", VA = "0x180AA33E0")]
    private bool ParseMatchingAbortResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE5 token=0x600CAE5 RVA=0xAA33E0");
    }

    [Token(Token = "0x600CAE6")]
    [Address(RVA = "0xAA35E0", Offset = "0xAA1FE0", VA = "0x180AA35E0", Slot = "85")]
    public ProfileStatus GetProfileStatus(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE6 token=0x600CAE6 RVA=0xAA35E0");
    }

    [Token(Token = "0x600CAE7")]
    [Address(RVA = "0xAA3750", Offset = "0xAA2150", VA = "0x180AA3750", Slot = "86")]
    public void AddNotificationToHandle(string notificationType, Action<string> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE7 token=0x600CAE7 RVA=0xAA3750");
    }

    [Token(Token = "0x600CAE8")]
    [Address(RVA = "0xAA3760", Offset = "0xAA2160", VA = "0x180AA3760")]
    private void SendExitMatchRequest(Callback callback, bool isCallbackEmpty = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE8 token=0x600CAE8 RVA=0xAA3760");
    }

    [Token(Token = "0x600CAE9")]
    [Address(RVA = "0xAA39A0", Offset = "0xAA23A0", VA = "0x180AA39A0")]
    [AsyncStateMachine(typeof(_003CSendExitMatchRequestTask_003Ed__223))]
    private Task SendExitMatchRequestTask(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAE9 token=0x600CAE9 RVA=0xAA39A0");
    }

    [Token(Token = "0x600CAEA")]
    public abstract Task<T> GetGlobalConfig<T>()
        where T : GlobalConfigurationResponse;

    [Token(Token = "0x600CAEB")]
    [Address(RVA = "0xAA3BA0", Offset = "0xAA25A0", VA = "0x180AA3BA0", Slot = "88")]
    public Task<HandbookInfo<HandbookData>> RequestHandbookInfo([Optional] HandbookInfo<HandbookData> returnInCaseOfCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAEB token=0x600CAEB RVA=0xAA3BA0");
    }

    [Token(Token = "0x600CAEC")]
    [Address(RVA = "0xAA3FF0", Offset = "0xAA29F0", VA = "0x180AA3FF0", Slot = "89")]
    public Task<ClientSettingsResponse> GetClientSettingsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAEC token=0x600CAEC RVA=0xAA3FF0");
    }

    [Token(Token = "0x600CAED")]
    [Address(RVA = "0xAA4240", Offset = "0xAA2C40", VA = "0x180AA4240", Slot = "90")]
    [AsyncStateMachine(typeof(_003CGetMetricsConfig_003Ed__227))]
    public Task<ClientMetricsConfig> GetMetricsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAED token=0x600CAED RVA=0xAA4240");
    }

    [Token(Token = "0x600CAEE")]
    [Address(RVA = "0xAA43C0", Offset = "0xAA2DC0", VA = "0x180AA43C0", Slot = "91")]
    public virtual Task SendMetrics(ClientMetrics metrics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAEE token=0x600CAEE RVA=0xAA43C0");
    }

    [Token(Token = "0x600CAEF")]
    [Address(RVA = "0xAA4610", Offset = "0xAA3010", VA = "0x180AA4610", Slot = "92")]
    public void SendLoadMetrics(int onlineAffiliation, int metricsType, int metricsValue, string locationName, bool isPMC)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAEF token=0x600CAEF RVA=0xAA4610");
    }

    [Token(Token = "0x600CAF0")]
    [Address(RVA = "0xAA4890", Offset = "0xAA3290", VA = "0x180AA4890", Slot = "93")]
    public Task SendDisconnectEvent(string profileId, string clientHost, string serverHost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF0 token=0x600CAF0 RVA=0xAA4890");
    }

    [Token(Token = "0x600CAF1")]
    [Address(RVA = "0xAA4C00", Offset = "0xAA3600", VA = "0x180AA4C00", Slot = "94")]
    public Task<ItemTemplates> GetTemplates(ItemTemplates returnInCaseOfCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF1 token=0x600CAF1 RVA=0xAA4C00");
    }

    [Token(Token = "0x600CAF2")]
    [Address(RVA = "0xAA5050", Offset = "0xAA3A50", VA = "0x180AA5050", Slot = "95")]
    [AsyncStateMachine(typeof(_003CGetAllCustomizations_003Ed__232))]
    public Task<Dictionary<MongoID, BaseCustomizationItem>> GetAllCustomizations(
        [Optional] Dictionary<MongoID, BaseCustomizationItem> returnInCaseOfCache
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF2 token=0x600CAF2 RVA=0xAA5050");
    }

    [Token(Token = "0x600CAF3")]
    [Address(RVA = "0xAA5230", Offset = "0xAA3C30", VA = "0x180AA5230", Slot = "96")]
    [AsyncStateMachine(typeof(_003CGetAvailableCustomizationsStorage_003Ed__233))]
    public Task<AvailableCustomizationsResponse> GetAvailableCustomizationsStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF3 token=0x600CAF3 RVA=0xAA5230");
    }

    [Token(Token = "0x600CAF4")]
    [Address(RVA = "0xAA53B0", Offset = "0xAA3DB0", VA = "0x180AA53B0", Slot = "97")]
    [AsyncStateMachine(typeof(_003CLoadBots_003Ed__234))]
    public Task<Profile[]> LoadBots(List<CountTypeBotWave> conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF4 token=0x600CAF4 RVA=0xAA53B0");
    }

    [Token(Token = "0x600CAF5")]
    [Address(RVA = "0x809850", Offset = "0x808250", VA = "0x180809850", Slot = "98")]
    public void SetBotSettings(GlobalConfigurationResponse backEndSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF5 token=0x600CAF5 RVA=0x809850");
    }

    [Token(Token = "0x600CAF6")]
    [Address(RVA = "0xAA5590", Offset = "0xAA3F90", VA = "0x180AA5590", Slot = "27")]
    [AsyncStateMachine(typeof(_003CLoadTextureMain_003Ed__236))]
    public Task<Texture2D> LoadTextureMain(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF6 token=0x600CAF6 RVA=0xAA5590");
    }

    [Token(Token = "0x600CAF7")]
    [Address(RVA = "0xAA5770", Offset = "0xAA4170", VA = "0x180AA5770")]
    [AsyncStateMachine(typeof(_003CLoadTextureWithCache_003Ed__237))]
    private Task<Texture2D> LoadTextureWithCache(string baseUrl, string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF7 token=0x600CAF7 RVA=0xAA5770");
    }

    [Token(Token = "0x600CAF8")]
    [Address(RVA = "0xAA5960", Offset = "0xAA4360", VA = "0x180AA5960")]
    [AsyncStateMachine(typeof(_003CDownloadTexture2D_003Ed__238))]
    private static Task<Result<Texture2D>> DownloadTexture2D(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF8 token=0x600CAF8 RVA=0xAA5960");
    }

    [Token(Token = "0x600CAF9")]
    [Address(RVA = "0xAA5B00", Offset = "0xAA4500", VA = "0x180AA5B00")]
    [AsyncStateMachine(typeof(_003CLoadTexture_003Ed__239))]
    protected static Task<Result<Texture2D>> LoadTexture(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAF9 token=0x600CAF9 RVA=0xAA5B00");
    }

    [Token(Token = "0x600CAFA")]
    [Address(RVA = "0xAA5C80", Offset = "0xAA4680", VA = "0x180AA5C80", Slot = "99")]
    public Task<IResult> ApplyCustomization(IEnumerable<AvailableCustomization> customizations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFA token=0x600CAFA RVA=0xAA5C80");
    }

    [Token(Token = "0x600CAFB")]
    [Address(RVA = "0xAA5EF0", Offset = "0xAA48F0", VA = "0x180AA5EF0", Slot = "100")]
    public Task<IResult> Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFB token=0x600CAFB RVA=0xAA5EF0");
    }

    [Token(Token = "0x600CAFC")]
    [Address(RVA = "0xAA60C0", Offset = "0xAA4AC0", VA = "0x180AA60C0", Slot = "101")]
    public void ChangeNickname(string profileId, string nick, Callback<ChangeNicknameStatus> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFC token=0x600CAFC RVA=0xAA60C0");
    }

    [Token(Token = "0x600CAFD")]
    [Address(RVA = "0xAA65C0", Offset = "0xAA4FC0", VA = "0x180AA65C0", Slot = "102")]
    public Task ValidateNickname(string profileNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFD token=0x600CAFD RVA=0xAA65C0");
    }

    [Token(Token = "0x600CAFE")]
    [Address(RVA = "0xAA68E0", Offset = "0xAA52E0", VA = "0x180AA68E0", Slot = "103")]
    public Task<string> GetReservedNickname()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFE token=0x600CAFE RVA=0xAA68E0");
    }

    [Token(Token = "0x600CAFF")]
    [Address(RVA = "0xAA6AB0", Offset = "0xAA54B0", VA = "0x180AA6AB0", Slot = "104")]
    public void CreateNotifierChannel(Callback<NotifierParams> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CAFF token=0x600CAFF RVA=0xAA6AB0");
    }

    [Token(Token = "0x600CB00")]
    [Address(RVA = "0xAA6CB0", Offset = "0xAA56B0", VA = "0x180AA6CB0", Slot = "105")]
    public Task<bool> IsMatchingAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB00 token=0x600CB00 RVA=0xAA6CB0");
    }

    [Token(Token = "0x600CB01")]
    [Address(RVA = "0xAA7070", Offset = "0xAA5A70", VA = "0x180AA7070", Slot = "106")]
    [AsyncStateMachine(typeof(_003CStartMatching_003Ed__247))]
    public Task<MatchingData> StartMatching(
        string locationId,
        [Optional] [DefaultParameterValue(false)] bool isPet,
        [Optional] [DefaultParameterValue(0)] EDateTime dateTime,
        [Optional] [DefaultParameterValue("")] string keyId,
        [Optional] Action<int> estimateTimeSetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB01 token=0x600CB01 RVA=0xAA7070");
    }

    [Token(Token = "0x600CB02")]
    [Address(RVA = "0xAA7340", Offset = "0xAA5D40", VA = "0x180AA7340", Slot = "107")]
    public Task<MatchingData> StartGameGroupLeader(string groupId, bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB02 token=0x600CB02 RVA=0xAA7340");
    }

    [Token(Token = "0x600CB03")]
    [Address(RVA = "0xAA7580", Offset = "0xAA5F80", VA = "0x180AA7580", Slot = "108")]
    public Task<MatchingData> StartGameGroupPlayer(string groupId, bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB03 token=0x600CB03 RVA=0xAA7580");
    }

    [Token(Token = "0x600CB04")]
    [Address(RVA = "0xAA77B0", Offset = "0xAA61B0", VA = "0x180AA77B0", Slot = "109")]
    public Task<IResult> CancelGameSearching(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB04 token=0x600CB04 RVA=0xAA77B0");
    }

    [Token(Token = "0x600CB05")]
    [Address(RVA = "0xAA79A0", Offset = "0xAA63A0", VA = "0x180AA79A0")]
    protected Task<Result<int>> AwaitMatching(string url, bool isPet, object parameters, byte? retries, Callback<MatchingData> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB05 token=0x600CB05 RVA=0xAA79A0");
    }

    [Token(Token = "0x600CB06")]
    [Address(RVA = "0xAA8260", Offset = "0xAA6C60", VA = "0x180AA8260", Slot = "110")]
    [AsyncStateMachine(typeof(_003CAbortMatchingAsync_003Ed__252))]
    public Task AbortMatchingAsync(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB06 token=0x600CB06 RVA=0xAA8260");
    }

    [Token(Token = "0x600CB07")]
    [Address(RVA = "0xAA8430", Offset = "0xAA6E30", VA = "0x180AA8430")]
    private Task StartMatchingCancellation(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB07 token=0x600CB07 RVA=0xAA8430");
    }

    [Token(Token = "0x600CB08")]
    [Address(RVA = "0xAA86C0", Offset = "0xAA70C0", VA = "0x180AA86C0", Slot = "111")]
    public void AbortMatching(bool isPet, Callback callback, bool ignoreCallbacks = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB08 token=0x600CB08 RVA=0xAA86C0");
    }

    [Token(Token = "0x600CB09")]
    [Address(RVA = "0xAA8920", Offset = "0xAA7320", VA = "0x180AA8920", Slot = "112")]
    public void GetRaidReadyStatus(object readyStatusParams, Callback<MatchmakerPlayersStatus> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB09 token=0x600CB09 RVA=0xAA8920");
    }

    [Token(Token = "0x600CB0A")]
    [Address(RVA = "0xAA8C20", Offset = "0xAA7620", VA = "0x180AA8C20", Slot = "113")]
    public void SendClientProfileSettings(
        bool? groupInvitesRestrict,
        EMemberCategory? selectedIcon,
        Callback callback,
        [Optional] EGameMode? prestigeGameMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0A token=0x600CB0A RVA=0xAA8C20");
    }

    [Token(Token = "0x600CB0B")]
    [Address(RVA = "0xAA9060", Offset = "0xAA7A60", VA = "0x180AA9060", Slot = "114")]
    public void SendGroupInvite(string accountId, bool inLobby, Callback<GroupInviteResponse> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0B token=0x600CB0B RVA=0xAA9060");
    }

    [Token(Token = "0x600CB0C")]
    [Address(RVA = "0xAA9380", Offset = "0xAA7D80", VA = "0x180AA9380", Slot = "115")]
    public void CancelInvite(string requestId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0C token=0x600CB0C RVA=0xAA9380");
    }

    [Token(Token = "0x600CB0D")]
    [Address(RVA = "0xAA9660", Offset = "0xAA8060", VA = "0x180AA9660", Slot = "116")]
    public Task<IResult> CancelAllInvites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0D token=0x600CB0D RVA=0xAA9660");
    }

    [Token(Token = "0x600CB0E")]
    [Address(RVA = "0xAA97C0", Offset = "0xAA81C0", VA = "0x180AA97C0", Slot = "117")]
    public void AcceptGroupInvite(string requestId, Callback<GroupPlayer[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0E token=0x600CB0E RVA=0xAA97C0");
    }

    [Token(Token = "0x600CB0F")]
    [Address(RVA = "0xAA9AC0", Offset = "0xAA84C0", VA = "0x180AA9AC0", Slot = "118")]
    public void DeclineGroupInvite(string requestId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB0F token=0x600CB0F RVA=0xAA9AC0");
    }

    [Token(Token = "0x600CB10")]
    [Address(RVA = "0xAA9E10", Offset = "0xAA8810", VA = "0x180AA9E10", Slot = "119")]
    public void SetReadyRaidStatus(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB10 token=0x600CB10 RVA=0xAA9E10");
    }

    [Token(Token = "0x600CB11")]
    [Address(RVA = "0xAAA000", Offset = "0xAA8A00", VA = "0x180AAA000", Slot = "120")]
    public void SetNotReadyReadyStatus(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB11 token=0x600CB11 RVA=0xAAA000");
    }

    [Token(Token = "0x600CB12")]
    [Address(RVA = "0xAAA1F0", Offset = "0xAA8BF0", VA = "0x180AAA1F0", Slot = "121")]
    public void DisbandRaidGroup(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB12 token=0x600CB12 RVA=0xAAA1F0");
    }

    [Token(Token = "0x600CB13")]
    [Address(RVA = "0xAAA3E0", Offset = "0xAA8DE0", VA = "0x180AAA3E0", Slot = "122")]
    public Task<IResult> LeaveMatchmakerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB13 token=0x600CB13 RVA=0xAAA3E0");
    }

    [Token(Token = "0x600CB14")]
    [Address(RVA = "0xAAA540", Offset = "0xAA8F40", VA = "0x180AAA540", Slot = "123")]
    public void RemovePlayerFromGroup(string profileAid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB14 token=0x600CB14 RVA=0xAAA540");
    }

    [Token(Token = "0x600CB15")]
    [Address(RVA = "0xAAA890", Offset = "0xAA9290", VA = "0x180AAA890", Slot = "124")]
    public Task<IResult> ExitFromMatchmakerGroupMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB15 token=0x600CB15 RVA=0xAAA890");
    }

    [Token(Token = "0x600CB16")]
    [Address(RVA = "0xAAAA50", Offset = "0xAA9450", VA = "0x180AAAA50", Slot = "125")]
    public void TransferGroupLeadership(string profileAid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB16 token=0x600CB16 RVA=0xAAAA50");
    }

    [Token(Token = "0x600CB17")]
    [Address(RVA = "0xAAAD30", Offset = "0xAA9730", VA = "0x180AAAD30", Slot = "126")]
    public Task<IResult> StartLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB17 token=0x600CB17 RVA=0xAAAD30");
    }

    [Token(Token = "0x600CB18")]
    [Address(RVA = "0xAAAEF0", Offset = "0xAA98F0", VA = "0x180AAAEF0", Slot = "127")]
    public Task<IResult> StopLookingForGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB18 token=0x600CB18 RVA=0xAAAEF0");
    }

    [Token(Token = "0x600CB19")]
    [Address(RVA = "0xAAB0B0", Offset = "0xAA9AB0", VA = "0x180AAB0B0")]
    private void AddReportedProfile(string aId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB19 token=0x600CB19 RVA=0xAAB0B0");
    }

    [Token(Token = "0x600CB1A")]
    [Address(RVA = "0xAAB240", Offset = "0xAA9C40", VA = "0x180AAB240")]
    private void RemoveReportFromProfile(string aId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1A token=0x600CB1A RVA=0xAAB240");
    }

    [Token(Token = "0x600CB1B")]
    [Address(RVA = "0xAAB2F0", Offset = "0xAA9CF0", VA = "0x180AAB2F0", Slot = "128")]
    public void SendReport(EReportType reportType, string id, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1B token=0x600CB1B RVA=0xAAB2F0");
    }

    [Token(Token = "0x600CB1C")]
    [Address(RVA = "0xAAB990", Offset = "0xAAA390", VA = "0x180AAB990", Slot = "129")]
    public void ReportNickname(string aId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1C token=0x600CB1C RVA=0xAAB990");
    }

    [Token(Token = "0x600CB1D")]
    [Address(RVA = "0xAAB9C0", Offset = "0xAAA3C0", VA = "0x180AAB9C0", Slot = "130")]
    public bool PlayerAlreadyReported(string accountId, EReportType reportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1D token=0x600CB1D RVA=0xAAB9C0");
    }

    [Token(Token = "0x600CB1E")]
    [Address(RVA = "0xAABA80", Offset = "0xAAA480", VA = "0x180AABA80", Slot = "131")]
    public void GetChatServers(string versionId, Callback<ChatServerState[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1E token=0x600CB1E RVA=0xAABA80");
    }

    [Token(Token = "0x600CB1F")]
    [Address(RVA = "0xAABF60", Offset = "0xAAA960", VA = "0x180AABF60", Slot = "132")]
    public Task<Result<OtherPlayerProfileDescriptor>> GetOtherPlayerProfile(string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB1F token=0x600CB1F RVA=0xAABF60");
    }

    [Token(Token = "0x600CB20")]
    [Address(RVA = "0xAAC370", Offset = "0xAAAD70", VA = "0x180AAC370", Slot = "133")]
    [AsyncStateMachine(typeof(_003CChatGetDialogList_003Ed__279))]
    public Task<Result<ChatRoomInformation[]>> ChatGetDialogList(int limit, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB20 token=0x600CB20 RVA=0xAAC370");
    }

    [Token(Token = "0x600CB21")]
    [Address(RVA = "0xAAC520", Offset = "0xAAAF20", VA = "0x180AAC520", Slot = "134")]
    public void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<ChatMessagesList> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB21 token=0x600CB21 RVA=0xAAC520");
    }

    [Token(Token = "0x600CB22")]
    [Address(RVA = "0xAAC8C0", Offset = "0xAAB2C0", VA = "0x180AAC8C0", Slot = "135")]
    public void PinDialog(string dialogId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB22 token=0x600CB22 RVA=0xAAC8C0");
    }

    [Token(Token = "0x600CB23")]
    [Address(RVA = "0xAACBA0", Offset = "0xAAB5A0", VA = "0x180AACBA0", Slot = "136")]
    public void UnpinDialog(string dialogId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB23 token=0x600CB23 RVA=0xAACBA0");
    }

    [Token(Token = "0x600CB24")]
    [Address(RVA = "0xAACE80", Offset = "0xAAB880", VA = "0x180AACE80", Slot = "137")]
    public void AllAttachmentsFromDialog(string dialogId, Callback<ChatMessagesList> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB24 token=0x600CB24 RVA=0xAACE80");
    }

    [Token(Token = "0x600CB25")]
    public abstract Task<bool> RedeemProfileRewards(ChatMessageProfileEvent[] rewards);

    [Token(Token = "0x600CB26")]
    [Address(RVA = "0xAAD180", Offset = "0xAABB80", VA = "0x180AAD180", Slot = "139")]
    public void GetDialogInformation(string dialogId, Callback<ChatRoomInformation> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB26 token=0x600CB26 RVA=0xAAD180");
    }

    [Token(Token = "0x600CB27")]
    [Address(RVA = "0xAAD480", Offset = "0xAABE80", VA = "0x180AAD480", Slot = "140")]
    public void MutePlayer(string uid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB27 token=0x600CB27 RVA=0xAAD480");
    }

    [Token(Token = "0x600CB28")]
    [Address(RVA = "0xAAD7D0", Offset = "0xAAC1D0", VA = "0x180AAD7D0", Slot = "141")]
    public void UnmutePlayer(string uid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB28 token=0x600CB28 RVA=0xAAD7D0");
    }

    [Token(Token = "0x600CB29")]
    [Address(RVA = "0xAADB20", Offset = "0xAAC520", VA = "0x180AADB20", Slot = "142")]
    public void InviteToDialogue(string dialogId, string[] uid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB29 token=0x600CB29 RVA=0xAADB20");
    }

    [Token(Token = "0x600CB2A")]
    [Address(RVA = "0xAADDE0", Offset = "0xAAC7E0", VA = "0x180AADDE0", Slot = "143")]
    public void RemoveFromDialogue(string dialogId, string uid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2A token=0x600CB2A RVA=0xAADDE0");
    }

    [Token(Token = "0x600CB2B")]
    [Address(RVA = "0xAAE0A0", Offset = "0xAACAA0", VA = "0x180AAE0A0", Slot = "144")]
    public void LeaveChatDialogue(string dialogId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2B token=0x600CB2B RVA=0xAAE0A0");
    }

    [Token(Token = "0x600CB2C")]
    [Address(RVA = "0xAAE380", Offset = "0xAACD80", VA = "0x180AAE380", Slot = "145")]
    public void ChatReadDialogues(string[] dialogs, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2C token=0x600CB2C RVA=0xAAE380");
    }

    [Token(Token = "0x600CB2D")]
    [Address(RVA = "0xAAE6D0", Offset = "0xAAD0D0", VA = "0x180AAE6D0", Slot = "146")]
    public void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2D token=0x600CB2D RVA=0xAAE6D0");
    }

    [Token(Token = "0x600CB2E")]
    [Address(RVA = "0xAAE9D0", Offset = "0xAAD3D0", VA = "0x180AAE9D0", Slot = "147")]
    [AsyncStateMachine(typeof(_003CGetFriendsList_003Ed__293))]
    public Task<Result<ChatContacts>> GetFriendsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2E token=0x600CB2E RVA=0xAAE9D0");
    }

    [Token(Token = "0x600CB2F")]
    [Address(RVA = "0xAAEB50", Offset = "0xAAD550", VA = "0x180AAEB50", Slot = "148")]
    public void RemoveFromFriendsList(string id, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB2F token=0x600CB2F RVA=0xAAEB50");
    }

    [Token(Token = "0x600CB30")]
    [Address(RVA = "0xAAEEA0", Offset = "0xAAD8A0", VA = "0x180AAEEA0", Slot = "149")]
    public void PinFriend(string friendId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB30 token=0x600CB30 RVA=0xAAEEA0");
    }

    [Token(Token = "0x600CB31")]
    [Address(RVA = "0xAAF180", Offset = "0xAADB80", VA = "0x180AAF180", Slot = "150")]
    public void UnpinFriend(string friendId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB31 token=0x600CB31 RVA=0xAAF180");
    }

    [Token(Token = "0x600CB32")]
    [Address(RVA = "0xAAF460", Offset = "0xAADE60", VA = "0x180AAF460", Slot = "151")]
    public void SendFriendRequest(string id, Callback<FriendsRequestResponse> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB32 token=0x600CB32 RVA=0xAAF460");
    }

    [Token(Token = "0x600CB33")]
    [Address(RVA = "0xAAF7D0", Offset = "0xAAE1D0", VA = "0x180AAF7D0", Slot = "152")]
    public Task<IResult> CancelFriendRequest(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB33 token=0x600CB33 RVA=0xAAF7D0");
    }

    [Token(Token = "0x600CB34")]
    [Address(RVA = "0xAAFAC0", Offset = "0xAAE4C0", VA = "0x180AAFAC0", Slot = "153")]
    public void AcceptFriendRequest(string profileId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB34 token=0x600CB34 RVA=0xAAFAC0");
    }

    [Token(Token = "0x600CB35")]
    [Address(RVA = "0xAAFE10", Offset = "0xAAE810", VA = "0x180AAFE10", Slot = "154")]
    public Task<IResult> AcceptAllFriendRequests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB35 token=0x600CB35 RVA=0xAAFE10");
    }

    [Token(Token = "0x600CB36")]
    [Address(RVA = "0xAAFFD0", Offset = "0xAAE9D0", VA = "0x180AAFFD0", Slot = "155")]
    public void DeclineFriendRequest(string profileId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB36 token=0x600CB36 RVA=0xAAFFD0");
    }

    [Token(Token = "0x600CB37")]
    [Address(RVA = "0xAB0320", Offset = "0xAAED20", VA = "0x180AB0320", Slot = "156")]
    [AsyncStateMachine(typeof(_003CSyncPlatformFriends_003Ed__302))]
    public Task<Result<SteamFriendsResponse>> SyncPlatformFriends(ELinkedPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB37 token=0x600CB37 RVA=0xAB0320");
    }

    [Token(Token = "0x600CB38")]
    [Address(RVA = "0xAB04B0", Offset = "0xAAEEB0", VA = "0x180AB04B0", Slot = "157")]
    public void TransferChatLeadership(string dialogId, string uid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB38 token=0x600CB38 RVA=0xAB04B0");
    }

    [Token(Token = "0x600CB39")]
    [Address(RVA = "0xAB0770", Offset = "0xAAF170", VA = "0x180AB0770", Slot = "158")]
    public void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB39 token=0x600CB39 RVA=0xAB0770");
    }

    [Token(Token = "0x600CB3A")]
    [Address(RVA = "0xAB0AB0", Offset = "0xAAF4B0", VA = "0x180AB0AB0", Slot = "159")]
    public void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3A token=0x600CB3A RVA=0xAB0AB0");
    }

    [Token(Token = "0x600CB3B")]
    [Address(RVA = "0xAB0E70", Offset = "0xAAF870", VA = "0x180AB0E70", Slot = "160")]
    public void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3B token=0x600CB3B RVA=0xAB0E70");
    }

    [Token(Token = "0x600CB3C")]
    [Address(RVA = "0xAB0FA0", Offset = "0xAAF9A0", VA = "0x180AB0FA0", Slot = "161")]
    [AsyncStateMachine(typeof(_003CChatDeleteAllMessages_003Ed__307))]
    public Task<bool> ChatDeleteAllMessages(string dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3C token=0x600CB3C RVA=0xAB0FA0");
    }

    [Token(Token = "0x600CB3D")]
    [Address(RVA = "0xAB1180", Offset = "0xAAFB80", VA = "0x180AB1180", Slot = "162")]
    [AsyncStateMachine(typeof(_003CDeleteDialog_003Ed__308))]
    public Task<bool> DeleteDialog(string dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3D token=0x600CB3D RVA=0xAB1180");
    }

    [Token(Token = "0x600CB3E")]
    [Address(RVA = "0xAB1360", Offset = "0xAAFD60", VA = "0x180AB1360", Slot = "25")]
    public Task<IResult> ArenaManagerItemsTransfer(ArenaEftTransferItem[] items, string traderId, int transferTax)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3E token=0x600CB3E RVA=0xAB1360");
    }

    [Token(Token = "0x600CB3F")]
    [Address(RVA = "0xAB15B0", Offset = "0xAAFFB0", VA = "0x180AB15B0", Slot = "163")]
    public void StartKeepAliveCoroutine(int keepAliveInterval, bool keepAliveStaticInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB3F token=0x600CB3F RVA=0xAB15B0");
    }

    [Token(Token = "0x600CB40")]
    [Address(RVA = "0xAB17D0", Offset = "0xAB01D0", VA = "0x180AB17D0", Slot = "164")]
    public void StopKeepAlive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB40 token=0x600CB40 RVA=0xAB17D0");
    }

    [Token(Token = "0x600CB45")]
    [Address(RVA = "0xAB1C90", Offset = "0xAB0690", VA = "0x180AB1C90", Slot = "169")]
    public Task<bool> ProbeBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB45 token=0x600CB45 RVA=0xAB1C90");
    }

    [Token(Token = "0x600CB46")]
    [Address(RVA = "0xAB1EC0", Offset = "0xAB08C0", VA = "0x180AB1EC0")]
    [AsyncStateMachine(typeof(_003CProbeBackendOnce_003Ed__324))]
    private Task<bool> ProbeBackendOnce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB46 token=0x600CB46 RVA=0xAB1EC0");
    }

    [Token(Token = "0x600CB47")]
    [Address(RVA = "0xAB2040", Offset = "0xAB0A40", VA = "0x180AB2040", Slot = "170")]
    public Task WaitForTransportRestoreAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB47 token=0x600CB47 RVA=0xAB2040");
    }

    [Token(Token = "0x600CB48")]
    [Address(RVA = "0xAB2340", Offset = "0xAB0D40", VA = "0x180AB2340")]
    private void OnHttpTransportLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB48 token=0x600CB48 RVA=0xAB2340");
    }

    [Token(Token = "0x600CB49")]
    [Address(RVA = "0xAB26D0", Offset = "0xAB10D0", VA = "0x180AB26D0")]
    private void OnHttpTransportRestored()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB49 token=0x600CB49 RVA=0xAB26D0");
    }

    [Token(Token = "0x600CB4A")]
    [Address(RVA = "0xAB29A0", Offset = "0xAB13A0", VA = "0x180AB29A0", Slot = "7")]
    protected override void OnRequestFailed(BackendException exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB4A token=0x600CB4A RVA=0xAB29A0");
    }

    [Token(Token = "0x600CB4B")]
    [Address(RVA = "0xAB2B00", Offset = "0xAB1500", VA = "0x180AB2B00", Slot = "171")]
    protected virtual void OnSessionErrorHandler(EBackendErrorCode errorCode, string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB4B token=0x600CB4B RVA=0xAB2B00");
    }

    [Token(Token = "0x600CB4C")]
    [Address(RVA = "0xAB2CA0", Offset = "0xAB16A0", VA = "0x180AB2CA0")]
    private void OnHttpTransportErrorHandled(ERequestErrorHandlingResult handlingResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB4C token=0x600CB4C RVA=0xAB2CA0");
    }

    [Token(Token = "0x600CB4D")]
    [Address(RVA = "0xAB2CC0", Offset = "0xAB16C0", VA = "0x180AB2CC0")]
    private void StopTransportRecovery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB4D token=0x600CB4D RVA=0xAB2CC0");
    }

    [Token(Token = "0x600CB4E")]
    [Address(RVA = "0xAB2E90", Offset = "0xAB1890", VA = "0x180AB2E90", Slot = "172")]
    public void ReadEncyclopedia(string[] ids, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB4E token=0x600CB4E RVA=0xAB2E90");
    }

    [Token(Token = "0x600CB4F")]
    public abstract Task<IResult> RequestBuilds();

    [Token(Token = "0x600CB50")]
    public abstract Task<IResult> SaveMagBuild(MagPreset preset);

    [Token(Token = "0x600CB51")]
    public abstract Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItem[] items);

    [Token(Token = "0x600CB52")]
    public abstract Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItem[] items);

    [Token(Token = "0x600CB53")]
    public abstract Task<IResult> RemoveBuild(MongoID id);

    [Token(Token = "0x600CB54")]
    [Address(RVA = "0xAB2FD0", Offset = "0xAB19D0", VA = "0x180AB2FD0", Slot = "178")]
    public Task SendMetricsJson(string output, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB54 token=0x600CB54 RVA=0xAB2FD0");
    }

    [Token(Token = "0x600CB55")]
    [Address(RVA = "0xAB3320", Offset = "0xAB1D20", VA = "0x180AB3320", Slot = "179")]
    [AsyncStateMachine(typeof(_003CGetTutorialProfile_003Ed__340))]
    public Task<Profile> GetTutorialProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB55 token=0x600CB55 RVA=0xAB3320");
    }

    [Token(Token = "0x600CB56")]
    [Address(RVA = "0xAB34A0", Offset = "0xAB1EA0", VA = "0x180AB34A0", Slot = "180")]
    public Task<StartTutorialInfo> GetTutorialInfo(bool skipTutorial = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB56 token=0x600CB56 RVA=0xAB34A0");
    }

    [Token(Token = "0x600CB57")]
    [Address(RVA = "0xAB3730", Offset = "0xAB2130", VA = "0x180AB3730", Slot = "181")]
    [AsyncStateMachine(typeof(_003CDestroy_003Ed__342))]
    public virtual Task Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB57 token=0x600CB57 RVA=0xAB3730");
    }

    [Token(Token = "0x600CB58")]
    [Address(RVA = "0xAB38E0", Offset = "0xAB22E0", VA = "0x180AB38E0")]
    static ClientBackendSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB58 token=0x600CB58 RVA=0xAB38E0");
    }

    [Token(Token = "0x600CB59")]
    [Address(RVA = "0xAB3990", Offset = "0xAB2390", VA = "0x180AB3990")]
    [CompilerGenerated]
    private bool _003Cget_ActiveProfileStatus_003Eb__178_0(ProfileStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB59 token=0x600CB59 RVA=0xAB3990");
    }

    [Token(Token = "0x600CB5A")]
    [Address(RVA = "0xAB3A00", Offset = "0xAB2400", VA = "0x180AB3A00")]
    [CompilerGenerated]
    private bool _003Cget_ProfileOfPet_003Eb__180_0(Profile p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB5A token=0x600CB5A RVA=0xAB3A00");
    }

    [Token(Token = "0x600CB5B")]
    [Address(RVA = "0xAB3B80", Offset = "0xAB2580", VA = "0x180AB3B80")]
    [CompilerGenerated]
    private bool _003CWaitForAppropriateStatus_003Eg__IsFinished_007C211_0(ref _003C_003Ec__DisplayClass211_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB5B token=0x600CB5B RVA=0xAB3B80");
    }

    [Token(Token = "0x600CB5C")]
    [Address(RVA = "0xAB3BC0", Offset = "0xAB25C0", VA = "0x180AB3BC0")]
    [CompilerGenerated]
    private void _003COnHttpTransportRestored_003Eb__327_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CB5C token=0x600CB5C RVA=0xAB3BC0");
    }
}
