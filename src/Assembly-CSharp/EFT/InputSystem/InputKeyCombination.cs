// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002329")]
public class InputKeyCombination : InputCombination
{
    [Token(Token = "0x200232A")]
    protected enum EKeyState
    {
        [Token(Token = "0x400CA65")]
        ClickIdling,

        [Token(Token = "0x400CA66")]
        ClickWaitForRelease,

        [Token(Token = "0x400CA67")]
        ContinuousIdling,

        [Token(Token = "0x400CA68")]
        ContinuousPressed,

        [Token(Token = "0x400CA69")]
        LongTapPressed,

        [Token(Token = "0x400CA6A")]
        LongTapWaitForRelease,

        [Token(Token = "0x400CA6B")]
        ReleaseIdling,

        [Token(Token = "0x400CA6C")]
        ReleasePressed,

        [Token(Token = "0x400CA6D")]
        ReleaseStuck,

        [Token(Token = "0x400CA6E")]
        DoubleClickIdling,

        [Token(Token = "0x400CA6F")]
        WaitingForFirstRelease,

        [Token(Token = "0x400CA70")]
        WaitingForSecondPress,

        [Token(Token = "0x400CA71")]
        WaitingForSecondRelease,
    }

    [Token(Token = "0x200232B")]
    protected abstract class KeyCombinationState
    {
        [Token(Token = "0x400CA72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        protected readonly InputKeyCombination KeyCombination;

        [Token(Token = "0x600E0C2")]
        public abstract ECommand GetCommand(float deltaTime);

        [Token(Token = "0x600E0C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public virtual void Enter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C3 token=0x600E0C3 RVA=0x6C2000");
        }

        [Token(Token = "0x600E0C4")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        protected KeyCombinationState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C4 token=0x600E0C4 RVA=0x700780");
        }

        [Token(Token = "0x600E0C5")]
        [Address(RVA = "0xC6F960", Offset = "0xC6E360", VA = "0x180C6F960", Slot = "6")]
        protected virtual ECommand GetCommandInternal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C5 token=0x600E0C5 RVA=0xC6F960");
        }

        [Token(Token = "0x600E0C6")]
        [Address(RVA = "0xC6F980", Offset = "0xC6E380", VA = "0x180C6F980")]
        protected void HandleKeys(bool justForThisFrame)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C6 token=0x600E0C6 RVA=0xC6F980");
        }

        [Token(Token = "0x600E0C7")]
        [Address(RVA = "0xC6FB00", Offset = "0xC6E500", VA = "0x180C6FB00")]
        protected void HandleNotUsedKeys(bool justForThisFrame)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C7 token=0x600E0C7 RVA=0xC6FB00");
        }

        [Token(Token = "0x600E0C8")]
        [Address(RVA = "0xC6FC80", Offset = "0xC6E680", VA = "0x180C6FC80")]
        protected void UnhandleKeys([Optional] EKeyPress? restoreValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C8 token=0x600E0C8 RVA=0xC6FC80");
        }

