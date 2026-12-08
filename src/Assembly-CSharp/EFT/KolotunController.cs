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
using EFT.Interactive;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2001AC5")]
public abstract class KolotunController : IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AC6")]
    [CompilerGenerated]
    private struct _003CInitFrostbiteAudioEffect_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x4009C60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int ticksPerPlay;

        [Token(Token = "0x4009C61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600AF80")]
        [Address(RVA = "0x8068C0", Offset = "0x8052C0", VA = "0x1808068C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF80 token=0x600AF80 RVA=0x8068C0");
        }

        [Token(Token = "0x600AF81")]
        [Address(RVA = "0x806CB0", Offset = "0x8056B0", VA = "0x180806CB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF81 token=0x600AF81 RVA=0x806CB0");
        }
    }

    [Token(Token = "0x4009C57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x4009C58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected readonly CancellationTokenSource Cts;

    [Token(Token = "0x4009C59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected readonly KolotunGlobalSettings Settings;

    [Token(Token = "0x4009C5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int EventStage__BackingField;

    [Token(Token = "0x4009C5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly FlameDamageTrigger[] _flames;

    [Token(Token = "0x4009C5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly HashSet<string> _protectiveClothing;

    [Token(Token = "0x170019EB")]
    protected bool IsActive
    {
        [Token(Token = "0x600AF6E")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AF6E nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x600AF6F")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600AF6F nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x170019EC")]
    public int EventStage
    {
        [Token(Token = "0x600AF70")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AF70 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventStage__BackingField;
        }
        [Token(Token = "0x600AF71")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600AF71 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventStage__BackingField = value;
        }
    }

    [Token(Token = "0x600AF72")]
    [Address(RVA = "0x805050", Offset = "0x803A50", VA = "0x180805050")]
    protected KolotunController(KolotunGlobalSettings settings, LocationSettings.Location location, LocationSettings locationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF72 token=0x600AF72 RVA=0x805050");
    }

    [Token(Token = "0x600AF73")]
    [Address(RVA = "0x805620", Offset = "0x804020", VA = "0x180805620")]
    private static bool IsWorkOnLocation(LocationSettings.Location location, LocationSettings locationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF73 token=0x600AF73 RVA=0x805620");
    }

    [Token(Token = "0x600AF74")]
    [Address(RVA = "0x805780", Offset = "0x804180", VA = "0x180805780")]
    public static void ToggleEventEnvironment(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF74 token=0x600AF74 RVA=0x805780");
    }

    [Token(Token = "0x600AF75")]
    [Address(RVA = "0x805A80", Offset = "0x804480", VA = "0x180805A80")]
    private static void DisableEventObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF75 token=0x600AF75 RVA=0x805A80");
    }

    [Token(Token = "0x600AF76")]
    [Address(RVA = "0x805D60", Offset = "0x804760", VA = "0x180805D60")]
    protected bool TryGetBuffName(out string buffName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF76 token=0x600AF76 RVA=0x805D60");
    }

    [Token(Token = "0x600AF77")]
    [Address(RVA = "0x805EC0", Offset = "0x8048C0", VA = "0x180805EC0")]
    protected bool IsProtectedFromCold([NotNull] Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF77 token=0x600AF77 RVA=0x805EC0");
    }

    [Token(Token = "0x600AF78")]
    [Address(RVA = "0x8060D0", Offset = "0x804AD0", VA = "0x1808060D0")]
    private bool IsUnderAlcohol(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF78 token=0x600AF78 RVA=0x8060D0");
    }

    [Token(Token = "0x600AF79")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
    protected virtual bool IsInDoor(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF79 token=0x600AF79 RVA=0x6C3680");
    }

    [Token(Token = "0x600AF7A")]
    [Address(RVA = "0x806200", Offset = "0x804C00", VA = "0x180806200")]
    private bool IsNearFire(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7A token=0x600AF7A RVA=0x806200");
    }

    [Token(Token = "0x600AF7B")]
    [Address(RVA = "0x8063E0", Offset = "0x804DE0", VA = "0x1808063E0", Slot = "6")]
    protected virtual bool IsInsideBTR(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7B token=0x600AF7B RVA=0x8063E0");
    }

    [Token(Token = "0x600AF7C")]
    [Address(RVA = "0x806400", Offset = "0x804E00", VA = "0x180806400")]
    private bool IsHeatWeather(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7C token=0x600AF7C RVA=0x806400");
    }

    [Token(Token = "0x600AF7D")]
    [Address(RVA = "0x8065D0", Offset = "0x804FD0", VA = "0x1808065D0")]
    public static bool IsEventActive(out KolotunController eventController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7D token=0x600AF7D RVA=0x8065D0");
    }

    [Token(Token = "0x600AF7E")]
    [Address(RVA = "0x8066A0", Offset = "0x8050A0", VA = "0x1808066A0", Slot = "7")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7E token=0x600AF7E RVA=0x8066A0");
    }

    [Token(Token = "0x600AF7F")]
    [Address(RVA = "0x806710", Offset = "0x805110", VA = "0x180806710")]
    [AsyncStateMachine(typeof(_003CInitFrostbiteAudioEffect_003Ed__25))]
    private Task InitFrostbiteAudioEffect(int ticksPerPlay, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF7F token=0x600AF7F RVA=0x806710");
    }
}
