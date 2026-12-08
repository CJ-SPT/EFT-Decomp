// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DialogSystem;
using Diz.Resources;
using EFT.Dialogs;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035E4")]
public abstract class DialogEntryPointBase : InteractableObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20035E5")]
    [CompilerGenerated]
    private struct _003CLoadTraderLipSyncSo_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x401141E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401141F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011420")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogEntryPointBase _003C_003E4__this;

        [Token(Token = "0x4011421")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEasyAssets _003CeasyAssets_003E5__2;

        [Token(Token = "0x4011422")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014B02")]
        [Address(RVA = "0x13C6300", Offset = "0x13C4D00", VA = "0x1813C6300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B02 token=0x6014B02 RVA=0x13C6300");
        }

        [Token(Token = "0x6014B03")]
        [Address(RVA = "0x13C68A0", Offset = "0x13C52A0", VA = "0x1813C68A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B03 token=0x6014B03 RVA=0x13C68A0");
        }
    }

    [Token(Token = "0x4011414")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    protected EDialogEntryPoint _entryPoint;

    [Token(Token = "0x4011415")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    [SerializeField]
    protected Profile.ETraderType _dialogueOwner;

    [Token(Token = "0x4011416")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    protected string _actionNameLocaleKey;

    [Token(Token = "0x4011417")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    protected bool _alwaysAvailable;

    [Token(Token = "0x4011418")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected DialogEntryPointAttentionGrabbingNoise _attentionGrabbingNoise;

    [Token(Token = "0x4011419")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected DialogMediaPresenter _dialogMediaPresenter;

    [Token(Token = "0x401141A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected TraderLipSyncSO _traderLipSyncSo;

    [Token(Token = "0x401141B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    protected string _traderId;

    [Token(Token = "0x401141C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    protected Profile.TraderInfo _targetTraderInfo;

    [Token(Token = "0x401141D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    protected bool _isEnabled;

    [Token(Token = "0x17003637")]
    public bool IsEnabled
    {
        [Token(Token = "0x6014AF6")]
        [Address(RVA = "0x13C5510", Offset = "0x13C3F10", VA = "0x1813C5510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF6 token=0x6014AF6 RVA=0x13C5510"); }
    }

    [Token(Token = "0x17003638")]
    public string TraderId
    {
        [Token(Token = "0x6014AF7")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06014AF7 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._traderId;
        }
    }

    [Token(Token = "0x17003639")]
    public EDialogEntryPoint EntryPoint
    {
        [Token(Token = "0x6014AF8")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06014AF8 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._entryPoint;
        }
    }

    [Token(Token = "0x1700363A")]
    protected Profile.ETraderType DialogueOwner
    {
        [Token(Token = "0x6014AF9")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        get
        {
            // Reimplemented token=0x06014AF9 nativeRVA=0x702D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dialogueOwner;
        }
    }

    [Token(Token = "0x1700363B")]
    public string ActionNameLocaleKey
    {
        [Token(Token = "0x6014AFA")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06014AFA nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._actionNameLocaleKey;
        }
    }

    [Token(Token = "0x1700363C")]
    public DialogMediaPresenter DialogMediaMediaPresenter
    {
        [Token(Token = "0x6014AFB")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06014AFB nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dialogMediaPresenter;
        }
    }

    [Token(Token = "0x6014AFC")]
    [Address(RVA = "0x13C5540", Offset = "0x13C3F40", VA = "0x1813C5540", Slot = "20")]
    public virtual void Init(IEnumerable<Trader> traders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AFC token=0x6014AFC RVA=0x13C5540");
    }

    [Token(Token = "0x6014AFD")]
    [Address(RVA = "0x13C5BA0", Offset = "0x13C45A0", VA = "0x1813C5BA0")]
    [AsyncStateMachine(typeof(_003CLoadTraderLipSyncSo_003Ed__23))]
    private Task LoadTraderLipSyncSo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AFD token=0x6014AFD RVA=0x13C5BA0");
    }

    [Token(Token = "0x6014AFE")]
    [Address(RVA = "0x13C5D50", Offset = "0x13C4750", VA = "0x1813C5D50")]
    protected bool TryGetDialogueOwnerTraderMongoId(out MongoID mongoId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AFE token=0x6014AFE RVA=0x13C5D50");
    }

    [Token(Token = "0x6014AFF")]
    protected abstract void UpdateAvailability();

    [Token(Token = "0x6014B00")]
    [Address(RVA = "0x13C5FB0", Offset = "0x13C49B0", VA = "0x1813C5FB0")]
    protected void UpdateMediaEnvironment(bool noiseEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B00 token=0x6014B00 RVA=0x13C5FB0");
    }

    [Token(Token = "0x6014B01")]
    [Address(RVA = "0x13C6240", Offset = "0x13C4C40", VA = "0x1813C6240")]
    protected DialogEntryPointBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B01 token=0x6014B01 RVA=0x13C6240");
    }
}