        [Token(Token = "0x600E0C9")]
        [Address(RVA = "0xC6FE20", Offset = "0xC6E820", VA = "0x180C6FE20")]
        protected bool GetKeysStatus(out EKeyPress keysStatus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C9 token=0x600E0C9 RVA=0xC6FE20");
        }
    }

    [Token(Token = "0x200232C")]
    private abstract class WaitForReleaseState : KeyCombinationState
    {
        [Token(Token = "0x600E0CA")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        protected WaitForReleaseState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0CA token=0x600E0CA RVA=0x700780");
        }

        [Token(Token = "0x600E0CB")]
        protected abstract EKeyState GetBaseState();

        [Token(Token = "0x600E0CC")]
        [Address(RVA = "0xC700B0", Offset = "0xC6EAB0", VA = "0x180C700B0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0CC token=0x600E0CC RVA=0xC700B0");
        }
    }

    [Token(Token = "0x200232D")]
    private abstract class LongActionState : KeyCombinationState
    {
        [Token(Token = "0x600E0CD")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        protected LongActionState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0CD token=0x600E0CD RVA=0x700780");
        }

        [Token(Token = "0x600E0CE")]
        [Address(RVA = "0xC70150", Offset = "0xC6EB50", VA = "0x180C70150")]
        protected bool TimeIsOut(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0CE token=0x600E0CE RVA=0xC70150");
        }
    }

    [Token(Token = "0x200232E")]
    private sealed class EmptyState : KeyCombinationState
    {
        [Token(Token = "0x600E0CF")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public EmptyState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0CF token=0x600E0CF RVA=0x700780");
        }

        [Token(Token = "0x600E0D0")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D0 token=0x600E0D0 RVA=0x6C36F0");
        }
    }

    [Token(Token = "0x200232F")]
    protected class ContinuousIdlingState : KeyCombinationState
    {
        [Token(Token = "0x600E0D1")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ContinuousIdlingState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D1 token=0x600E0D1 RVA=0x700780");
        }

        [Token(Token = "0x600E0D2")]
        [Address(RVA = "0xC70180", Offset = "0xC6EB80", VA = "0x180C70180", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D2 token=0x600E0D2 RVA=0xC70180");
        }

        [Token(Token = "0x600E0D3")]
        [Address(RVA = "0xC701E0", Offset = "0xC6EBE0", VA = "0x180C701E0")]
        protected bool CanProcess()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D3 token=0x600E0D3 RVA=0xC701E0");
        }
    }

    [Token(Token = "0x2002330")]
    protected class ContinuousPressedState : KeyCombinationState
    {
        [Token(Token = "0x600E0D4")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ContinuousPressedState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D4 token=0x600E0D4 RVA=0x700780");
        }

        [Token(Token = "0x600E0D5")]
        [Address(RVA = "0xC70220", Offset = "0xC6EC20", VA = "0x180C70220", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D5 token=0x600E0D5 RVA=0xC70220");
        }
    }

    [Token(Token = "0x2002331")]
    private sealed class LongTapPressedState : LongActionState
    {
        [Token(Token = "0x600E0D6")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public LongTapPressedState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D6 token=0x600E0D6 RVA=0x700780");
        }

        [Token(Token = "0x600E0D7")]
        [Address(RVA = "0xC702B0", Offset = "0xC6ECB0", VA = "0x180C702B0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D7 token=0x600E0D7 RVA=0xC702B0");
        }

        [Token(Token = "0x600E0D8")]
        [Address(RVA = "0xC703A0", Offset = "0xC6EDA0", VA = "0x180C703A0", Slot = "5")]
        public override void Enter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D8 token=0x600E0D8 RVA=0xC703A0");
        }
    }

    [Token(Token = "0x2002332")]
    private sealed class LongTapWaitForReleaseState : WaitForReleaseState
    {
        [Token(Token = "0x600E0D9")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public LongTapWaitForReleaseState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0D9 token=0x600E0D9 RVA=0x700780");
        }

        [Token(Token = "0x600E0DA")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "7")]
        protected override EKeyState GetBaseState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DA token=0x600E0DA RVA=0x90B070");
        }
    }

    [Token(Token = "0x2002333")]
    private sealed class DoubleClickIdlingState : KeyCombinationState
    {
        [Token(Token = "0x600E0DB")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public DoubleClickIdlingState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DB token=0x600E0DB RVA=0x700780");
        }

        [Token(Token = "0x600E0DC")]
        [Address(RVA = "0xC703D0", Offset = "0xC6EDD0", VA = "0x180C703D0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DC token=0x600E0DC RVA=0xC703D0");
        }
    }

    [Token(Token = "0x2002334")]
    private sealed class WaitingForFirstReleaseState : LongActionState
    {
        [Token(Token = "0x600E0DD")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public WaitingForFirstReleaseState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DD token=0x600E0DD RVA=0x700780");
        }

        [Token(Token = "0x600E0DE")]
        [Address(RVA = "0xC70430", Offset = "0xC6EE30", VA = "0x180C70430", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DE token=0x600E0DE RVA=0xC70430");
        }

        [Token(Token = "0x600E0DF")]
        [Address(RVA = "0xC703A0", Offset = "0xC6EDA0", VA = "0x180C703A0", Slot = "5")]
        public override void Enter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0DF token=0x600E0DF RVA=0xC703A0");
        }
    }

    [Token(Token = "0x2002335")]
    private sealed class WaitingForSecondPressState : LongActionState
    {
        [Token(Token = "0x600E0E0")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public WaitingForSecondPressState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E0 token=0x600E0E0 RVA=0x700780");
        }

        [Token(Token = "0x600E0E1")]
        [Address(RVA = "0xC70520", Offset = "0xC6EF20", VA = "0x180C70520", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E1 token=0x600E0E1 RVA=0xC70520");
        }
    }

    [Token(Token = "0x2002336")]
    private sealed class WaitingForSecondReleaseState : LongActionState
    {
        [Token(Token = "0x600E0E2")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public WaitingForSecondReleaseState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E2 token=0x600E0E2 RVA=0x700780");
        }

        [Token(Token = "0x600E0E3")]
        [Address(RVA = "0xC70610", Offset = "0xC6F010", VA = "0x180C70610", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E3 token=0x600E0E3 RVA=0xC70610");
        }
    }

    [Token(Token = "0x2002337")]
    private sealed class ClickIdlingState : KeyCombinationState
    {
        [Token(Token = "0x600E0E4")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ClickIdlingState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E4 token=0x600E0E4 RVA=0x700780");
        }

        [Token(Token = "0x600E0E5")]
        [Address(RVA = "0xC70740", Offset = "0xC6F140", VA = "0x180C70740", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E5 token=0x600E0E5 RVA=0xC70740");
        }
    }

    [Token(Token = "0x2002338")]
    private sealed class ClickWaitForReleaseState : WaitForReleaseState
    {
        [Token(Token = "0x600E0E6")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ClickWaitForReleaseState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E6 token=0x600E0E6 RVA=0x700780");
        }

        [Token(Token = "0x600E0E7")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        protected override EKeyState GetBaseState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E7 token=0x600E0E7 RVA=0x6C36F0");
        }
    }

    [Token(Token = "0x2002339")]
    private sealed class ReleaseIdlingState : KeyCombinationState
    {
        [Token(Token = "0x600E0E8")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ReleaseIdlingState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E8 token=0x600E0E8 RVA=0x700780");
        }

        [Token(Token = "0x600E0E9")]
        [Address(RVA = "0xC707C0", Offset = "0xC6F1C0", VA = "0x180C707C0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0E9 token=0x600E0E9 RVA=0xC707C0");
        }
    }

    [Token(Token = "0x200233A")]
    private sealed class ReleasePressedState : KeyCombinationState
    {
        [Token(Token = "0x600E0EA")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ReleasePressedState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0EA token=0x600E0EA RVA=0x700780");
        }

        [Token(Token = "0x600E0EB")]
        [Address(RVA = "0xC70820", Offset = "0xC6F220", VA = "0x180C70820", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0EB token=0x600E0EB RVA=0xC70820");
        }
    }

    [Token(Token = "0x200233B")]
    private sealed class ReleaseStuckState : KeyCombinationState
    {
        [Token(Token = "0x600E0EC")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ReleaseStuckState(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0EC token=0x600E0EC RVA=0x700780");
        }

        [Token(Token = "0x600E0ED")]
        [Address(RVA = "0xC70A00", Offset = "0xC6F400", VA = "0x180C70A00", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0ED token=0x600E0ED RVA=0xC70A00");
        }
    }

    [Token(Token = "0x400CA55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private KeyCombinationState _state;

    [Token(Token = "0x400CA56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected readonly KeyCombinationState[] States;

    [Token(Token = "0x400CA57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public float DoubleClickTimeout;

    [Token(Token = "0x400CA58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private float _doubleClickTimeLeft;

    [Token(Token = "0x400CA59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public readonly EGameKey GameKey;

    [Token(Token = "0x400CA5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public IGameKey[] InputKeys;

    [Token(Token = "0x400CA5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public EPressType Type;

    [Token(Token = "0x400CA5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private ECommand _currentCommand;

    [Token(Token = "0x400CA5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    protected ECommand _continuousCommand;

    [Token(Token = "0x400CA5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    protected ECommand _defaultCommand;

    [Token(Token = "0x400CA5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    protected bool _differentCommandOnContinuous;

    [Token(Token = "0x400CA60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    private bool _calculateFullHash;

    [Token(Token = "0x400CA61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private int _checkHash;

    [Token(Token = "0x400CA62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public int KeysHash;

    [Token(Token = "0x400CA63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Action<InputKeyCombination, IEnumerable<InputKeyCombination>> OnSetKeys;

    [Token(Token = "0x17002004")]
    protected ECommand Command
    {
        [Token(Token = "0x600E0B6")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450")]
        get
        {
            // Reimplemented token=0x0600E0B6 nativeRVA=0xC6E450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentCommand;
        }
    }

    [Token(Token = "0x17002005")]
    public bool CalculateFullHash
    {
        [Token(Token = "0x600E0B7")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        get
        {
            // Reimplemented token=0x0600E0B7 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._calculateFullHash;
        }
        [Token(Token = "0x600E0B8")]
        [Address(RVA = "0xC6E460", Offset = "0xC6CE60", VA = "0x180C6E460")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B8 token=0x600E0B8 RVA=0xC6E460"); }
    }

    [Token(Token = "0x600E0B5")]
    [Address(RVA = "0xC6E3A0", Offset = "0xC6CDA0", VA = "0x180C6E3A0")]
    protected void ChangeState(EKeyState nextStateName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B5 token=0x600E0B5 RVA=0xC6E3A0");
    }

    [Token(Token = "0x600E0B9")]
    [Address(RVA = "0xC6E510", Offset = "0xC6CF10", VA = "0x180C6E510")]
    public InputKeyCombination(EGameKey gameKey, ECommand command, int priority = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B9 token=0x600E0B9 RVA=0xC6E510");
    }

    [Token(Token = "0x600E0BA")]
    [Address(RVA = "0xC6F0A0", Offset = "0xC6DAA0", VA = "0x180C6F0A0")]
    public void UpdateInput(List<IGameKey> inputKeys, EPressType pressType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BA token=0x600E0BA RVA=0xC6F0A0");
    }

    [Token(Token = "0x600E0BB")]
    [Address(RVA = "0xC6F520", Offset = "0xC6DF20", VA = "0x180C6F520")]
    protected void HandleDifferentCommandOnContinuous()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BB token=0x600E0BB RVA=0xC6F520");
    }

    [Token(Token = "0x600E0BC")]
    [Address(RVA = "0xC6F540", Offset = "0xC6DF40", VA = "0x180C6F540")]
    private void RecalculateHash(bool fullHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BC token=0x600E0BC RVA=0xC6F540");
    }

    [Token(Token = "0x600E0BD")]
    [Address(RVA = "0xC6F5E0", Offset = "0xC6DFE0", VA = "0x180C6F5E0", Slot = "5")]
    public override ECommand UpdateCommand(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BD token=0x600E0BD RVA=0xC6F5E0");
    }

    [Token(Token = "0x600E0BE")]
    [Address(RVA = "0xC6F610", Offset = "0xC6E010", VA = "0x180C6F610", Slot = "4")]
    public override int GetInputCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BE token=0x600E0BE RVA=0xC6F610");
    }

    [Token(Token = "0x600E0BF")]
    [Address(RVA = "0xC6F630", Offset = "0xC6E030", VA = "0x180C6F630", Slot = "6")]
    public override bool IsLowerPriority(InputCombination combination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0BF token=0x600E0BF RVA=0xC6F630");
    }

    [Token(Token = "0x600E0C0")]
    [Address(RVA = "0xC6F790", Offset = "0xC6E190", VA = "0x180C6F790", Slot = "7")]
    public virtual InputKeyCombination Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C0 token=0x600E0C0 RVA=0xC6F790");
    }

    [Token(Token = "0x600E0C1")]
    [Address(RVA = "0xC6F880", Offset = "0xC6E280", VA = "0x180C6F880", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0C1 token=0x600E0C1 RVA=0xC6F880");
    }
}
