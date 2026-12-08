// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003250")]
internal sealed class SpawnSystem : ISpawnSystem
{
    [Token(Token = "0x2003251")]
    internal sealed class InvalidSpawnPoint : ISpawnPoint, IPositionPoint, ISpawnPointCollider
    {
        [Token(Token = "0x40104BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly InvalidSpawnPoint Instance;

        [Token(Token = "0x40104BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly string Id__BackingField;

        [Token(Token = "0x40104C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly string Name__BackingField;

        [Token(Token = "0x40104C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private bool SpawnBlocked__BackingField;

        [Token(Token = "0x40104C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private readonly Vector3 Position__BackingField;

        [Token(Token = "0x40104C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private readonly Quaternion Rotation__BackingField;

        [Token(Token = "0x40104C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private readonly EPlayerSideMask Sides__BackingField;

        [Token(Token = "0x40104C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        [CompilerGenerated]
        private readonly ESpawnCategoryMask Categories__BackingField;

        [Token(Token = "0x40104C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private readonly string Infiltration__BackingField;

        [Token(Token = "0x40104C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private readonly string BotZoneName__BackingField;

        [Token(Token = "0x40104C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly bool IsSnipeZone__BackingField;

        [Token(Token = "0x40104C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        [CompilerGenerated]
        private readonly float DelayToCanSpawnSec__BackingField;

        [Token(Token = "0x40104CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private float NextBornTime__BackingField;

        [Token(Token = "0x40104CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        [CompilerGenerated]
        private int CorePointId__BackingField;

        [Token(Token = "0x40104CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private readonly ISpawnPointCollider Collider__BackingField;

        [Token(Token = "0x17003106")]
        public string Id
        {
            [Token(Token = "0x6013184")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013184 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Id__BackingField;
            }
        }

        [Token(Token = "0x17003107")]
        public string Name
        {
            [Token(Token = "0x6013185")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013185 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Name__BackingField;
            }
        }

        [Token(Token = "0x17003108")]
        public bool SpawnBlocked
        {
            [Token(Token = "0x6013186")]
            [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013186 nativeRVA=0x6C3750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SpawnBlocked__BackingField;
            }
            [Token(Token = "0x6013187")]
            [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "7")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06013187 nativeRVA=0x6C3760.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.SpawnBlocked__BackingField = value;
            }
        }

        [Token(Token = "0x17003109")]
        public Vector3 Position
        {
            [Token(Token = "0x6013188")]
            [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30", Slot = "26")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013188 token=0x6013188 RVA=0x75CC30"); }
        }

        [Token(Token = "0x1700310A")]
        public Quaternion Rotation
        {
            [Token(Token = "0x6013189")]
            [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0", Slot = "9")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013189 token=0x6013189 RVA=0xCD24C0"); }
        }

        [Token(Token = "0x1700310B")]
        public EPlayerSideMask Sides
        {
            [Token(Token = "0x601318A")]
            [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00", Slot = "10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318A nativeRVA=0x759E00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Sides__BackingField;
            }
        }

        [Token(Token = "0x1700310C")]
        public ESpawnCategoryMask Categories
        {
            [Token(Token = "0x601318B")]
            [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0", Slot = "11")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318B nativeRVA=0x954BF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Categories__BackingField;
            }
        }

        [Token(Token = "0x1700310D")]
        public string Infiltration
        {
            [Token(Token = "0x601318C")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "12")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318C nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Infiltration__BackingField;
            }
        }

        [Token(Token = "0x1700310E")]
        public string BotZoneName
        {
            [Token(Token = "0x601318D")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "13")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318D nativeRVA=0x7226E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BotZoneName__BackingField;
            }
        }

        [Token(Token = "0x1700310F")]
        public bool IsSnipeZone
        {
            [Token(Token = "0x601318E")]
            [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "14")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318E nativeRVA=0xC20910.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsSnipeZone__BackingField;
            }
        }

        [Token(Token = "0x17003110")]
        public float DelayToCanSpawnSec
        {
            [Token(Token = "0x601318F")]
            [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20", Slot = "15")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601318F nativeRVA=0xBE6B20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DelayToCanSpawnSec__BackingField;
            }
        }

        [Token(Token = "0x17003111")]
        public float NextBornTime
        {
            [Token(Token = "0x6013190")]
            [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0", Slot = "16")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013190 nativeRVA=0xBE6AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.NextBornTime__BackingField;
            }
            [Token(Token = "0x6013191")]
            [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0", Slot = "17")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06013191 nativeRVA=0xE7E6F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.NextBornTime__BackingField = value;
            }
        }

        [Token(Token = "0x17003112")]
        public int CorePointId
        {
            [Token(Token = "0x6013192")]
            [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0", Slot = "18")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013192 nativeRVA=0x120DAE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CorePointId__BackingField;
            }
            [Token(Token = "0x6013193")]
            [Address(RVA = "0x120DAF0", Offset = "0x120C4F0", VA = "0x18120DAF0", Slot = "19")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06013193 nativeRVA=0x120DAF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CorePointId__BackingField = value;
            }
        }

        [Token(Token = "0x17003113")]
        public ISpawnPointCollider Collider
        {
            [Token(Token = "0x6013194")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013194 nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Collider__BackingField;
            }
        }

        [Token(Token = "0x6013183")]
        [Address(RVA = "0x120DA80", Offset = "0x120C480", VA = "0x18120DA80")]
        private InvalidSpawnPoint()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013183 token=0x6013183 RVA=0x120DA80");
        }

        [Token(Token = "0x6013195")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
        private bool EFT_002EGame_002ESpawning_002EISpawnPointCollider_002EContains(Vector3 point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013195 token=0x6013195 RVA=0x6C3680");
        }

        [Token(Token = "0x6013196")]
        [Address(RVA = "0x120DB00", Offset = "0x120C500", VA = "0x18120DB00", Slot = "28")]
        public string DebugInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013196 token=0x6013196 RVA=0x120DB00");
        }

        [Token(Token = "0x6013197")]
        [Address(RVA = "0x120DB40", Offset = "0x120C540", VA = "0x18120DB40", Slot = "21")]
        public float CalcMultiSpawnDelay(float additionalDelay, BotCreationData creactionData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013197 token=0x6013197 RVA=0x120DB40");
        }

        [Token(Token = "0x6013198")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013198 token=0x6013198 RVA=0x6C2000");
        }

        [Token(Token = "0x6013199")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "23")]
        public bool IsNotCollidedArtillery(ArtilleryShellingControllerServer artilleryShelling)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013199 token=0x6013199 RVA=0x6C3680");
        }

        [Token(Token = "0x601319A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "24")]
        public bool IsInPlayersIndividualLimits(BotCreationData creationData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319A token=0x601319A RVA=0x6C3680");
        }

        [Token(Token = "0x601319B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
        public void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationData creationData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319B token=0x601319B RVA=0x6C2000");
        }

        [Token(Token = "0x601319C")]
        [Address(RVA = "0x120DB50", Offset = "0x120C550", VA = "0x18120DB50")]
        static InvalidSpawnPoint()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319C token=0x601319C RVA=0x120DB50");
        }
    }

    [Token(Token = "0x2003252")]
    internal sealed class Logger : AbstractLogger
    {
        [Token(Token = "0x40104CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private readonly SpawnSystem _system;

        [Token(Token = "0x601319D")]
        [Address(RVA = "0x120DC40", Offset = "0x120C640", VA = "0x18120DC40")]
        internal Logger(SpawnSystem system)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319D token=0x601319D RVA=0x120DC40");
        }

        [Token(Token = "0x601319E")]
        [Address(RVA = "0x120DD10", Offset = "0x120C710", VA = "0x18120DD10")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        internal void Source(IReadOnlyCollection<ISpawnPoint> spawnPoints, [Optional] string sourceName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319E token=0x601319E RVA=0x120DD10");
        }

        [Token(Token = "0x601319F")]
        [Address(RVA = "0x120DE70", Offset = "0x120C870", VA = "0x18120DE70")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        internal void Filtered(IReadOnlyCollection<ISpawnPoint> spawnPoints, [Optional] string sourceName, params (object, object)[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601319F token=0x601319F RVA=0x120DE70");
        }

        [Token(Token = "0x60131A0")]
        [Address(RVA = "0x120E0C0", Offset = "0x120CAC0", VA = "0x18120E0C0")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        internal void Source(IReadOnlyCollection<IPlayer> persons, [Optional] string sourceName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A0 token=0x60131A0 RVA=0x120E0C0");
        }

        [Token(Token = "0x60131A1")]
        [Address(RVA = "0x120E220", Offset = "0x120CC20", VA = "0x18120E220")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        internal void Filtered(IReadOnlyCollection<IPlayer> persons, [Optional] string sourceName, params (object, object)[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A1 token=0x60131A1 RVA=0x120E220");
        }

        [Token(Token = "0x60131A2")]
        [Address(RVA = "0x120E470", Offset = "0x120CE70", VA = "0x18120E470")]
        internal void InvalidSpawnPointSelected([Optional] string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A2 token=0x60131A2 RVA=0x120E470");
        }

        [Token(Token = "0x60131A3")]
        [Address(RVA = "0x120E5C0", Offset = "0x120CFC0", VA = "0x18120E5C0")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        internal void LogNextBornTime(ISpawnPoint spawnPoint, float currentTime, bool isPlayer = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A3 token=0x60131A3 RVA=0x120E5C0");
        }

        [Token(Token = "0x60131A4")]
        [Address(RVA = "0x120E820", Offset = "0x120D220", VA = "0x18120E820")]
        public bool IsTraceEnable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A4 token=0x60131A4 RVA=0x120E820");
        }

        [Token(Token = "0x60131A5")]
        [Address(RVA = "0x120E870", Offset = "0x120D270", VA = "0x18120E870")]
        public void TraceSpawnTime(ISpawnPoint spawnPoint, float time, bool isValid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A5 token=0x60131A5 RVA=0x120E870");
        }

        [Token(Token = "0x60131A6")]
        [Address(RVA = "0x120EB10", Offset = "0x120D510", VA = "0x18120EB10")]
        public void TraceSpawnSide(ISpawnPoint spawnPoint, EPlayerSide? profileDataSide, bool isValid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A6 token=0x60131A6 RVA=0x120EB10");
        }

        [Token(Token = "0x60131A7")]
        [Address(RVA = "0x120EDB0", Offset = "0x120D7B0", VA = "0x18120EDB0")]
        public void TraceSpawnIsNotCollided(ISpawnPoint spawnPoint, IPlayer[] exceptAIPlayers, bool isValid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131A7 token=0x60131A7 RVA=0x120EDB0");
        }
    }

    [Token(Token = "0x2003253")]
    private class SpawnPointsFilteredCollection
    {
        [Token(Token = "0x40104CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly List<ISpawnPoint> _spawnPointsInternal;

        [Token(Token = "0x40104CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly List<ISpawnPoint> _sortingCache;

        [Token(Token = "0x40104D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private int ValidPointsCount__BackingField;

        [Token(Token = "0x17003114")]
        public int ValidPointsCount
        {
            [Token(Token = "0x60131A8")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060131A8 nativeRVA=0x8093C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ValidPointsCount__BackingField;
            }
            [Token(Token = "0x60131A9")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060131A9 nativeRVA=0x8093D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ValidPointsCount__BackingField = value;
            }
        }

        [Token(Token = "0x17003115")]
        public IReadOnlyList<ISpawnPoint> AllPoints
        {
            [Token(Token = "0x60131AA")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AA token=0x60131AA RVA=0x747140"); }
        }

        [Token(Token = "0x17003116")]
        public IReadOnlyList<ISpawnPoint> ValidPointsAlloc
        {
            [Token(Token = "0x60131AB")]
            [Address(RVA = "0x120F590", Offset = "0x120DF90", VA = "0x18120F590")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AB token=0x60131AB RVA=0x120F590"); }
        }

        [Token(Token = "0x60131AC")]
        [Address(RVA = "0x120F690", Offset = "0x120E090", VA = "0x18120F690")]
        public void Insert(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AC token=0x60131AC RVA=0x120F690");
        }

        [Token(Token = "0x60131AD")]
        [Address(RVA = "0x120F6F0", Offset = "0x120E0F0", VA = "0x18120F6F0")]
        public void InsertRange(IEnumerable<ISpawnPoint> points)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AD token=0x60131AD RVA=0x120F6F0");
        }

        [Token(Token = "0x60131AE")]
        [Address(RVA = "0x120F790", Offset = "0x120E190", VA = "0x18120F790")]
        public void ApplyFilter(Func<ISpawnPoint, bool> predicate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AE token=0x60131AE RVA=0x120F790");
        }

        [Token(Token = "0x60131AF")]
        public void ApplySorting<TKey>(Func<ISpawnPoint, TKey> comparer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131AF token=0x60131AF RVA=unavailable");
        }

        [Token(Token = "0x60131B0")]
        public void ApplySortingToNonValid<TKey>(Func<ISpawnPoint, TKey> comparer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B0 token=0x60131B0 RVA=unavailable");
        }

        [Token(Token = "0x60131B1")]
        [Address(RVA = "0x120F8C0", Offset = "0x120E2C0", VA = "0x18120F8C0")]
        public void Shuffle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B1 token=0x60131B1 RVA=0x120F8C0");
        }

        [Token(Token = "0x60131B2")]
        [Address(RVA = "0x120FB60", Offset = "0x120E560", VA = "0x18120FB60")]
        public void ClampPointsCountToMaximum(int maxCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B2 token=0x60131B2 RVA=0x120FB60");
        }

        [Token(Token = "0x60131B3")]
        [Address(RVA = "0x120FBE0", Offset = "0x120E5E0", VA = "0x18120FBE0")]
        public void ResetAllToValid()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B3 token=0x60131B3 RVA=0x120FBE0");
        }

        [Token(Token = "0x60131B4")]
        [Address(RVA = "0x120FC30", Offset = "0x120E630", VA = "0x18120FC30")]
        public void MultiplicatePointOnIndex(int index, int times)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B4 token=0x60131B4 RVA=0x120FC30");
        }

        [Token(Token = "0x60131B5")]
        [Address(RVA = "0x120FD10", Offset = "0x120E710", VA = "0x18120FD10")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B5 token=0x60131B5 RVA=0x120FD10");
        }

        [Token(Token = "0x60131B6")]
        [Address(RVA = "0x120FD80", Offset = "0x120E780", VA = "0x18120FD80")]
        public SpawnPointsFilteredCollection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B6 token=0x60131B6 RVA=0x120FD80");
        }
    }

    [Serializable]
    [Token(Token = "0x2003254")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40104D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40104D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ISpawnPoint, bool> _003C_003E9__13_1;

        [Token(Token = "0x40104D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<IPlayer, string> _003C_003E9__19_0;

        [Token(Token = "0x40104D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ISpawnPoint, string> _003C_003E9__19_2;

        [Token(Token = "0x40104D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ISpawnPoint, string> _003C_003E9__19_4;

        [Token(Token = "0x40104D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<ISpawnPoint, bool> _003C_003E9__21_0;

        [Token(Token = "0x40104D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<ISpawnPoint, bool> _003C_003E9__22_0;

        [Token(Token = "0x40104D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Player, bool> _003C_003E9__22_4;

        [Token(Token = "0x40104D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<ISpawnPoint, bool> _003C_003E9__23_0;

        [Token(Token = "0x40104DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<Player, bool> _003C_003E9__23_4;

        [Token(Token = "0x40104DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<Player, string> _003C_003E9__24_0;

        [Token(Token = "0x60131B7")]
        [Address(RVA = "0x120FEC0", Offset = "0x120E8C0", VA = "0x18120FEC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B7 token=0x60131B7 RVA=0x120FEC0");
        }

        [Token(Token = "0x60131B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B8 token=0x60131B8 RVA=0x6C2000");
        }

        [Token(Token = "0x60131B9")]
        [Address(RVA = "0x120FF60", Offset = "0x120E960", VA = "0x18120FF60")]
        internal bool _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint_003Eb__13_1(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131B9 token=0x60131B9 RVA=0x120FF60");
        }

        [Token(Token = "0x60131BA")]
        [Address(RVA = "0x120FFC0", Offset = "0x120E9C0", VA = "0x18120FFC0")]
        internal string _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__19_0(IPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BA token=0x60131BA RVA=0x120FFC0");
        }

        [Token(Token = "0x60131BB")]
        [Address(RVA = "0x1210160", Offset = "0x120EB60", VA = "0x181210160")]
        internal string _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__19_2(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BB token=0x60131BB RVA=0x1210160");
        }

        [Token(Token = "0x60131BC")]
        [Address(RVA = "0x12101B0", Offset = "0x120EBB0", VA = "0x1812101B0")]
        internal string _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__19_4(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BC token=0x60131BC RVA=0x12101B0");
        }

        [Token(Token = "0x60131BD")]
        [Address(RVA = "0x1210200", Offset = "0x120EC00", VA = "0x181210200")]
        internal bool _003CGetBossOrFollowerSpawnPoints_003Eb__21_0(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BD token=0x60131BD RVA=0x1210200");
        }

        [Token(Token = "0x60131BE")]
        [Address(RVA = "0x1210260", Offset = "0x120EC60", VA = "0x181210260")]
        internal bool _003CGetSeason01SpawnPoints_003Eb__22_0(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BE token=0x60131BE RVA=0x1210260");
        }

        [Token(Token = "0x60131BF")]
        [Address(RVA = "0x12102C0", Offset = "0x120ECC0", VA = "0x1812102C0")]
        internal bool _003CGetSeason01SpawnPoints_003Eb__22_4(Player alivePlayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131BF token=0x60131BF RVA=0x12102C0");
        }

        [Token(Token = "0x60131C0")]
        [Address(RVA = "0x1210350", Offset = "0x120ED50", VA = "0x181210350")]
        internal bool _003CGetPmcSpawnPoints_003Eb__23_0(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C0 token=0x60131C0 RVA=0x1210350");
        }

        [Token(Token = "0x60131C1")]
        [Address(RVA = "0x12102C0", Offset = "0x120ECC0", VA = "0x1812102C0")]
        internal bool _003CGetPmcSpawnPoints_003Eb__23_4(Player alivePlayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C1 token=0x60131C1 RVA=0x12102C0");
        }

        [Token(Token = "0x60131C2")]
        [Address(RVA = "0x12103B0", Offset = "0x120EDB0", VA = "0x1812103B0")]
        internal string _003CAllAlivePotentialEnemiesPlayers_003Eb__24_0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C2 token=0x60131C2 RVA=0x12103B0");
        }
    }

    [Token(Token = "0x2003255")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40104DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IPlayer[] noneGroupPlayers;

        [Token(Token = "0x40104DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ESpawnCategory category;

        [Token(Token = "0x40104DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public EPlayerSide side;

        [Token(Token = "0x40104DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string infiltration;

        [Token(Token = "0x60131C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C3 token=0x60131C3 RVA=0x6C2000");
        }

        [Token(Token = "0x60131C4")]
        [Address(RVA = "0x12104C0", Offset = "0x120EEC0", VA = "0x1812104C0")]
        internal ISpawnPoint _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint_003Eg__SelectInvalidSpawnPoint_007C0(
            IReadOnlyList<ISpawnPoint> list
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C4 token=0x60131C4 RVA=0x12104C0");
        }

        [Token(Token = "0x60131C5")]
        [Address(RVA = "0x1210600", Offset = "0x120F000", VA = "0x181210600")]
        internal bool _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint_003Eb__2(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C5 token=0x60131C5 RVA=0x1210600");
        }

        [Token(Token = "0x60131C6")]
        [Address(RVA = "0x1210670", Offset = "0x120F070", VA = "0x181210670")]
        internal bool _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint_003Eb__3(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C6 token=0x60131C6 RVA=0x1210670");
        }

        [Token(Token = "0x60131C7")]
        [Address(RVA = "0x12106E0", Offset = "0x120F0E0", VA = "0x1812106E0")]
        internal bool _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint_003Eb__4(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C7 token=0x60131C7 RVA=0x12106E0");
        }
    }

    [Token(Token = "0x2003256")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x40104E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3? closestBossPos;

        [Token(Token = "0x40104E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x40104E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreationData profileData;

        [Token(Token = "0x40104E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpawnSystemDebugCollector debugCollector;

        [Token(Token = "0x40104E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IPlayer[] allPlayers;

        [Token(Token = "0x60131C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C8 token=0x60131C8 RVA=0x6C2000");
        }

        [Token(Token = "0x60131C9")]
        [Address(RVA = "0x1210790", Offset = "0x120F190", VA = "0x181210790")]
        internal float _003CSelectAISpawnPoints_003Eb__2(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131C9 token=0x60131C9 RVA=0x1210790");
        }

        [Token(Token = "0x60131CA")]
        [Address(RVA = "0x1210850", Offset = "0x120F250", VA = "0x181210850")]
        internal bool _003CSelectAISpawnPoints_003Eb__3(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CA token=0x60131CA RVA=0x1210850");
        }

        [Token(Token = "0x60131CB")]
        [Address(RVA = "0x12108C0", Offset = "0x120F2C0", VA = "0x1812108C0")]
        internal bool _003CSelectAISpawnPoints_003Eb__4(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CB token=0x60131CB RVA=0x12108C0");
        }

        [Token(Token = "0x60131CC")]
        [Address(RVA = "0x1210930", Offset = "0x120F330", VA = "0x181210930")]
        internal bool _003CSelectAISpawnPoints_003Eb__8(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CC token=0x60131CC RVA=0x1210930");
        }

        [Token(Token = "0x60131CD")]
        [Address(RVA = "0x1210A00", Offset = "0x120F400", VA = "0x181210A00")]
        internal float _003CSelectAISpawnPoints_003Eb__0(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CD token=0x60131CD RVA=0x1210A00");
        }

        [Token(Token = "0x60131CE")]
        [Address(RVA = "0x12108C0", Offset = "0x120F2C0", VA = "0x1812108C0")]
        internal bool _003CSelectAISpawnPoints_003Eb__1(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CE token=0x60131CE RVA=0x12108C0");
        }
    }

    [Token(Token = "0x2003257")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_1
    {
        [Token(Token = "0x40104E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IPlayer[] enemies;

        [Token(Token = "0x40104E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ArtilleryShellingControllerServer artilleryController;

        [Token(Token = "0x40104E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60131CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131CF token=0x60131CF RVA=0x6C2000");
        }

        [Token(Token = "0x60131D0")]
        [Address(RVA = "0x1210A90", Offset = "0x120F490", VA = "0x181210A90")]
        internal bool _003CSelectAISpawnPoints_003Eb__5(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D0 token=0x60131D0 RVA=0x1210A90");
        }

        [Token(Token = "0x60131D1")]
        [Address(RVA = "0x1210AD0", Offset = "0x120F4D0", VA = "0x181210AD0")]
        internal bool _003CSelectAISpawnPoints_003Eb__6(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D1 token=0x60131D1 RVA=0x1210AD0");
        }

        [Token(Token = "0x60131D2")]
        [Address(RVA = "0x1210B00", Offset = "0x120F500", VA = "0x181210B00")]
        internal bool _003CSelectAISpawnPoints_003Eb__7(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D2 token=0x60131D2 RVA=0x1210B00");
        }
    }

    [Token(Token = "0x2003258")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x40104E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HashSet<IPlayer> playersToCheck;

        [Token(Token = "0x40104E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<int> collidedIds;

        [Token(Token = "0x60131D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D3 token=0x60131D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60131D4")]
        [Address(RVA = "0x1210B60", Offset = "0x120F560", VA = "0x181210B60")]
        internal bool _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__1(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D4 token=0x60131D4 RVA=0x1210B60");
        }

        [Token(Token = "0x60131D5")]
        [Address(RVA = "0x1210B90", Offset = "0x120F590", VA = "0x181210B90")]
        internal float _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__3(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D5 token=0x60131D5 RVA=0x1210B90");
        }
    }

    [Token(Token = "0x2003259")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_1
    {
        [Token(Token = "0x40104EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ISpawnPoint point;

        [Token(Token = "0x60131D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D6 token=0x60131D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60131D7")]
        [Address(RVA = "0x1210CD0", Offset = "0x120F6D0", VA = "0x181210CD0")]
        internal float _003CEFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition_003Eb__5(IPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D7 token=0x60131D7 RVA=0x1210CD0");
        }
    }

    [Token(Token = "0x200325A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x40104EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3? position;

        [Token(Token = "0x60131D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D8 token=0x60131D8 RVA=0x6C2000");
        }

        [Token(Token = "0x60131D9")]
        [Address(RVA = "0x1210DB0", Offset = "0x120F7B0", VA = "0x181210DB0")]
        internal float _003CGetBossOrFollowerSpawnPoints_003Eb__1(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131D9 token=0x60131D9 RVA=0x1210DB0");
        }
    }

    [Token(Token = "0x200325B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x40104EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float time;

        [Token(Token = "0x40104ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotCreationData creationData;

        [Token(Token = "0x40104EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<IPlayer> allPotentialEnemiesPlayers;

        [Token(Token = "0x40104EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float dinstancesSum;

        [Token(Token = "0x40104F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<Player> alivePmcPlayers;

        [Token(Token = "0x60131DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DA token=0x60131DA RVA=0x6C2000");
        }

        [Token(Token = "0x60131DB")]
        [Address(RVA = "0x1210E70", Offset = "0x120F870", VA = "0x181210E70")]
        internal bool _003CGetSeason01SpawnPoints_003Eb__1(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DB token=0x60131DB RVA=0x1210E70");
        }

        [Token(Token = "0x60131DC")]
        [Address(RVA = "0x1210EE0", Offset = "0x120F8E0", VA = "0x181210EE0")]
        internal bool _003CGetSeason01SpawnPoints_003Eb__2(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DC token=0x60131DC RVA=0x1210EE0");
        }

        [Token(Token = "0x60131DD")]
        [Address(RVA = "0x1210F50", Offset = "0x120F950", VA = "0x181210F50")]
        internal bool _003CGetSeason01SpawnPoints_003Eb__3(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DD token=0x60131DD RVA=0x1210F50");
        }

        [Token(Token = "0x60131DE")]
        [Address(RVA = "0x1210F80", Offset = "0x120F980", VA = "0x181210F80")]
        internal float _003CGetSeason01SpawnPoints_003Eg__FarestFromAlivePmcPlayersComparer_007C5(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DE token=0x60131DE RVA=0x1210F80");
        }
    }

    [Token(Token = "0x200325C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x40104F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float time;

        [Token(Token = "0x40104F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotCreationData creationData;

        [Token(Token = "0x40104F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<IPlayer> allPotentialEnemiesPlayers;

        [Token(Token = "0x40104F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float dinstancesSum;

        [Token(Token = "0x40104F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<Player> alivePmcPlayers;

        [Token(Token = "0x60131DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131DF token=0x60131DF RVA=0x6C2000");
        }

        [Token(Token = "0x60131E0")]
        [Address(RVA = "0x1210E70", Offset = "0x120F870", VA = "0x181210E70")]
        internal bool _003CGetPmcSpawnPoints_003Eb__1(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E0 token=0x60131E0 RVA=0x1210E70");
        }

        [Token(Token = "0x60131E1")]
        [Address(RVA = "0x1210EE0", Offset = "0x120F8E0", VA = "0x181210EE0")]
        internal bool _003CGetPmcSpawnPoints_003Eb__2(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E1 token=0x60131E1 RVA=0x1210EE0");
        }

        [Token(Token = "0x60131E2")]
        [Address(RVA = "0x1210F50", Offset = "0x120F950", VA = "0x181210F50")]
        internal bool _003CGetPmcSpawnPoints_003Eb__3(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E2 token=0x60131E2 RVA=0x1210F50");
        }

        [Token(Token = "0x60131E3")]
        [Address(RVA = "0x1211200", Offset = "0x120FC00", VA = "0x181211200")]
        internal float _003CGetPmcSpawnPoints_003Eg__FarestFromAlivePmcPlayersComparer_007C5(ISpawnPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E3 token=0x60131E3 RVA=0x1211200");
        }
    }

    [Token(Token = "0x200325D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x40104F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HashSet<WildSpawnType> warnAndEmemiesBotTypes;

        [Token(Token = "0x60131E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E4 token=0x60131E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60131E5")]
        [Address(RVA = "0x1211480", Offset = "0x120FE80", VA = "0x181211480")]
        internal bool _003CAllAlivePotentialEnemiesPlayers_003Eb__1(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E5 token=0x60131E5 RVA=0x1211480");
        }
    }

    [Token(Token = "0x200325E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x40104F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpawnSystemDebugCollector debugLoggerCollector;

        [Token(Token = "0x40104F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float time;

        [Token(Token = "0x40104F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IGetProfileData profileData;

        [Token(Token = "0x40104FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IReadOnlyCollection<IPlayer> carePlayers;

        [Token(Token = "0x40104FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float distanceSqr;

        [Token(Token = "0x40104FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ArtilleryShellingControllerServer artilleryController;

        [Token(Token = "0x60131E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E6 token=0x60131E6 RVA=0x6C2000");
        }

        [Token(Token = "0x60131E7")]
        [Address(RVA = "0x1211500", Offset = "0x120FF00", VA = "0x181211500")]
        internal bool _003CGetSpawnPoint_003Eb__0(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E7 token=0x60131E7 RVA=0x1211500");
        }

        [Token(Token = "0x60131E8")]
        [Address(RVA = "0x1211710", Offset = "0x1210110", VA = "0x181211710")]
        internal bool _003CGetSpawnPoint_003Eb__1(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E8 token=0x60131E8 RVA=0x1211710");
        }
    }

    [Token(Token = "0x200325F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_1
    {
        [Token(Token = "0x40104FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3 playersCenter;

        [Token(Token = "0x60131E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131E9 token=0x60131E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60131EA")]
        [Address(RVA = "0x12118E0", Offset = "0x12102E0", VA = "0x1812118E0")]
        internal float _003CGetSpawnPoint_003Eb__2(ISpawnPoint sp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131EA token=0x60131EA RVA=0x12118E0");
        }
    }

    [Token(Token = "0x40104B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static Logger _logger;

    [Token(Token = "0x40104B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly SpawnSystemSettings _settings;

    [Token(Token = "0x40104B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Func<float> _time;

    [Token(Token = "0x40104BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly IPlayersCollection _players;

    [Token(Token = "0x40104BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private IBotZoneCollection _zones;

    [Token(Token = "0x40104BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private ISpawnPointsCollection _spawnPoints;

    [Token(Token = "0x40104BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly SpawnPointsFilteredCollection _filteredPointsCache;

    [Token(Token = "0x17003105")]
    private AbstractLogger EFT_002EGame_002ESpawning_002EISpawnSystem_002ELogger
    {
        [Token(Token = "0x6013171")]
        [Address(RVA = "0x1204C60", Offset = "0x1203660", VA = "0x181204C60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013171 token=0x6013171 RVA=0x1204C60"); }
    }

    [Token(Token = "0x6013170")]
    [Address(RVA = "0x12047D0", Offset = "0x12031D0", VA = "0x1812047D0")]
    internal SpawnSystem(
        SpawnSystemSettings settings,
        Func<float> time,
        IPlayersCollection players,
        IBotZoneCollection zones,
        ISpawnPointsCollection spawnPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013170 token=0x6013170 RVA=0x12047D0");
    }

    [Token(Token = "0x6013172")]
    [Address(RVA = "0x1204CA0", Offset = "0x12036A0", VA = "0x181204CA0", Slot = "5")]
    private ISpawnPoint EFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectSpawnPoint(
        ESpawnCategory category,
        EPlayerSide side,
        string groupId,
        string teamId,
        IPlayer person,
        string infiltration,
        string profileId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013172 token=0x6013172 RVA=0x1204CA0");
    }

    [Token(Token = "0x6013173")]
    [Address(RVA = "0x12057E0", Offset = "0x12041E0", VA = "0x1812057E0", Slot = "6")]
    private ISpawnPoint EFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectPlayerSavageSpawn(
        ESpawnCategory category,
        string groupId,
        string teamId,
        IPlayer person,
        string zoneName,
        string profileId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013173 token=0x6013173 RVA=0x12057E0");
    }

    [Token(Token = "0x6013174")]
    [Address(RVA = "0x1205EE0", Offset = "0x12048E0", VA = "0x181205EE0", Slot = "7")]
    private List<ISpawnPoint> EFT_002EGame_002ESpawning_002EISpawnSystem_002ESelectAISpawnPoints(
        BotCreationData profileData,
        BotZone zone,
        int maxCount,
        Vector3? closestBossPos,
        [Optional] [DefaultParameterValue(1)] ActionIfNotEnoughPoints mode,
        [Optional] List<BotBossSpawn.BossSpawnProcess> spawnProcess
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013174 token=0x6013174 RVA=0x1205EE0");
    }

    [Token(Token = "0x6013175")]
    [Address(RVA = "0x12060E0", Offset = "0x1204AE0", VA = "0x1812060E0")]
    private static void SetKdToSpawnPoints(BotCreationData profileData, List<ISpawnPoint> selectedPoints, float currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013175 token=0x6013175 RVA=0x12060E0");
    }

    [Token(Token = "0x6013176")]
    [Address(RVA = "0x1206210", Offset = "0x1204C10", VA = "0x181206210", Slot = "13")]
    public bool IsValidSpawn(ISpawnPoint spawnPoint, [NotNull] BotCreationData profileData, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013176 token=0x6013176 RVA=0x1206210");
    }

    [Token(Token = "0x6013177")]
    [Address(RVA = "0x1206570", Offset = "0x1204F70", VA = "0x181206570")]
    [CanBeNull]
    private List<ISpawnPoint> SelectAISpawnPoints(
        [NotNull] BotCreationData profileData,
        [NotNull] BotZone zone,
        int maxCount,
        float time,
        [Optional] Vector3? closestBossPos,
        ActionIfNotEnoughPoints mode = ActionIfNotEnoughPoints.ReturnNothing
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013177 token=0x6013177 RVA=0x1206570");
    }

    [Token(Token = "0x6013178")]
    [Address(RVA = "0x12081D0", Offset = "0x1206BD0", VA = "0x1812081D0", Slot = "8")]
    private bool EFT_002EGame_002ESpawning_002EISpawnSystem_002EValidateSpawnPosition(
        ref Vector3 position,
        BotZone zone,
        IPlayer person,
        BotCreationData data
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013178 token=0x6013178 RVA=0x12081D0");
    }

    [Token(Token = "0x6013179")]
    [Address(RVA = "0x1209730", Offset = "0x1208130", VA = "0x181209730", Slot = "9")]
    private bool EFT_002EGame_002ESpawning_002EISpawnSystem_002ECheckFarthestFromOtherPlayers(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013179 token=0x6013179 RVA=0x1209730");
    }

    [Token(Token = "0x601317A")]
    [Address(RVA = "0x1209D20", Offset = "0x1208720", VA = "0x181209D20")]
    [NotNull]
    private static void GetBossOrFollowerSpawnPoints(
        SpawnPointsFilteredCollection filteredPoints,
        int maxCount,
        [NotNull] BotZone zone,
        [NotNull] IBotZoneCollection zones,
        [CanBeNull] Vector3? closestBossPos
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317A token=0x601317A RVA=0x1209D20");
    }

    [Token(Token = "0x601317B")]
    [Address(RVA = "0x120A9C0", Offset = "0x12093C0", VA = "0x18120A9C0")]
    private static void GetSeason01SpawnPoints(
        SpawnPointsFilteredCollection filteredPoints,
        int maxCount,
        [NotNull] BotZone zone,
        BotCreationData creationData,
        float time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317B token=0x601317B RVA=0x120A9C0");
    }

    [Token(Token = "0x601317C")]
    [Address(RVA = "0x120B050", Offset = "0x1209A50", VA = "0x18120B050")]
    private static void GetPmcSpawnPoints(
        SpawnPointsFilteredCollection filteredPoints,
        int maxCount,
        [NotNull] BotZone zone,
        BotCreationData creationData,
        float time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317C token=0x601317C RVA=0x120B050");
    }

    [Token(Token = "0x601317D")]
    [Address(RVA = "0x120B750", Offset = "0x120A150", VA = "0x18120B750")]
    private static List<IPlayer> AllAlivePotentialEnemiesPlayers(BotDifficulty difficulty, WildSpawnType role, string debugCtxTag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317D token=0x601317D RVA=0x120B750");
    }

    [Token(Token = "0x601317E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [NotNull]
    private static void GetBossOrFollowerSpawnPoints2(
        SpawnPointsFilteredCollection filteredPoints,
        [NotNull] BotZone zone,
        [NotNull] IBotZoneCollection zones,
        [CanBeNull] Vector3? closestBossPos
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317E token=0x601317E RVA=0x6C2000");
    }

    [Token(Token = "0x601317F")]
    [Address(RVA = "0x120C0D0", Offset = "0x120AAD0", VA = "0x18120C0D0")]
    [CanBeNull]
    private static ISpawnPoint GetSpawnPoint(
        [NotNull] IReadOnlyCollection<ISpawnPoint> zoneSpawnPoints,
        [NotNull] IReadOnlyCollection<ISpawnPoint> allSpawnPoints,
        [NotNull] IGetProfileData profileData,
        [NotNull] IReadOnlyCollection<IPlayer> groupPlayers,
        [NotNull] IReadOnlyCollection<IPlayer> noneGroupPlayers,
        [NotNull] IReadOnlyCollection<IPlayer> carePlayers,
        float distanceSqr,
        float time,
        string profileId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601317F token=0x601317F RVA=0x120C0D0");
    }

    [Token(Token = "0x6013180")]
    [Address(RVA = "0x120D690", Offset = "0x120C090", VA = "0x18120D690", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013180 token=0x6013180 RVA=0x120D690");
    }

    [Token(Token = "0x6013181")]
    [Address(RVA = "0x120D9B0", Offset = "0x120C3B0", VA = "0x18120D9B0", Slot = "11")]
    public void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013181 token=0x6013181 RVA=0x120D9B0");
    }

    [Token(Token = "0x6013182")]
    [Address(RVA = "0x120DA00", Offset = "0x120C400", VA = "0x18120DA00", Slot = "12")]
    public bool TryGetSpawnPointById(string id, out ISpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013182 token=0x6013182 RVA=0x120DA00");
    }
}
