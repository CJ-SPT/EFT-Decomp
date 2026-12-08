// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026C6")]
public class PopperTargetControl : InteractiveShootingRange
{
    [Serializable]
    [Token(Token = "0x20026C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D948")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D949")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ShootTrainingScenario.PhaseSetting, float> _003C_003E9__21_0;

        [Token(Token = "0x600F2F8")]
        [Address(RVA = "0xDE6600", Offset = "0xDE5000", VA = "0x180DE6600")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F8 token=0x600F2F8 RVA=0xDE6600");
        }

        [Token(Token = "0x600F2F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F9 token=0x600F2F9 RVA=0x6C2000");
        }

        [Token(Token = "0x600F2FA")]
        [Address(RVA = "0xDE66A0", Offset = "0xDE50A0", VA = "0x180DE66A0")]
        internal float _003CHandlePhasedTrainingStart_003Eb__21_0(ShootTrainingScenario.PhaseSetting v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2FA token=0x600F2FA RVA=0xDE66A0");
        }
    }

    [Token(Token = "0x20026C8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400D94A")]
        [FieldOffset(Offset = "0x10")]
        public HideoutPlayerOwner owner;

        [Token(Token = "0x400D94B")]
        [FieldOffset(Offset = "0x18")]
        public PopperTargetControl _003C_003E4__this;

        [Token(Token = "0x600F2FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2FB token=0x600F2FB RVA=0x6C2000");
        }

