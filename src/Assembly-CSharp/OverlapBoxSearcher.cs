// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

[Token(Token = "0x20008B5")]
public class OverlapBoxSearcher : IDisposable
{
    [Token(Token = "0x20008B6")]
    public struct ScheduledExecute : IDisposable
    {
        [Token(Token = "0x40032A2")]
        [FieldOffset(Offset = "0x0")]
        public OverlapBoxSearcher Searcher;

        [Token(Token = "0x40032A3")]
        [FieldOffset(Offset = "0x8")]
        public int CommandsCount;

        [Token(Token = "0x40032A4")]
        [FieldOffset(Offset = "0xC")]
        public OverlapBoxJob Job;

        [Token(Token = "0x40032A5")]
        [FieldOffset(Offset = "0x10")]
        public JobHandle Handle;

        [Token(Token = "0x6003D60")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D60 token=0x6003D60 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20008B7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x40032A6")]
        [FieldOffset(Offset = "0x10")]
        public int id;

        [Token(Token = "0x6003D61")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D61 token=0x6003D61 RVA=0x6C2000");
        }

        [Token(Token = "0x6003D62")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CSyncCollider_003Eb__0(OBBTrigger t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D62 token=0x6003D62 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x20008B8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x40032A7")]
        [FieldOffset(Offset = "0x10")]
        public BoxCollider collider;

        [Token(Token = "0x40032A8")]
        [FieldOffset(Offset = "0x18")]
        public int id;

        [Token(Token = "0x6003D63")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D63 token=0x6003D63 RVA=0x6C2000");
        }

        [Token(Token = "0x6003D64")]
        [Address(RVA = "0x1CFCD90", Offset = "0x1CFB790", VA = "0x181CFCD90")]
        internal bool _003CRemoveCollider_003Eb__0(KeyValuePair<int, BoxCollider> kv)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D64 token=0x6003D64 RVA=0x1CFCD90");
        }

        [Token(Token = "0x6003D65")]
        [Address(RVA = "0x18EA290", Offset = "0x18E8C90", VA = "0x1818EA290")]
        internal bool _003CRemoveCollider_003Eb__1(OBBTrigger el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D65 token=0x6003D65 RVA=0x18EA290");
        }
    }

    [Token(Token = "0x4003291")]
    [FieldOffset(Offset = "0x0")]
    public static int PARAMS_INDEX_COUNTER;

    [Token(Token = "0x4003292")]
    private const int MAX_COLLIDERS_CAPACITY = 2048;

    [Token(Token = "0x4003293")]
    private const int COLLIDER_CAPACITY = 32;

    [Token(Token = "0x4003294")]
    private const int MAX_COMMANDS_TO_EXECUTE = 128;

    [Token(Token = "0x4003295")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<BoxCollider> _colliders;

    [Token(Token = "0x4003296")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, BoxCollider> _links;

    [Token(Token = "0x4003297")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<OBBTrigger> _triggers;

    [Token(Token = "0x4003298")]
    [FieldOffset(Offset = "0x28")]
    private readonly BoxOverlapCommandResult[] _commandsResultStage0;

    [Token(Token = "0x4003299")]
    [FieldOffset(Offset = "0x30")]
    private readonly BoxOverlapCommandResult[] _commandsResultStage1;

    [Token(Token = "0x400329A")]
    [FieldOffset(Offset = "0x38")]
    private BoxOverlapCommand[] _commandsStage0;

    [Token(Token = "0x400329B")]
    [FieldOffset(Offset = "0x40")]
    private BoxOverlapCommand[] _commandsStage1;

    [Token(Token = "0x400329C")]
    [FieldOffset(Offset = "0x48")]
    private int _commandsCount;

    [Token(Token = "0x400329D")]
    [FieldOffset(Offset = "0x4C")]
    private readonly int _paramsIndex;

    [Token(Token = "0x400329E")]
    [FieldOffset(Offset = "0x50")]
    private int _triggersIdCounter;

    [Token(Token = "0x400329F")]
    [FieldOffset(Offset = "0x54")]
    private bool _needRebuildTriggers;

    [Token(Token = "0x40032A0")]
    [FieldOffset(Offset = "0x58")]
    private int _stage;

    [Token(Token = "0x40032A1")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool HaveCriticalTriggersCount__BackingField;

    [Token(Token = "0x170009DD")]
    public int RegisteredTriggersCount
    {
        [Token(Token = "0x6003D4E")]
        [Address(RVA = "0x1CFAA70", Offset = "0x1CF9470", VA = "0x181CFAA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D4E token=0x6003D4E RVA=0x1CFAA70"); }
    }

    [Token(Token = "0x170009DE")]
    public bool HaveCriticalTriggersCount
    {
        [Token(Token = "0x6003D4F")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003D4F nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCriticalTriggersCount__BackingField;
        }
        [Token(Token = "0x6003D50")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003D50 nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCriticalTriggersCount__BackingField = value;
        }
    }

    [Token(Token = "0x170009DF")]
    private BoxOverlapCommandResult[] CommandsResultPrev
    {
        [Token(Token = "0x6003D51")]
        [Address(RVA = "0x1CFAAC0", Offset = "0x1CF94C0", VA = "0x181CFAAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D51 token=0x6003D51 RVA=0x1CFAAC0"); }
    }

    [Token(Token = "0x170009E0")]
    private OverlapBoxJob.OverlapBoxJobParameters JobParams
    {
        [Token(Token = "0x6003D52")]
        [Address(RVA = "0x1CFAAD0", Offset = "0x1CF94D0", VA = "0x181CFAAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D52 token=0x6003D52 RVA=0x1CFAAD0"); }
    }

    [Token(Token = "0x6003D53")]
    [Address(RVA = "0x1CFAB50", Offset = "0x1CF9550", VA = "0x181CFAB50")]
    public OverlapBoxSearcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D53 token=0x6003D53 RVA=0x1CFAB50");
    }

    [Token(Token = "0x6003D54")]
    [Address(RVA = "0x1CFB110", Offset = "0x1CF9B10", VA = "0x181CFB110")]
    public int? RegisterCollider(BoxCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D54 token=0x6003D54 RVA=0x1CFB110");
    }

    [Token(Token = "0x6003D55")]
    [Address(RVA = "0x1CFB2F0", Offset = "0x1CF9CF0", VA = "0x181CFB2F0")]
    public void SyncCollider(int id, BoxCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D55 token=0x6003D55 RVA=0x1CFB2F0");
    }

    [Token(Token = "0x6003D56")]
    [Address(RVA = "0x1CFB440", Offset = "0x1CF9E40", VA = "0x181CFB440")]
    public void RemoveCollider(BoxCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D56 token=0x6003D56 RVA=0x1CFB440");
    }

    [Token(Token = "0x6003D57")]
    [Address(RVA = "0x1CFB790", Offset = "0x1CFA190", VA = "0x181CFB790")]
    public void BoxOverlap(
        int index,
        Vector3 center,
        Vector3 halfExtents,
        Quaternion orientation,
        Collider[] result,
        int mask,
        QueryTriggerInteraction queryTriggerInteraction,
        PhysicsExtensions.Worlds.AwaitMultiWorldsOverlapBoxAsyncData asyncData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D57 token=0x6003D57 RVA=0x1CFB790");
    }

    [Token(Token = "0x6003D58")]
    [Address(RVA = "0x1CFBA80", Offset = "0x1CFA480", VA = "0x181CFBA80")]
    public ScheduledExecute Schedule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D58 token=0x6003D58 RVA=0x1CFBA80");
    }

    [Token(Token = "0x6003D59")]
    [Address(RVA = "0x1CFBEE0", Offset = "0x1CFA8E0", VA = "0x181CFBEE0")]
    public void WaitScheduleComplete(ScheduledExecute scheduled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D59 token=0x6003D59 RVA=0x1CFBEE0");
    }

    [Token(Token = "0x6003D5A")]
    [Address(RVA = "0x1CFC210", Offset = "0x1CFAC10", VA = "0x181CFC210", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5A token=0x6003D5A RVA=0x1CFC210");
    }

    [Token(Token = "0x6003D5B")]
    [Address(RVA = "0x1CFC240", Offset = "0x1CFAC40", VA = "0x181CFC240")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5B token=0x6003D5B RVA=0x1CFC240");
    }

    [Token(Token = "0x6003D5C")]
    [Address(RVA = "0x1CFC370", Offset = "0x1CFAD70", VA = "0x181CFC370")]
    private OBBTrigger CreateTrigger(int id, BoxCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5C token=0x6003D5C RVA=0x1CFC370");
    }

    [Token(Token = "0x6003D5D")]
    [Address(RVA = "0x1CFCC50", Offset = "0x1CFB650", VA = "0x181CFCC50")]
    private void CheckTriggersCorrect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5D token=0x6003D5D RVA=0x1CFCC50");
    }

    [Token(Token = "0x6003D5E")]
    [Address(RVA = "0x1CFCD10", Offset = "0x1CFB710", VA = "0x181CFCD10")]
    private BoxCollider GetColliderById(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5E token=0x6003D5E RVA=0x1CFCD10");
    }

    [Token(Token = "0x6003D5F")]
    [Address(RVA = "0x1CFCD80", Offset = "0x1CFB780", VA = "0x181CFCD80")]
    private void NextStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D5F token=0x6003D5F RVA=0x1CFCD80");
    }
}
