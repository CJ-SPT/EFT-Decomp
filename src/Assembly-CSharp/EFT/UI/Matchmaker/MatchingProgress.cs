// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E80")]
public class MatchingProgress
{
    [Token(Token = "0x2003E81")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4014344")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<EMatchingStageGroup, bool> _003C0_003E__IsUnskippableStageGroup;
    }

    [Token(Token = "0x4014336")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<string> m_StatusUpdateEvent;

    [Token(Token = "0x4014337")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_MatchingProgressChangedEvent;

    [Token(Token = "0x4014338")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EMatchingStage CurrentStage__BackingField;

    [Token(Token = "0x4014339")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private EMatchingStageGroup CurrentStageGroup__BackingField;

    [Token(Token = "0x401433A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float? CurrentStageProgress__BackingField;

    [Token(Token = "0x401433B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int? EstimateTime__BackingField;

    [Token(Token = "0x401433C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private DateTime StartTime__BackingField;

    [Token(Token = "0x401433D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsAbortAvailable__BackingField;

    [Token(Token = "0x401433E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private int BlockAbortAbilityDurationSeconds__BackingField;

    [Token(Token = "0x401433F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool ShowAbortConfirmationPopup__BackingField;

    [Token(Token = "0x4014340")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x49")]
    [CompilerGenerated]
    private bool IsMatchingAbortRequested__BackingField;

    [Token(Token = "0x4014341")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private EMatchingStage? LastMemorizedDelayedStage__BackingField;

    [Token(Token = "0x4014342")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float? LastMemorizedDelayedStageProgress__BackingField;

    [Token(Token = "0x4014343")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool CanProcessServerStages__BackingField;

    [Token(Token = "0x17003C01")]
    public EMatchingStage CurrentStage
    {
        [Token(Token = "0x6017C80")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C80 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentStage__BackingField;
        }
        [Token(Token = "0x6017C81")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C81 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentStage__BackingField = value;
        }
    }

    [Token(Token = "0x17003C02")]
    public EMatchingStageGroup CurrentStageGroup
    {
        [Token(Token = "0x6017C82")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C82 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentStageGroup__BackingField;
        }
        [Token(Token = "0x6017C83")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C83 nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentStageGroup__BackingField = value;
        }
    }

    [Token(Token = "0x17003C03")]
    public float? CurrentStageProgress
    {
        [Token(Token = "0x6017C84")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C84 token=0x6017C84 RVA=0x7246A0"); }
        [Token(Token = "0x6017C85")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C85 token=0x6017C85 RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x17003C04")]
    public int? EstimateTime
    {
        [Token(Token = "0x6017C86")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C86 token=0x6017C86 RVA=0x78C440"); }
        [Token(Token = "0x6017C87")]
        [Address(RVA = "0x12244D0", Offset = "0x1222ED0", VA = "0x1812244D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C87 token=0x6017C87 RVA=0x12244D0"); }
    }

    [Token(Token = "0x17003C05")]
    public DateTime StartTime
    {
        [Token(Token = "0x6017C88")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C88 token=0x6017C88 RVA=0x72C150"); }
        [Token(Token = "0x6017C89")]
        [Address(RVA = "0xE83430", Offset = "0xE81E30", VA = "0x180E83430")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C89 token=0x6017C89 RVA=0xE83430"); }
    }

    [Token(Token = "0x17003C06")]
    public bool IsAbortAvailable
    {
        [Token(Token = "0x6017C8A")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C8A nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAbortAvailable__BackingField;
        }
        [Token(Token = "0x6017C8B")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C8B nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAbortAvailable__BackingField = value;
        }
    }

    [Token(Token = "0x17003C07")]
    public int BlockAbortAbilityDurationSeconds
    {
        [Token(Token = "0x6017C8C")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C8C nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlockAbortAbilityDurationSeconds__BackingField;
        }
        [Token(Token = "0x6017C8D")]
        [Address(RVA = "0x954C00", Offset = "0x953600", VA = "0x180954C00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C8D nativeRVA=0x954C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BlockAbortAbilityDurationSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x17003C08")]
    public bool ShowAbortConfirmationPopup
    {
        [Token(Token = "0x6017C8E")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C8E nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowAbortConfirmationPopup__BackingField;
        }
        [Token(Token = "0x6017C8F")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C8F nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowAbortConfirmationPopup__BackingField = value;
        }
    }

    [Token(Token = "0x17003C09")]
    public bool IsMatchingAbortRequested
    {
        [Token(Token = "0x6017C90")]
        [Address(RVA = "0x181C230", Offset = "0x181AC30", VA = "0x18181C230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C90 nativeRVA=0x181C230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMatchingAbortRequested__BackingField;
        }
        [Token(Token = "0x6017C91")]
        [Address(RVA = "0x181C240", Offset = "0x181AC40", VA = "0x18181C240")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C91 nativeRVA=0x181C240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMatchingAbortRequested__BackingField = value;
        }
    }

    [Token(Token = "0x17003C0A")]
    public bool CanAbortMatching
    {
        [Token(Token = "0x6017C92")]
        [Address(RVA = "0x181C250", Offset = "0x181AC50", VA = "0x18181C250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C92 token=0x6017C92 RVA=0x181C250"); }
    }

    [Token(Token = "0x17003C0B")]
    public EMatchingStage? LastMemorizedDelayedStage
    {
        [Token(Token = "0x6017C93")]
        [Address(RVA = "0x181C260", Offset = "0x181AC60", VA = "0x18181C260")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C93 token=0x6017C93 RVA=0x181C260"); }
        [Token(Token = "0x6017C94")]
        [Address(RVA = "0x181C270", Offset = "0x181AC70", VA = "0x18181C270")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C94 token=0x6017C94 RVA=0x181C270"); }
    }

    [Token(Token = "0x17003C0C")]
    public float? LastMemorizedDelayedStageProgress
    {
        [Token(Token = "0x6017C95")]
        [Address(RVA = "0x181C280", Offset = "0x181AC80", VA = "0x18181C280")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C95 token=0x6017C95 RVA=0x181C280"); }
        [Token(Token = "0x6017C96")]
        [Address(RVA = "0x181C290", Offset = "0x181AC90", VA = "0x18181C290")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C96 token=0x6017C96 RVA=0x181C290"); }
    }

    [Token(Token = "0x17003C0D")]
    public bool CanProcessServerStages
    {
        [Token(Token = "0x6017C97")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017C97 nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanProcessServerStages__BackingField;
        }
        [Token(Token = "0x6017C98")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017C98 nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanProcessServerStages__BackingField = value;
        }
    }

    [Token(Token = "0x140004DA")]
    public event Action<string> StatusUpdateEvent
    {
        [Token(Token = "0x6017C7C")]
        [Address(RVA = "0x181BE30", Offset = "0x181A830", VA = "0x18181BE30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7C token=0x6017C7C RVA=0x181BE30"); }
        [Token(Token = "0x6017C7D")]
        [Address(RVA = "0x181BF40", Offset = "0x181A940", VA = "0x18181BF40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7D token=0x6017C7D RVA=0x181BF40"); }
    }

    [Token(Token = "0x140004DB")]
    public event Action MatchingProgressChangedEvent
    {
        [Token(Token = "0x6017C7E")]
        [Address(RVA = "0x181C050", Offset = "0x181AA50", VA = "0x18181C050")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7E token=0x6017C7E RVA=0x181C050"); }
        [Token(Token = "0x6017C7F")]
        [Address(RVA = "0x181C140", Offset = "0x181AB40", VA = "0x18181C140")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7F token=0x6017C7F RVA=0x181C140"); }
    }

    [Token(Token = "0x6017C99")]
    [Address(RVA = "0x181C2A0", Offset = "0x181ACA0", VA = "0x18181C2A0")]
    public void Update(EMatchingStage stage, float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C99 token=0x6017C99 RVA=0x181C2A0");
    }

    [Token(Token = "0x6017C9A")]
    [Address(RVA = "0x181C540", Offset = "0x181AF40", VA = "0x18181C540")]
    private void HandleStageUpdate(EMatchingStage stage, float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9A token=0x6017C9A RVA=0x181C540");
    }

    [Token(Token = "0x6017C9B")]
    [Address(RVA = "0x181C800", Offset = "0x181B200", VA = "0x18181C800")]
    private bool CanProcessNextStage(EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9B token=0x6017C9B RVA=0x181C800");
    }

    [Token(Token = "0x6017C9C")]
    [Address(RVA = "0x181CD30", Offset = "0x181B730", VA = "0x18181CD30")]
    private void MemorizeStage(EMatchingStage stage, float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9C token=0x6017C9C RVA=0x181CD30");
    }

    [Token(Token = "0x6017C9D")]
    [Address(RVA = "0x181CF00", Offset = "0x181B900", VA = "0x18181CF00")]
    private void SetCurrentStage(EMatchingStage stage, float? progress, EMatchingStageGroup newStageGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9D token=0x6017C9D RVA=0x181CF00");
    }

    [Token(Token = "0x6017C9E")]
    [Address(RVA = "0x181D280", Offset = "0x181BC80", VA = "0x18181D280")]
    public bool IsPreviousStageGroup(EMatchingStage stage, [Optional] EMatchingStage? comparativeStage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9E token=0x6017C9E RVA=0x181D280");
    }

    [Token(Token = "0x6017C9F")]
    [Address(RVA = "0x181D370", Offset = "0x181BD70", VA = "0x18181D370")]
    public bool IsNextStageGroup(EMatchingStage stage, [Optional] EMatchingStage? comparativeStage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C9F token=0x6017C9F RVA=0x181D370");
    }

    [Token(Token = "0x6017CA0")]
    [Address(RVA = "0x181D460", Offset = "0x181BE60", VA = "0x18181D460")]
    public void SetStartTime(DateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA0 token=0x6017CA0 RVA=0x181D460");
    }

    [Token(Token = "0x6017CA1")]
    [Address(RVA = "0x181D5B0", Offset = "0x181BFB0", VA = "0x18181D5B0")]
    public void SetEstimateTime(int estimateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA1 token=0x6017CA1 RVA=0x181D5B0");
    }

    [Token(Token = "0x6017CA2")]
    [Address(RVA = "0x181D6A0", Offset = "0x181C0A0", VA = "0x18181D6A0")]
    public void SetAbortAvailability(
        bool abortAvailable,
        [Optional] int? blockAbortAbilityDurationSeconds,
        [Optional] bool? showAbortConfirmationPopup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA2 token=0x6017CA2 RVA=0x181D6A0");
    }

    [Token(Token = "0x6017CA3")]
    [Address(RVA = "0x181D850", Offset = "0x181C250", VA = "0x18181D850")]
    public void SetIsMatchingAbortRequested(bool requested)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA3 token=0x6017CA3 RVA=0x181D850");
    }

    [Token(Token = "0x6017CA4")]
    [Address(RVA = "0x181D920", Offset = "0x181C320", VA = "0x18181D920")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA4 token=0x6017CA4 RVA=0x181D920");
    }

    [Token(Token = "0x6017CA5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MatchingProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA5 token=0x6017CA5 RVA=0x6C2000");
    }

    [Token(Token = "0x6017CA6")]
    [Address(RVA = "0xEB6910", Offset = "0xEB5310", VA = "0x180EB6910")]
    [CompilerGenerated]
    private void _003CUpdate_003Eb__56_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CA6 token=0x6017CA6 RVA=0xEB6910");
    }
}