        [Token(Token = "0x600F2FC")]
        [Address(RVA = "0xDE66C0", Offset = "0xDE50C0", VA = "0x180DE66C0")]
        internal void _003CInteractionStates_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2FC token=0x600F2FC RVA=0xDE66C0");
        }

        [Token(Token = "0x600F2FD")]
        [Address(RVA = "0xDE6780", Offset = "0xDE5180", VA = "0x180DE6780")]
        internal void _003CInteractionStates_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2FD token=0x600F2FD RVA=0xDE6780");
        }
    }

    [Token(Token = "0x400D939")]
    [FieldOffset(Offset = "0x60")]
    [Space]
    [SerializeField]
    private RailTargets _railTargets;

    [Token(Token = "0x400D93A")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private PopperTargets _popperTargets;

    [Token(Token = "0x400D93B")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    [SerializeField]
    private SharedTargetControl _sharedTargetControl;

    [Token(Token = "0x400D93C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private PopperTargetStandScenario.Setting _popperTargetStandSettings;

    [Token(Token = "0x400D93D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ShootTrainingScenario.Setting _shootTrainingSettings;

    [Token(Token = "0x400D93E")]
    [FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    private ShootingScoreInterface _shootingScoreInterface;

    [Token(Token = "0x400D93F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AudioSource _clickAudio;

    [Token(Token = "0x400D940")]
    [FieldOffset(Offset = "0x98")]
    private PopperTargetStandScenario _popperTargetStandScenario;

    [Token(Token = "0x400D941")]
    [FieldOffset(Offset = "0xA0")]
    private ShootTrainingScenario _shootTrainingScenario;

    [Token(Token = "0x400D942")]
    [FieldOffset(Offset = "0xA8")]
    private PopperTargetFoldScenario _popperTargetFoldScenario;

    [Token(Token = "0x400D943")]
    [FieldOffset(Offset = "0xB0")]
    private PopperTargetUnfoldScenario _popperTargetUnfoldScenario;

    [Token(Token = "0x400D944")]
    [FieldOffset(Offset = "0xB8")]
    private AvailableInteractionState _prevAvailableInteractionState;

    [Token(Token = "0x400D945")]
    [FieldOffset(Offset = "0xC0")]
    private bool _energized;

    [Token(Token = "0x400D946")]
    [FieldOffset(Offset = "0xC1")]
    private bool _poppersFolded;

    [Token(Token = "0x400D947")]
    [FieldOffset(Offset = "0xC4")]
    private int _bestScore;

    [Token(Token = "0x600F2E2")]
    [Address(RVA = "0xDE4BF0", Offset = "0xDE35F0", VA = "0x180DE4BF0", Slot = "21")]
    public override void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E2 token=0x600F2E2 RVA=0xDE4BF0");
    }

    [Token(Token = "0x600F2E3")]
    [Address(RVA = "0xDE4C20", Offset = "0xDE3620", VA = "0x180DE4C20")]
    public void TurnOnEnergy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E3 token=0x600F2E3 RVA=0xDE4C20");
    }

    [Token(Token = "0x600F2E4")]
    [Address(RVA = "0xDE4C30", Offset = "0xDE3630", VA = "0x180DE4C30")]
    public void TurnOffEnergy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E4 token=0x600F2E4 RVA=0xDE4C30");
    }

    [Token(Token = "0x600F2E5")]
    [Address(RVA = "0xDE4C60", Offset = "0xDE3660", VA = "0x180DE4C60", Slot = "22")]
    public override AvailableInteractionState InteractionStates(HideoutPlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E5 token=0x600F2E5 RVA=0xDE4C60");
    }

    [Token(Token = "0x600F2E6")]
    [Address(RVA = "0xDE5250", Offset = "0xDE3C50", VA = "0x180DE5250")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E6 token=0x600F2E6 RVA=0xDE5250");
    }

    [Token(Token = "0x600F2E7")]
    [Address(RVA = "0xDE5B90", Offset = "0xDE4590", VA = "0x180DE5B90")]
    private void HandleSharedStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E7 token=0x600F2E7 RVA=0xDE5B90");
    }

    [Token(Token = "0x600F2E8")]
    [Address(RVA = "0xDE5BF0", Offset = "0xDE45F0", VA = "0x180DE5BF0")]
    private void HandleSharedStartCancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E8 token=0x600F2E8 RVA=0xDE5BF0");
    }

    [Token(Token = "0x600F2E9")]
    [Address(RVA = "0xDE5C50", Offset = "0xDE4650", VA = "0x180DE5C50")]
    private void HandlePhasedTrainingStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E9 token=0x600F2E9 RVA=0xDE5C50");
    }

    [Token(Token = "0x600F2EA")]
    [Address(RVA = "0xDE6060", Offset = "0xDE4A60", VA = "0x180DE6060")]
    private void HandlePhasedTrainingCancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2EA token=0x600F2EA RVA=0xDE6060");
    }

    [Token(Token = "0x600F2EB")]
    [Address(RVA = "0xDE6060", Offset = "0xDE4A60", VA = "0x180DE6060")]
    private void HandlePhasedTrainingComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2EB token=0x600F2EB RVA=0xDE6060");
    }

    [Token(Token = "0x600F2EC")]
    [Address(RVA = "0xDE60E0", Offset = "0xDE4AE0", VA = "0x180DE60E0")]
    private void HandleFoldStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2EC token=0x600F2EC RVA=0xDE60E0");
    }

    [Token(Token = "0x600F2ED")]
    [Address(RVA = "0xDE6140", Offset = "0xDE4B40", VA = "0x180DE6140")]
    private void UpdateBestScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2ED token=0x600F2ED RVA=0xDE6140");
    }

    [Token(Token = "0x600F2EE")]
    [Address(RVA = "0xDE6290", Offset = "0xDE4C90", VA = "0x180DE6290")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2EE token=0x600F2EE RVA=0xDE6290");
    }

    [Token(Token = "0x600F2EF")]
    [Address(RVA = "0xDE6390", Offset = "0xDE4D90", VA = "0x180DE6390")]
    private void TurnOnTraining()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2EF token=0x600F2EF RVA=0xDE6390");
    }

    [Token(Token = "0x600F2F0")]
    [Address(RVA = "0xDE63E0", Offset = "0xDE4DE0", VA = "0x180DE63E0")]
    private void TurnOffTraining()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F0 token=0x600F2F0 RVA=0xDE63E0");
    }

    [Token(Token = "0x600F2F1")]
    [Address(RVA = "0xDE6420", Offset = "0xDE4E20", VA = "0x180DE6420")]
    private void TurnOnPoppers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F1 token=0x600F2F1 RVA=0xDE6420");
    }

    [Token(Token = "0x600F2F2")]
    [Address(RVA = "0xDE6470", Offset = "0xDE4E70", VA = "0x180DE6470")]
    private void TurnOnPoppersSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F2 token=0x600F2F2 RVA=0xDE6470");
    }

    [Token(Token = "0x600F2F3")]
    [Address(RVA = "0xDE63E0", Offset = "0xDE4DE0", VA = "0x180DE63E0")]
    private void TurnOffPoppers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F3 token=0x600F2F3 RVA=0xDE63E0");
    }

    [Token(Token = "0x600F2F4")]
    [Address(RVA = "0xDE64A0", Offset = "0xDE4EA0", VA = "0x180DE64A0")]
    private void FoldPopperTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F4 token=0x600F2F4 RVA=0xDE64A0");
    }

    [Token(Token = "0x600F2F5")]
    [Address(RVA = "0xDE64F0", Offset = "0xDE4EF0", VA = "0x180DE64F0")]
    private void UnfoldPopperTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F5 token=0x600F2F5 RVA=0xDE64F0");
    }

    [Token(Token = "0x600F2F6")]
    [Address(RVA = "0xDE6540", Offset = "0xDE4F40", VA = "0x180DE6540")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F6 token=0x600F2F6 RVA=0xDE6540");
    }

    [Token(Token = "0x600F2F7")]
    [Address(RVA = "0xDE27D0", Offset = "0xDE11D0", VA = "0x180DE27D0")]
    public PopperTargetControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2F7 token=0x600F2F7 RVA=0xDE27D0");
    }
}
