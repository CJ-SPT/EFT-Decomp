// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20004F7")]
public class BotNightVisionData : BotData
{
    [Token(Token = "0x20004F8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4001B4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<object> completion;

        [Token(Token = "0x60024CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CF token=0x60024CF RVA=0x6C2000");
        }

        [Token(Token = "0x60024D0")]
        [Address(RVA = "0x1AB0920", Offset = "0x1AAF320", VA = "0x181AB0920")]
        internal void _003CThrowItem_003Eb__0(IResult arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D0 token=0x60024D0 RVA=0x1AB0920");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20004F9")]
    [CompilerGenerated]
    private struct _003CActivate_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4001B4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4001B4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4001B4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotNightVisionData _003C_003E4__this;

        [Token(Token = "0x4001B50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CompoundItem _003Cheadwear_003E5__2;

        [Token(Token = "0x4001B51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerable<NightVisionComponent> _003CnightVision_003E5__3;

        [Token(Token = "0x4001B52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60024D1")]
        [Address(RVA = "0x1AB0980", Offset = "0x1AAF380", VA = "0x181AB0980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D1 token=0x60024D1 RVA=0x1AB0980");
        }

        [Token(Token = "0x60024D2")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D2 token=0x60024D2 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20004FA")]
    [CompilerGenerated]
    private struct _003CClearPlaceAtSecureContainer_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4001B53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4001B54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4001B55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item item;

        [Token(Token = "0x4001B56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotNightVisionData _003C_003E4__this;

        [Token(Token = "0x4001B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private KeyValuePair<Item, LocationInGrid>[] _003C_003E7__wrap1;

        [Token(Token = "0x4001B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4001B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60024D3")]
        [Address(RVA = "0x1AB1070", Offset = "0x1AAFA70", VA = "0x181AB1070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D3 token=0x60024D3 RVA=0x1AB1070");
        }

        [Token(Token = "0x60024D4")]
        [Address(RVA = "0x1AB16A0", Offset = "0x1AB00A0", VA = "0x181AB16A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024D4 token=0x60024D4 RVA=0x1AB16A0");
        }
    }

    [Token(Token = "0x4001B43")]
    private const float CHECK_PERIOD_SEC = 60f;

    [Token(Token = "0x4001B44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public NightVisionComponent NightVisionItem;

    [Token(Token = "0x4001B45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Item TradableItem;

    [Token(Token = "0x4001B46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private bool _nightVisionAtPocket;

    [Token(Token = "0x4001B47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _nextTimeCheck;

    [Token(Token = "0x4001B48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Slot _slotHeadwear;

    [Token(Token = "0x4001B49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _stopTryingMove;

    [Token(Token = "0x4001B4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    [CompilerGenerated]
    private bool HaveNightVision__BackingField;

    [Token(Token = "0x4001B4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
    [CompilerGenerated]
    private bool UsingNow__BackingField;

    [Token(Token = "0x170005D0")]
    public bool HaveNightVision
    {
        [Token(Token = "0x60024BE")]
        [Address(RVA = "0x1AAF3F0", Offset = "0x1AADDF0", VA = "0x181AAF3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024BE nativeRVA=0x1AAF3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveNightVision__BackingField;
        }
        [Token(Token = "0x60024BF")]
        [Address(RVA = "0x1AAF400", Offset = "0x1AADE00", VA = "0x181AAF400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024BF nativeRVA=0x1AAF400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveNightVision__BackingField = value;
        }
    }

    [Token(Token = "0x170005D1")]
    public bool UsingNow
    {
        [Token(Token = "0x60024C0")]
        [Address(RVA = "0x1AAF410", Offset = "0x1AADE10", VA = "0x181AAF410")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024C0 nativeRVA=0x1AAF410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsingNow__BackingField;
        }
        [Token(Token = "0x60024C1")]
        [Address(RVA = "0x1AAF420", Offset = "0x1AADE20", VA = "0x181AAF420")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024C1 nativeRVA=0x1AAF420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UsingNow__BackingField = value;
        }
    }

    [Token(Token = "0x60024C2")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotNightVisionData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C2 token=0x60024C2 RVA=0x700780");
    }

    [Token(Token = "0x60024C3")]
    [Address(RVA = "0x1AAF430", Offset = "0x1AADE30", VA = "0x181AAF430")]
    [AsyncStateMachine(typeof(_003CActivate_003Ed__16))]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C3 token=0x60024C3 RVA=0x1AAF430");
    }

    [Token(Token = "0x60024C4")]
    [Address(RVA = "0x1AAF600", Offset = "0x1AAE000", VA = "0x181AAF600")]
    public float UpdateVision(float distVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C4 token=0x60024C4 RVA=0x1AAF600");
    }

    [Token(Token = "0x60024C5")]
    [Address(RVA = "0x1AAF670", Offset = "0x1AAE070", VA = "0x181AAF670")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C5 token=0x60024C5 RVA=0x1AAF670");
    }

    [Token(Token = "0x60024C6")]
    [Address(RVA = "0x1AAF730", Offset = "0x1AAE130", VA = "0x181AAF730")]
    private void CheckWhatIWant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C6 token=0x60024C6 RVA=0x1AAF730");
    }

    [Token(Token = "0x60024C7")]
    [Address(RVA = "0x1AAF8D0", Offset = "0x1AAE2D0", VA = "0x181AAF8D0")]
    private void MoveToHeadPocket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C7 token=0x60024C7 RVA=0x1AAF8D0");
    }

    [Token(Token = "0x60024C8")]
    [Address(RVA = "0x1AAF950", Offset = "0x1AAE350", VA = "0x181AAF950")]
    [AsyncStateMachine(typeof(_003CClearPlaceAtSecureContainer_003Ed__21))]
    private Task ClearPlaceAtSecureContainer(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C8 token=0x60024C8 RVA=0x1AAF950");
    }

    [Token(Token = "0x60024C9")]
    [Address(RVA = "0x1AAFB60", Offset = "0x1AAE560", VA = "0x181AAFB60")]
    private Task ThrowItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024C9 token=0x60024C9 RVA=0x1AAFB60");
    }

    [Token(Token = "0x60024CA")]
    [Address(RVA = "0x1AAFD20", Offset = "0x1AAE720", VA = "0x181AAFD20")]
    private void MoveToHeadAndToggleOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CA token=0x60024CA RVA=0x1AAFD20");
    }

    [Token(Token = "0x60024CB")]
    [Address(RVA = "0x1AAFD40", Offset = "0x1AAE740", VA = "0x181AAFD40")]
    private void ToggleOffIfNeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CB token=0x60024CB RVA=0x1AAFD40");
    }

    [Token(Token = "0x60024CC")]
    [Address(RVA = "0x1AAFF00", Offset = "0x1AAE900", VA = "0x181AAFF00")]
    private void ToggleOnIfNeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CC token=0x60024CC RVA=0x1AAFF00");
    }

    [Token(Token = "0x60024CD")]
    [Address(RVA = "0x1AB00C0", Offset = "0x1AAEAC0", VA = "0x181AB00C0")]
    private void WearToHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CD token=0x60024CD RVA=0x1AB00C0");
    }

    [Token(Token = "0x60024CE")]
    [Address(RVA = "0x1AB0640", Offset = "0x1AAF040", VA = "0x181AB0640")]
    private bool MoveItems(Item item, EquipmentSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024CE token=0x60024CE RVA=0x1AB0640");
    }
}
