// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200355D")]
[ScriptOrder(20500)]
public class LampSystem : ComponentSystem<LampController, LampSystem>
{
    [Token(Token = "0x200355E")]
    public readonly struct TimeOfDaySnapshot
    {
        [Token(Token = "0x4011167")]
        [FieldOffset(Offset = "0x0")]
        public readonly bool IsAvailable;

        [Token(Token = "0x4011168")]
        [FieldOffset(Offset = "0x1")]
        public readonly bool IsDay;

        [Token(Token = "0x4011169")]
        [FieldOffset(Offset = "0x4")]
        public readonly float Hour;

        [Token(Token = "0x6014787")]
        [Address(RVA = "0x1389520", Offset = "0x1387F20", VA = "0x181389520")]
        private TimeOfDaySnapshot(bool isDay, float hour)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014787 token=0x6014787 RVA=0x1389520");
        }

        [Token(Token = "0x6014788")]
        [Address(RVA = "0x1389530", Offset = "0x1387F30", VA = "0x181389530")]
        public static TimeOfDaySnapshot Capture()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014788 token=0x6014788 RVA=0x1389530");
        }
    }

    [Token(Token = "0x401115F")]
    private const int InterLoopBatchCount = 64;

    [Token(Token = "0x4011160")]
    public const int FramesPerFullUpdate = 30;

    [Token(Token = "0x4011161")]
    [FieldOffset(Offset = "0x0")]
    private static JobHandle _logicalUpdateHandle;

    [Token(Token = "0x4011162")]
    [FieldOffset(Offset = "0x10")]
    private static ulong _logicalUpdateGcHandle;

    [Token(Token = "0x4011163")]
    [FieldOffset(Offset = "0x18")]
    private static bool _isLogicalUpdateScheduled;

    [Token(Token = "0x4011164")]
    [FieldOffset(Offset = "0x30")]
    private LampVisualScheduler _visualScheduler;

    [Token(Token = "0x4011165")]
    [FieldOffset(Offset = "0x38")]
    private Camera _mainCamera;

    [Token(Token = "0x4011166")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private static TimeOfDaySnapshot TimeOfDay__BackingField;

    [Token(Token = "0x17003572")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x6014778")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06014778 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003573")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x6014779")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06014779 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003574")]
    public static TimeOfDaySnapshot TimeOfDay
    {
        [Token(Token = "0x601477A")]
        [Address(RVA = "0x1388590", Offset = "0x1386F90", VA = "0x181388590")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477A token=0x601477A RVA=0x1388590"); }
        [Token(Token = "0x601477B")]
        [Address(RVA = "0x13885D0", Offset = "0x1386FD0", VA = "0x1813885D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477B token=0x601477B RVA=0x13885D0"); }
    }

    [Token(Token = "0x601477C")]
    [Address(RVA = "0x1388620", Offset = "0x1387020", VA = "0x181388620")]
    public static void CompleteLogicalUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477C token=0x601477C RVA=0x1388620");
    }

    [Token(Token = "0x601477D")]
    [Address(RVA = "0x1388720", Offset = "0x1387120", VA = "0x181388720", Slot = "8")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477D token=0x601477D RVA=0x1388720");
    }

    [Token(Token = "0x601477E")]
    [Address(RVA = "0x13887E0", Offset = "0x13871E0", VA = "0x1813887E0", Slot = "10")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477E token=0x601477E RVA=0x13887E0");
    }

    [Token(Token = "0x601477F")]
    [Address(RVA = "0x1388CF0", Offset = "0x13876F0", VA = "0x181388CF0", Slot = "11")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601477F token=0x601477F RVA=0x1388CF0");
    }

    [Token(Token = "0x6014780")]
    [Address(RVA = "0x1389000", Offset = "0x1387A00", VA = "0x181389000", Slot = "9")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014780 token=0x6014780 RVA=0x1389000");
    }

    [Token(Token = "0x6014781")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void UpdateComponent(LampController component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014781 token=0x6014781 RVA=0x6C2000");
    }

    [Token(Token = "0x6014782")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected override void LateUpdateComponent(LampController component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014782 token=0x6014782 RVA=0x6C2000");
    }

    [Token(Token = "0x6014783")]
    [Address(RVA = "0x1389070", Offset = "0x1387A70", VA = "0x181389070", Slot = "14")]
    public override void Register(LampController component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014783 token=0x6014783 RVA=0x1389070");
    }

    [Token(Token = "0x6014784")]
    [Address(RVA = "0x1389250", Offset = "0x1387C50", VA = "0x181389250", Slot = "15")]
    public override void Unregister(LampController component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014784 token=0x6014784 RVA=0x1389250");
    }

    [Token(Token = "0x6014785")]
    [Address(RVA = "0x1389350", Offset = "0x1387D50", VA = "0x181389350")]
    private Camera GetCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014785 token=0x6014785 RVA=0x1389350");
    }

    [Token(Token = "0x6014786")]
    [Address(RVA = "0x13894B0", Offset = "0x1387EB0", VA = "0x1813894B0")]
    public LampSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014786 token=0x6014786 RVA=0x13894B0");
    }
}
