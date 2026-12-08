// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommonAssets.Scripts.Game.LabyrinthEvent;
using EFT;
using EFT.Game.Spawning;
using EFT.Passcodes;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace JsonType;

[Token(Token = "0x2001447")]
public class LocationSettings
{
    [Token(Token = "0x2001448")]
    public class LocationInfo
    {
        [Token(Token = "0x4007B49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string BackendUrl;

        [Token(Token = "0x4007B4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public UnparsedData Location;

        [Token(Token = "0x4007B4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public uint crc;

        [Token(Token = "0x6008332")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LocationInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008332 token=0x6008332 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001449")]
    public class Location
    {
        [Token(Token = "0x200144A")]
        public class Limit
        {
            [Token(Token = "0x4007BC9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public object[] items;

            [Token(Token = "0x4007BCA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int min;

            [Token(Token = "0x4007BCB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public int max;

            [Token(Token = "0x600833A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Limit()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833A token=0x600833A RVA=0x6C2000");
            }
        }

        [Token(Token = "0x200144B")]
        public class LootContainer
        {
            [Token(Token = "0x4007BCC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public bool enabled;

            [Token(Token = "0x4007BCD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
            public bool @static;

            [Token(Token = "0x4007BCE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public ELootRarity rarity;

            [Token(Token = "0x4007BCF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public string[] filter;

            [Token(Token = "0x600833B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public LootContainer()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833B token=0x600833B RVA=0x6C2000");
            }
        }

        [Token(Token = "0x200144C")]
        public class LocationBannerLocalization
        {
            [Token(Token = "0x4007BD0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string name;

            [Token(Token = "0x4007BD1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public string description;

            [Token(Token = "0x600833C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public LocationBannerLocalization()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833C token=0x600833C RVA=0x6C2000");
            }
        }

        [Token(Token = "0x200144D")]
        public class AirdropParameters
        {
            [Token(Token = "0x4007BD2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public int PlaneAirdropStartMin;

            [Token(Token = "0x4007BD3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public int PlaneAirdropStartMax;

            [Token(Token = "0x4007BD4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int PlaneAirdropEnd;

            [Token(Token = "0x4007BD5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public float PlaneAirdropChance;

            [Token(Token = "0x4007BD6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public int PlaneAirdropMax;

            [Token(Token = "0x4007BD7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            public int PlaneAirdropCooldownMin;

            [Token(Token = "0x4007BD8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public int PlaneAirdropCooldownMax;

            [Token(Token = "0x4007BD9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            public int AirdropPointDeactivateDistance;

            [Token(Token = "0x4007BDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public int MinPlayersCountToSpawnAirdrop;

            [Token(Token = "0x4007BDB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            public int UnsuccessfulTryPenalty;

            [Token(Token = "0x600833D")]
            [Address(RVA = "0x235DC00", Offset = "0x235C600", VA = "0x18235DC00")]
            public AirdropParameters()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833D token=0x600833D RVA=0x235DC00");
            }
        }

        [Token(Token = "0x200144E")]
        public class BotLocationEvents
        {
            [Token(Token = "0x4007BDC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public BotHalloween2024 Halloween2024;

            [Token(Token = "0x4007BDD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Khorovod Khorovod;

            [Token(Token = "0x4007BDE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public VSRFDespawn VSRFDespawn;

            [Token(Token = "0x600833E")]
            [Address(RVA = "0x235DC40", Offset = "0x235C640", VA = "0x18235DC40")]
            public IEnumerable<CountTypeBotWave> GetEventsProfilesOnStart()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833E token=0x600833E RVA=0x235DC40");
            }

            [Token(Token = "0x600833F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public BotLocationEvents()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600833F token=0x600833F RVA=0x6C2000");
            }
        }

        [Token(Token = "0x200144F")]
        public class BotHalloween2024
        {
            [Token(Token = "0x4007BDF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public int InfectionPercentage;

            [Token(Token = "0x4007BE0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public int MinInfectionPercentage;

            [Token(Token = "0x4007BE1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public List<CrowdAttackSpawnParam> CrowdAttackSpawnParams;

            [Token(Token = "0x4007BE2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public float ZombieMultiplier;

            [Token(Token = "0x4007BE3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
            public int MaxCrowdAttackSpawnLimit;

            [Token(Token = "0x4007BE4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public int CrowdsLimit;

            [Token(Token = "0x4007BE5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
            public float InfectedLookCoeff;

            [Token(Token = "0x4007BE6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public float CrowdCooldownPerPlayerSec;

            [Token(Token = "0x4007BE7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            public float ZombieCallPeriodSec;

            [Token(Token = "0x4007BE8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public float ZombieCallDeltaRadius;

            [Token(Token = "0x4007BE9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
            public float ZombieCallRadiusLimit;

            [Token(Token = "0x4007BEA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public float CrowdAttackBlockRadius;

            [Token(Token = "0x4007BEB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
            public float MinSpawnDistToPlayer;

            [Token(Token = "0x4007BEC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public float TargetPointSearchRadiusLimit;

            [Token(Token = "0x6008340")]
            [Address(RVA = "0x235DC60", Offset = "0x235C660", VA = "0x18235DC60")]
            public float CalcRealInfectionLevel()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008340 token=0x6008340 RVA=0x235DC60");
            }

            [Token(Token = "0x6008341")]
            [Address(RVA = "0x235DCB0", Offset = "0x235C6B0", VA = "0x18235DCB0")]
            public BotHalloween2024()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008341 token=0x6008341 RVA=0x235DCB0");
            }
        }

        [Token(Token = "0x2001450")]
        public class VSRFDespawn
        {
            [Token(Token = "0x4007BED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Dictionary<string, string> EventsZones;

            [Token(Token = "0x6008342")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public VSRFDespawn()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008342 token=0x6008342 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001451")]
        public class Khorovod
        {
            [Token(Token = "0x4007BEE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float Chance;

            [Token(Token = "0x6008343")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Khorovod()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008343 token=0x6008343 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001452")]
        public class CrowdAttackSpawnParam
        {
            [Token(Token = "0x4007BEF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public BotDifficulty Difficulty;

            [Token(Token = "0x4007BF0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public WildSpawnType Role;

            [Token(Token = "0x4007BF1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int Weight;

            [Token(Token = "0x6008344")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public CrowdAttackSpawnParam()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008344 token=0x6008344 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001453")]
        public class LocationBanner
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001454")]
            [CompilerGenerated]
            private struct _003CLoadBannerSprite_003Ed__8 : IAsyncStateMachine
            {
                [Token(Token = "0x4007BF4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x4007BF5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

                [Token(Token = "0x4007BF6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public IImageLoader session;

                [Token(Token = "0x4007BF7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public LocationBanner _003C_003E4__this;

                [Token(Token = "0x4007BF8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter<Sprite> _003C_003Eu__1;

                [Token(Token = "0x600834B")]
                [Address(RVA = "0x235E1B0", Offset = "0x235CBB0", VA = "0x18235E1B0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834B token=0x600834B RVA=0x235E1B0");
                }

                [Token(Token = "0x600834C")]
                [Address(RVA = "0x235E570", Offset = "0x235CF70", VA = "0x18235E570", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834C token=0x600834C RVA=0x235E570");
                }
            }

            [Token(Token = "0x4007BF2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string id;

            [Token(Token = "0x4007BF3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ResourceKey pic;

            [Token(Token = "0x17001356")]
            [JsonIgnore]
            private string ImageUrl
            {
                [Token(Token = "0x6008345")]
                [Address(RVA = "0x235DCC0", Offset = "0x235C6C0", VA = "0x18235DCC0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008345 token=0x6008345 RVA=0x235DCC0"); }
            }

            [Token(Token = "0x17001357")]
            [JsonIgnore]
            public string Name
            {
                [Token(Token = "0x6008346")]
                [Address(RVA = "0x235DD20", Offset = "0x235C720", VA = "0x18235DD20")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008346 token=0x6008346 RVA=0x235DD20"); }
            }

            [Token(Token = "0x17001358")]
            [JsonIgnore]
            public string Description
            {
                [Token(Token = "0x6008347")]
                [Address(RVA = "0x235DD70", Offset = "0x235C770", VA = "0x18235DD70")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008347 token=0x6008347 RVA=0x235DD70"); }
            }

            [Token(Token = "0x6008348")]
            [Address(RVA = "0x235DDC0", Offset = "0x235C7C0", VA = "0x18235DDC0")]
            [AsyncStateMachine(typeof(_003CLoadBannerSprite_003Ed__8))]
            public Task<Sprite> LoadBannerSprite(IImageLoader session)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008348 token=0x6008348 RVA=0x235DDC0");
            }

            [Token(Token = "0x6008349")]
            [Address(RVA = "0x235DFA0", Offset = "0x235C9A0", VA = "0x18235DFA0")]
            public void GetAndAssignSprite(IImageLoader session, Image image, bool resetImage, CancellationToken cancellationToken)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008349 token=0x6008349 RVA=0x235DFA0");
            }

            [Token(Token = "0x600834A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public LocationBanner()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834A token=0x600834A RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x2001455")]
        public class TransitParameters
        {
            [Token(Token = "0x4007BF9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public int id;

            [Token(Token = "0x4007BFA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            public bool active;

            [Token(Token = "0x4007BFB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public string name;

            [Token(Token = "0x4007BFC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public string description;

            [Token(Token = "0x4007BFD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public string conditions;

            [Token(Token = "0x4007BFE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public int activateAfterSec;

            [Token(Token = "0x4007BFF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            public ushort time;

            [Token(Token = "0x4007C00")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public string target;

            [Token(Token = "0x4007C01")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public string location;

            [Token(Token = "0x4007C02")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public bool events;

            [Token(Token = "0x4007C03")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x49")]
            public bool hideIfNoKey;

            [Token(Token = "0x4007C04")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public string referenceConditions;

            [Token(Token = "0x4007C05")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            public bool waitForAllParty;

            [Token(Token = "0x4007C06")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
            public byte maxGroupSize;

            [Token(Token = "0x4007C07")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            public string completedQuestId;

            [NonSerialized]
            [Token(Token = "0x4007C08")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            public bool eventsEnable;

            [Token(Token = "0x600834D")]
            [Address(RVA = "0x235E5E0", Offset = "0x235CFE0", VA = "0x18235E5E0")]
            public TransitParameters()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834D token=0x600834D RVA=0x235E5E0");
            }
        }

        [Token(Token = "0x2001456")]
        public enum EAccessUsageType
        {
            [Token(Token = "0x4007C0A")]
            Menu,

            [Token(Token = "0x4007C0B")]
            Transit,
        }

        [Token(Token = "0x2001457")]
        public sealed class AccessRequirementsByUsage
        {
            [Token(Token = "0x4007C0C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonConverter(typeof(AccessKeyCountDictionaryJsonConverter))]
            public Dictionary<string, int> menu_PVP;

            [Token(Token = "0x4007C0D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonConverter(typeof(AccessKeyCountDictionaryJsonConverter))]
            public Dictionary<string, int> menu_PVE;

            [Token(Token = "0x4007C0E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [JsonConverter(typeof(AccessKeyCountDictionaryJsonConverter))]
            public Dictionary<string, int> transit_PVP;

            [Token(Token = "0x4007C0F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            [JsonConverter(typeof(AccessKeyCountDictionaryJsonConverter))]
            public Dictionary<string, int> transit_PVE;

            [Token(Token = "0x600834E")]
            [Address(RVA = "0x235E8C0", Offset = "0x235D2C0", VA = "0x18235E8C0")]
            public IReadOnlyDictionary<string, int> Get(EGameMode gameMode, EAccessUsageType usageType)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834E token=0x600834E RVA=0x235E8C0");
            }

            [Token(Token = "0x600834F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public AccessRequirementsByUsage()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600834F token=0x600834F RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001458")]
        public enum LocationRules
        {
            [Token(Token = "0x4007C11")]
            Normal,

            [Token(Token = "0x4007C12")]
            AvoidOwnPmc,

            [Token(Token = "0x4007C13")]
            AvoidAllPmc,
        }

        [Serializable]
        [Token(Token = "0x2001459")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4007C14")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4007C15")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<string, bool> _003C_003E9__24_0;

            [Token(Token = "0x6008350")]
            [Address(RVA = "0x235E900", Offset = "0x235D300", VA = "0x18235E900")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008350 token=0x6008350 RVA=0x235E900");
            }

            [Token(Token = "0x6008351")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008351 token=0x6008351 RVA=0x6C2000");
            }

            [Token(Token = "0x6008352")]
            [Address(RVA = "0x235E9A0", Offset = "0x235D3A0", VA = "0x18235E9A0")]
            internal bool _003Cget_NightTimeAllowedLocations_003Eb__24_0(string x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008352 token=0x6008352 RVA=0x235E9A0");
            }
        }

        [Token(Token = "0x4007B4C")]
        public const string TERMINAL_ID = "Terminal";

        [Token(Token = "0x4007B4D")]
        public const string FACTORY_DAY_ID = "factory4_day";

        [Token(Token = "0x4007B4E")]
        public const string FACTORY_NIGHT_ID = "factory4_night";

        [Token(Token = "0x4007B4F")]
        public const string FACTORY_ID = "factory4";

        [Token(Token = "0x4007B50")]
        public const string FACTORY_EVENT_ID = "factory_event";

        [Token(Token = "0x4007B51")]
        public const string LABORATORY_ID = "laboratory";

        [Token(Token = "0x4007B52")]
        public const string LABORATORY_DARK_ID = "laboratory_dark";

        [Token(Token = "0x4007B53")]
        public const string LABORATORY_EVENT_ID = "laboratory_event";

        [Token(Token = "0x4007B54")]
        public const string LABYRINTH = "labyrinth";

        [Token(Token = "0x4007B55")]
        public const string SANDBOX_ID = "Sandbox";

        [Token(Token = "0x4007B56")]
        public const string SANDBOX_HIGH_ID = "Sandbox_high";

        [Token(Token = "0x4007B57")]
        public const string SANDBOX_TUTORIAL_ID = "Sandbox_start";

        [Token(Token = "0x4007B58")]
        public const string TUTORIAL = "Sandbox_start";

        [Token(Token = "0x4007B59")]
        public const string WOODS_ID = "Woods";

        [Token(Token = "0x4007B5A")]
        public const string BIGMAP_ID = "bigmap";

        [Token(Token = "0x4007B5B")]
        public const string SHORELINE_ID = "Shoreline";

        [Token(Token = "0x4007B5C")]
        public const string INTERCHANGE_ID = "Interchange";

        [Token(Token = "0x4007B5D")]
        public const string REZERVBASE_ID = "RezervBase";

        [Token(Token = "0x4007B5E")]
        public const string LIGHTHOUSE_ID = "Lighthouse";

        [Token(Token = "0x4007B5F")]
        public const string TARKOVSTREETS_ID = "TarkovStreets";

        [Token(Token = "0x4007B60")]
        public const string ICEBREAKER_ID = "Icebreaker";

        [Token(Token = "0x4007B61")]
        private const string HIDEOUT_ID = "hideout";

        [Token(Token = "0x4007B62")]
        private const string DEVELOP_ID = "develop";

        [Token(Token = "0x4007B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly string[] AvailableMaps;

        [Token(Token = "0x4007B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool IsSecret;

        [Token(Token = "0x4007B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float IconX;

        [Token(Token = "0x4007B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float IconY;

        [Token(Token = "0x4007B67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string _Id;

        [Token(Token = "0x4007B68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string Id;

        [Token(Token = "0x4007B69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool Enabled;

        [Token(Token = "0x4007B6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
        public bool EnableCoop;

        [Token(Token = "0x4007B6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
        public bool EnableTraining;

        [Token(Token = "0x4007B6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x33")]
        public bool ForceOnlineRaidInPVE;

        [Token(Token = "0x4007B6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public bool ForceOfflineRaidInPVE;

        [Token(Token = "0x4007B6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x35")]
        public bool SavageForceOnlineRaidInPVE;

        [Token(Token = "0x4007B6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x36")]
        public bool SavageForceOfflineRaidInPVE;

        [Token(Token = "0x4007B70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x37")]
        public bool Locked;

        [Token(Token = "0x4007B71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool LockedByQuest;

        [Token(Token = "0x4007B72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool HiddenWhenLockedByQuest;

        [Token(Token = "0x4007B73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string Name;

        [Token(Token = "0x4007B74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ResourceKey Scene;

        [Token(Token = "0x4007B75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public string Description;

        [Token(Token = "0x4007B76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public float Area;

        [Token(Token = "0x4007B77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public int RequiredPlayerLevelMin;

        [Token(Token = "0x4007B78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public int RequiredPlayerLevelMax;

        [Token(Token = "0x4007B79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public string HighLevelLocationId;

        [Token(Token = "0x4007B7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public int matching_min_seconds;

        [Token(Token = "0x4007B7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public int users_gather_seconds;

        [Token(Token = "0x4007B7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public int users_spawn_seconds_n;

        [Token(Token = "0x4007B7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public int users_spawn_seconds_n2;

        [Token(Token = "0x4007B7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public int users_summon_seconds;

        [Token(Token = "0x4007B7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        public int sav_summon_seconds;

        [Token(Token = "0x4007B80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public int session_duration_minutes;

        [Token(Token = "0x4007B81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        public int exit_count;

        [Token(Token = "0x4007B82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public int exit_access_time;

        [Token(Token = "0x4007B83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        public int exit_time;

        [Token(Token = "0x4007B84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public int EscapeTimeLimit;

        [Token(Token = "0x4007B85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
        public int EscapeTimeLimitCoop;

        [Token(Token = "0x4007B86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public int MinDistToExitPoint;

        [Token(Token = "0x4007B87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
        public int MaxBotPerZone;

        [Token(Token = "0x4007B88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public int MaxDistToFreePoint;

        [Token(Token = "0x4007B89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
        public int MinDistToFreePoint;

        [Token(Token = "0x4007B8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public int SpawnSafeDistanceMeters;

        [Token(Token = "0x4007B8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
        public bool NoGroupSpawn;

        [Token(Token = "0x4007B8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB5")]
        public bool OneTimeSpawn;

        [Token(Token = "0x4007B8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public ResourceKey Preview;

        [Token(Token = "0x4007B8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public string[] filter_ex;

        [Token(Token = "0x4007B8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public WildSpawnWave[] waves;

        [Token(Token = "0x4007B90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public MinMaxBots[] MinMaxBots;

        [Token(Token = "0x4007B91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        public BotLocationModifier BotLocationModifier;

        [Token(Token = "0x4007B92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        public NonWaveGroupScenarioData NonWaveGroupScenario;

        [Token(Token = "0x4007B93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        public BossLocationSpawn[] BossLocationSpawn;

        [Token(Token = "0x4007B94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public Limit[] limits;

        [Token(Token = "0x4007B95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
        public Dictionary<string, LootContainer> containers;

        [Token(Token = "0x4007B96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        public LocationBanner[] Banners;

        [Token(Token = "0x4007B97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
        public BotLocationEvents Events;

        [Token(Token = "0x4007B98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
        public LocationLabyrinthTrapsData EventTrapsData;

        [Token(Token = "0x4007B99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        [JsonProperty("transits")]
        public TransitParameters[] transitParameters;

        [Token(Token = "0x4007B9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
        [JsonProperty("PasscodeLocationSettings")]
        public readonly PasscodeLocationSettings PasscodeLocationSettings;

        [Token(Token = "0x4007B9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
        [JsonProperty("FixedLocationWeatherSettings")]
        public readonly FixedWeatherLocationConfig FixedWeatherLocationConfig;

        [Token(Token = "0x4007B9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
        public AirdropParameters[] airdropParameters;

        [Token(Token = "0x4007B9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        public int PmcMaxPlayersInGroup;

        [Token(Token = "0x4007B9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
        public int ScavMaxPlayersInGroup;

        [Token(Token = "0x4007B9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        public int MinGroupSize;

        [Token(Token = "0x4007BA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
        public int MinPlayers;

        [Token(Token = "0x4007BA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
        public int MaxPlayers;

        [Token(Token = "0x4007BA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
        public int PlayersRequestCount;

        [Token(Token = "0x4007BA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
        public int MaxCoopGroup;

        [Token(Token = "0x4007BA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
        public int AveragePlayerLevel;

        [Token(Token = "0x4007BA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
        public int AveragePlayTime;

        [Token(Token = "0x4007BA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
        public LocationRules Rules;

        [Token(Token = "0x4007BA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
        public long UnixDateTime;

        [Token(Token = "0x4007BA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
        public SpawnPointParams[] SpawnPointParams;

        [Token(Token = "0x4007BA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
        public BackendExitTriggerSettings[] exits;

        [Token(Token = "0x4007BAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
        [JsonProperty("secretExits")]
        public BackendSecretExitTriggerSettings[] SecretExits;

        [Token(Token = "0x4007BAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
        public LootData Loot;

        [Token(Token = "0x4007BAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
        public string OpenZones;

        [Token(Token = "0x4007BAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
        public bool OcculsionCullingEnabled;

        [Token(Token = "0x4007BAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x191")]
        public bool DisabledForScav;

        [Token(Token = "0x4007BAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x192")]
        public bool OldSpawn;

        [Token(Token = "0x4007BB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x193")]
        public bool OfflineOldSpawn;

        [Token(Token = "0x4007BB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x194")]
        public bool NewSpawn;

        [Token(Token = "0x4007BB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x195")]
        public bool OfflineNewSpawn;

        [Token(Token = "0x4007BB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x196")]
        public bool NewSpawnForPlayers;

        [Token(Token = "0x4007BB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
        public int BotMax;

        [Token(Token = "0x4007BB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x19C")]
        public int BotMaxPlayer;

        [Token(Token = "0x4007BB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
        public int BotMaxTimePlayer;

        [Token(Token = "0x4007BB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1A4")]
        public int BotStart;

        [Token(Token = "0x4007BB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
        public int BotStartPlayer;

        [Token(Token = "0x4007BB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1AC")]
        public int BotStop;

        [Token(Token = "0x4007BBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
        public int BotSpawnPeriodCheck;

        [Token(Token = "0x4007BBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1B4")]
        public int BotSpawnCountStep;

        [Token(Token = "0x4007BBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
        public int BotSpawnTimeOnMin;

        [Token(Token = "0x4007BBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1BC")]
        public int BotSpawnTimeOnMax;

        [Token(Token = "0x4007BBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
        public int BotSpawnTimeOffMin;

        [Token(Token = "0x4007BBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C4")]
        public int BotSpawnTimeOffMax;

        [Token(Token = "0x4007BC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
        public int BotEasy;

        [Token(Token = "0x4007BC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1CC")]
        public int BotNormal;

        [Token(Token = "0x4007BC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
        public int BotHard;

        [Token(Token = "0x4007BC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1D4")]
        public int BotImpossible;

        [Token(Token = "0x4007BC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
        public int BotAssault;

        [Token(Token = "0x4007BC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1DC")]
        public int BotMarksman;

        [Token(Token = "0x4007BC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
        public string DisabledScavExits;

        [Token(Token = "0x4007BC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
        public AccessRequirementsByUsage access;

        [Token(Token = "0x4007BC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
        public int MinPlayerLvlAccessKeys;

        [Token(Token = "0x17001352")]
        public static IEnumerable<string> NightTimeAllowedLocations
        {
            [Token(Token = "0x6008333")]
            [Address(RVA = "0x235D380", Offset = "0x235BD80", VA = "0x18235D380")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008333 token=0x6008333 RVA=0x235D380"); }
        }

        [Token(Token = "0x17001353")]
        public Vector2 RelativeMapPos
        {
            [Token(Token = "0x6008335")]
            [Address(RVA = "0x235D570", Offset = "0x235BF70", VA = "0x18235D570")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008335 token=0x6008335 RVA=0x235D570"); }
        }

        [Token(Token = "0x17001354")]
        public bool IsHideout
        {
            [Token(Token = "0x6008336")]
            [Address(RVA = "0x235D5A0", Offset = "0x235BFA0", VA = "0x18235D5A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008336 token=0x6008336 RVA=0x235D5A0"); }
        }

        [Token(Token = "0x17001355")]
        [JsonIgnore]
        public string LocalizedName
        {
            [Token(Token = "0x6008337")]
            [Address(RVA = "0x235D620", Offset = "0x235C020", VA = "0x18235D620")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008337 token=0x6008337 RVA=0x235D620"); }
        }

        [Token(Token = "0x6008334")]
        [Address(RVA = "0x235D520", Offset = "0x235BF20", VA = "0x18235D520")]
        public IReadOnlyDictionary<string, int> GetAccessRequirements(EGameMode gameMode, EAccessUsageType usageType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008334 token=0x6008334 RVA=0x235D520");
        }

        [Token(Token = "0x6008338")]
        [Address(RVA = "0x235D6D0", Offset = "0x235C0D0", VA = "0x18235D6D0")]
        public Location()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008338 token=0x6008338 RVA=0x235D6D0");
        }

        [Token(Token = "0x6008339")]
        [Address(RVA = "0x235D8F0", Offset = "0x235C2F0", VA = "0x18235D8F0")]
        static Location()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008339 token=0x6008339 RVA=0x235D8F0");
        }
    }

    [Token(Token = "0x200145A")]
    public class LocationPath
    {
        [Token(Token = "0x4007C16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Source;

        [Token(Token = "0x4007C17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string Destination;

        [Token(Token = "0x4007C18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool Event;

        [Token(Token = "0x6008353")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LocationPath()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008353 token=0x6008353 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4007B46")]
    private const float MAP_SIZE_COEFFICIENT = 1000f;

    [Token(Token = "0x4007B47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Dictionary<string, Location> locations;

    [Token(Token = "0x4007B48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public LocationPath[] paths;

    [Token(Token = "0x6008331")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocationSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008331 token=0x6008331 RVA=0x6C2000");
    }
}
