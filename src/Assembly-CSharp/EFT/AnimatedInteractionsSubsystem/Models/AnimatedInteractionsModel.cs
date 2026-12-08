// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimatedInteractionsSubsystem.States;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Models;

[Token(Token = "0x20028DE")]
public class AnimatedInteractionsModel : IAnimatedInteractionsModel
{
    [Token(Token = "0x400E41F")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnInteractionForceResetEvent;

    [Token(Token = "0x400E420")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<byte> m_OnInteractionNeededPlayEvent;

    [Token(Token = "0x400E421")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<AnimatedInteractionCallback> m_OnInteractionStatusChangedEvent;

    [Token(Token = "0x400E422")]
    [FieldOffset(Offset = "0x28")]
    private readonly IInteractionStateBehaviour[] _interactionStateBehaviours;

    [Token(Token = "0x400E423")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<byte, EInteraction> _indexToInteractionDict;

    [Token(Token = "0x400E424")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<EInteraction> _interactionsQueue;

    [Token(Token = "0x400E425")]
    [FieldOffset(Offset = "0x40")]
    private readonly Queue<EInteraction> _interactionsQueueCached;

    [Token(Token = "0x400E426")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<BaseInteractionsModel> _interactionsModel;

    [Token(Token = "0x400E427")]
    [FieldOffset(Offset = "0x50")]
    private bool _canInteract;

    [Token(Token = "0x400E428")]
    [FieldOffset(Offset = "0x51")]
    private bool _isScheduleDenied;

    [Token(Token = "0x400E429")]
    [FieldOffset(Offset = "0x52")]
    private bool _isForceReset;

    [Token(Token = "0x400E42A")]
    [FieldOffset(Offset = "0x53")]
    private EInteraction _currentInteraction;

    [Token(Token = "0x400E42B")]
    [FieldOffset(Offset = "0x54")]
    private AnimatedInteractionInstruction? _currentInstruction;

    [Token(Token = "0x170026B6")]
    public bool CanInteract
    {
        [Token(Token = "0x60100B7")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "11")]
        get
        {
            // Reimplemented token=0x060100B7 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canInteract;
        }
    }

    [Token(Token = "0x170026B7")]
    public bool IsScheduleDenied
    {
        [Token(Token = "0x60100B8")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160", Slot = "12")]
        get
        {
            // Reimplemented token=0x060100B8 nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isScheduleDenied;
        }
    }

    [Token(Token = "0x170026B8")]
    public bool IsInteractionPlaying
    {
        [Token(Token = "0x60100B9")]
        [Address(RVA = "0xED0580", Offset = "0xECEF80", VA = "0x180ED0580", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B9 token=0x60100B9 RVA=0xED0580"); }
    }

    [Token(Token = "0x1400032A")]
    public event Action OnInteractionForceResetEvent
    {
        [Token(Token = "0x60100B1")]
        [Address(RVA = "0xECFF60", Offset = "0xECE960", VA = "0x180ECFF60", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B1 token=0x60100B1 RVA=0xECFF60"); }
        [Token(Token = "0x60100B2")]
        [Address(RVA = "0xED0050", Offset = "0xECEA50", VA = "0x180ED0050", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B2 token=0x60100B2 RVA=0xED0050"); }
    }

    [Token(Token = "0x1400032B")]
    public event Action<byte> OnInteractionNeededPlayEvent
    {
        [Token(Token = "0x60100B3")]
        [Address(RVA = "0xED0140", Offset = "0xECEB40", VA = "0x180ED0140", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B3 token=0x60100B3 RVA=0xED0140"); }
        [Token(Token = "0x60100B4")]
        [Address(RVA = "0xED0250", Offset = "0xECEC50", VA = "0x180ED0250", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B4 token=0x60100B4 RVA=0xED0250"); }
    }

    [Token(Token = "0x1400032C")]
    public event Action<AnimatedInteractionCallback> OnInteractionStatusChangedEvent
    {
        [Token(Token = "0x60100B5")]
        [Address(RVA = "0xED0360", Offset = "0xECED60", VA = "0x180ED0360", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B5 token=0x60100B5 RVA=0xED0360"); }
        [Token(Token = "0x60100B6")]
        [Address(RVA = "0xED0470", Offset = "0xECEE70", VA = "0x180ED0470", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100B6 token=0x60100B6 RVA=0xED0470"); }
    }

    [Token(Token = "0x60100BA")]
    [Address(RVA = "0xED05E0", Offset = "0xECEFE0", VA = "0x180ED05E0")]
    public AnimatedInteractionsModel(IInteractionStateBehaviour[] behaviours)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BA token=0x60100BA RVA=0xED05E0");
    }

    [Token(Token = "0x60100BB")]
    [Address(RVA = "0xED1300", Offset = "0xECFD00", VA = "0x180ED1300", Slot = "14")]
    public void SetInteraction(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BB token=0x60100BB RVA=0xED1300");
    }

    [Token(Token = "0x60100BC")]
    [Address(RVA = "0xED1600", Offset = "0xED0000", VA = "0x180ED1600")]
    private bool IsOperation(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BC token=0x60100BC RVA=0xED1600");
    }

    [Token(Token = "0x60100BD")]
    [Address(RVA = "0xED17F0", Offset = "0xED01F0", VA = "0x180ED17F0", Slot = "13")]
    public void ForceReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BD token=0x60100BD RVA=0xED17F0");
    }

    [Token(Token = "0x60100BE")]
    [Address(RVA = "0xED1850", Offset = "0xED0250", VA = "0x180ED1850")]
    private void ResetQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BE token=0x60100BE RVA=0xED1850");
    }

    [Token(Token = "0x60100BF")]
    [Address(RVA = "0xED1C40", Offset = "0xED0640", VA = "0x180ED1C40", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100BF token=0x60100BF RVA=0xED1C40");
    }

    [Token(Token = "0x60100C0")]
    [Address(RVA = "0xED1C50", Offset = "0xED0650", VA = "0x180ED1C50")]
    private void HandleInstruction(AnimatedInteractionInstruction? instruction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C0 token=0x60100C0 RVA=0xED1C50");
    }

    [Token(Token = "0x60100C1")]
    [Address(RVA = "0xED1D80", Offset = "0xED0780", VA = "0x180ED1D80")]
    private byte GetInteractionIndex(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C1 token=0x60100C1 RVA=0xED1D80");
    }

    [Token(Token = "0x60100C2")]
    [Address(RVA = "0xED1E20", Offset = "0xED0820", VA = "0x180ED1E20")]
    private void InitInteractionStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C2 token=0x60100C2 RVA=0xED1E20");
    }

    [Token(Token = "0x60100C3")]
    [Address(RVA = "0xED20A0", Offset = "0xED0AA0", VA = "0x180ED20A0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C3 token=0x60100C3 RVA=0xED20A0");
    }

    [Token(Token = "0x60100C4")]
    [Address(RVA = "0xED2420", Offset = "0xED0E20", VA = "0x180ED2420")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C4 token=0x60100C4 RVA=0xED2420");
    }

    [Token(Token = "0x60100C5")]
    [Address(RVA = "0xED27A0", Offset = "0xED11A0", VA = "0x180ED27A0")]
    private void OnInteractionStatusChange(AnimatedInteractionCallback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C5 token=0x60100C5 RVA=0xED27A0");
    }

    [Token(Token = "0x60100C6")]
    [Address(RVA = "0xED27F0", Offset = "0xED11F0", VA = "0x180ED27F0")]
    private void ProceedQueueInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100C6 token=0x60100C6 RVA=0xED27F0");
    }
}
