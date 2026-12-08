// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035BE")]
[ExecuteInEditMode]
public class Location : MonoBehaviourSingleton<Location>
{
    [Serializable]
    [Token(Token = "0x20035BF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401137E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401137F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<LootPoint, bool> _003C_003E9__49_0;

        [Token(Token = "0x4011380")]
        [FieldOffset(Offset = "0x10")]
        public static Func<LootPoint, bool> _003C_003E9__49_1;

        [Token(Token = "0x4011381")]
        [FieldOffset(Offset = "0x18")]
        public static Func<LootableContainer, bool> _003C_003E9__49_2;

        [Token(Token = "0x4011382")]
        [FieldOffset(Offset = "0x20")]
        public static Func<LootableContainer, bool> _003C_003E9__49_3;

        [Token(Token = "0x4011383")]
        [FieldOffset(Offset = "0x28")]
        public static Func<TriggerWithId, bool> _003C_003E9__49_4;

        [Token(Token = "0x4011384")]
        [FieldOffset(Offset = "0x30")]
        public static Func<TriggerWithId, EntityId> _003C_003E9__49_5;

        [Token(Token = "0x6014A3D")]
        [Address(RVA = "0x13B6950", Offset = "0x13B5350", VA = "0x1813B6950")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3D token=0x6014A3D RVA=0x13B6950");
        }

        [Token(Token = "0x6014A3E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3E token=0x6014A3E RVA=0x6C2000");
        }

        [Token(Token = "0x6014A3F")]
        [Address(RVA = "0x13B69F0", Offset = "0x13B53F0", VA = "0x1813B69F0")]
        internal bool _003CCollectLootPointsData_003Eb__49_0(LootPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3F token=0x6014A3F RVA=0x13B69F0");
        }

        [Token(Token = "0x6014A40")]
        [Address(RVA = "0x13B6A30", Offset = "0x13B5430", VA = "0x1813B6A30")]
        internal bool _003CCollectLootPointsData_003Eb__49_1(LootPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A40 token=0x6014A40 RVA=0x13B6A30");
        }

        [Token(Token = "0x6014A41")]
        [Address(RVA = "0x13B6A50", Offset = "0x13B5450", VA = "0x1813B6A50")]
        internal bool _003CCollectLootPointsData_003Eb__49_2(LootableContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A41 token=0x6014A41 RVA=0x13B6A50");
        }

        [Token(Token = "0x6014A42")]
        [Address(RVA = "0x13B6A80", Offset = "0x13B5480", VA = "0x1813B6A80")]
        internal bool _003CCollectLootPointsData_003Eb__49_3(LootableContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A42 token=0x6014A42 RVA=0x13B6A80");
        }

        [Token(Token = "0x6014A43")]
        [Address(RVA = "0x13B6B20", Offset = "0x13B5520", VA = "0x1813B6B20")]
        internal bool _003CCollectLootPointsData_003Eb__49_4(TriggerWithId x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A43 token=0x6014A43 RVA=0x13B6B20");
        }

        [Token(Token = "0x6014A44")]
        [Address(RVA = "0x13B6BC0", Offset = "0x13B55C0", VA = "0x1813B6BC0")]
        internal EntityId _003CCollectLootPointsData_003Eb__49_5(TriggerWithId x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A44 token=0x6014A44 RVA=0x13B6BC0");
        }
    }

    [Token(Token = "0x4011371")]
    [FieldOffset(Offset = "0x20")]
    public string SceneId;

    [Token(Token = "0x4011372")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private LootPoint[] ValidLootPoints__BackingField;

    [Token(Token = "0x4011373")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private LootPoint[] EmptyLootPoints__BackingField;

    [Token(Token = "0x4011374")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private LootPoint[] DisabledLootPoints__BackingField;

    [Token(Token = "0x4011375")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private LootPoint[] LootPoints__BackingField;

    [Token(Token = "0x4011376")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private LootableContainer[] ValidLootableContainers__BackingField;

    [Token(Token = "0x4011377")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private LootableContainer[] EmptyLootableContainers__BackingField;

    [Token(Token = "0x4011378")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private LootableContainer[] DisabledLootableContainers__BackingField;

    [Token(Token = "0x4011379")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private LootableContainer[] LootableContainers__BackingField;

    [Token(Token = "0x401137A")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private SpawnPointMarker[] SpawnPointMarkers__BackingField;

    [Token(Token = "0x401137B")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private StationaryWeapon[] Stationary__BackingField;

    [Token(Token = "0x401137C")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private DailyZoneData[] DailyQuestZones__BackingField;

    [Token(Token = "0x401137D")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private LootableContainersGroup[] LootableContainersGroups__BackingField;

    [Token(Token = "0x1700360D")]
    public LootPoint[] ValidLootPoints
    {
        [Token(Token = "0x6014A22")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A22 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ValidLootPoints__BackingField;
        }
        [Token(Token = "0x6014A23")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A23 token=0x6014A23 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700360E")]
    public LootPoint[] EmptyLootPoints
    {
        [Token(Token = "0x6014A24")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A24 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EmptyLootPoints__BackingField;
        }
        [Token(Token = "0x6014A25")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A25 token=0x6014A25 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700360F")]
    public LootPoint[] DisabledLootPoints
    {
        [Token(Token = "0x6014A26")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A26 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisabledLootPoints__BackingField;
        }
        [Token(Token = "0x6014A27")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A27 token=0x6014A27 RVA=0x72C160"); }
    }

    [Token(Token = "0x17003610")]
    public LootPoint[] LootPoints
    {
        [Token(Token = "0x6014A28")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A28 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootPoints__BackingField;
        }
        [Token(Token = "0x6014A29")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A29 token=0x6014A29 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17003611")]
    public LootableContainer[] ValidLootableContainers
    {
        [Token(Token = "0x6014A2A")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A2A nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ValidLootableContainers__BackingField;
        }
        [Token(Token = "0x6014A2B")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A2B token=0x6014A2B RVA=0x718790"); }
    }

    [Token(Token = "0x17003612")]
    public LootableContainer[] EmptyLootableContainers
    {
        [Token(Token = "0x6014A2C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A2C nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EmptyLootableContainers__BackingField;
        }
        [Token(Token = "0x6014A2D")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A2D token=0x6014A2D RVA=0x7226F0"); }
    }

    [Token(Token = "0x17003613")]
    public LootableContainer[] DisabledLootableContainers
    {
        [Token(Token = "0x6014A2E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A2E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisabledLootableContainers__BackingField;
        }
        [Token(Token = "0x6014A2F")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A2F token=0x6014A2F RVA=0x722760"); }
    }

    [Token(Token = "0x17003614")]
    public LootableContainer[] LootableContainers
    {
        [Token(Token = "0x6014A30")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A30 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootableContainers__BackingField;
        }
        [Token(Token = "0x6014A31")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A31 token=0x6014A31 RVA=0x7227D0"); }
    }

    [Token(Token = "0x17003615")]
    public SpawnPointMarker[] SpawnPointMarkers
    {
        [Token(Token = "0x6014A32")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A32 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnPointMarkers__BackingField;
        }
        [Token(Token = "0x6014A33")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A33 token=0x6014A33 RVA=0x722840"); }
    }

    [Token(Token = "0x17003616")]
    public StationaryWeapon[] Stationary
    {
        [Token(Token = "0x6014A34")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A34 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stationary__BackingField;
        }
        [Token(Token = "0x6014A35")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A35 token=0x6014A35 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17003617")]
    public DailyZoneData[] DailyQuestZones
    {
        [Token(Token = "0x6014A36")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A36 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DailyQuestZones__BackingField;
        }
        [Token(Token = "0x6014A37")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A37 token=0x6014A37 RVA=0x722910"); }
    }

    [Token(Token = "0x17003618")]
    public LootableContainersGroup[] LootableContainersGroups
    {
        [Token(Token = "0x6014A38")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A38 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootableContainersGroups__BackingField;
        }
        [Token(Token = "0x6014A39")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A39 token=0x6014A39 RVA=0x722970"); }
    }

    [Token(Token = "0x6014A3A")]
    [Address(RVA = "0x13B5460", Offset = "0x13B3E60", VA = "0x1813B5460")]
    public void CollectLootPointsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3A token=0x6014A3A RVA=0x13B5460");
    }

    [Token(Token = "0x6014A3B")]
    [Address(RVA = "0x13B66F0", Offset = "0x13B50F0", VA = "0x1813B66F0")]
    public Location()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3B token=0x6014A3B RVA=0x13B66F0");
    }

    [Token(Token = "0x6014A3C")]
    [Address(RVA = "0x13B6760", Offset = "0x13B5160", VA = "0x1813B6760")]
    [CompilerGenerated]
    private DailyZoneData _003CCollectLootPointsData_003Eb__49_6(TriggerWithId x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A3C token=0x6014A3C RVA=0x13B6760");
    }
}
