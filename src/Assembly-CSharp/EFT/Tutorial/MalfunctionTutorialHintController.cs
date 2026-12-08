// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Tutorial;

[Token(Token = "0x2002358")]
public sealed class MalfunctionTutorialHintController : BaseTutorialHintController
{
    [Token(Token = "0x2002359")]
    private enum ETutorState
    {
        [Token(Token = "0x400CACB")]
        WaitForTrigger,

        [Token(Token = "0x400CACC")]
        InProgress,

        [Token(Token = "0x400CACD")]
        Completed,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200235A")]
    [CompilerGenerated]
    private struct _003CWaitForIdleOperationInTutorialWeapon_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400CACE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CACF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CAD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MalfunctionTutorialHintController _003C_003E4__this;

        [Token(Token = "0x400CAD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E17E")]
        [Address(RVA = "0xC7F660", Offset = "0xC7E060", VA = "0x180C7F660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17E token=0x600E17E RVA=0xC7F660");
        }

        [Token(Token = "0x600E17F")]
        [Address(RVA = "0xC7FA20", Offset = "0xC7E420", VA = "0x180C7FA20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17F token=0x600E17F RVA=0xC7FA20");
        }
    }

    [Token(Token = "0x400CAC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Weapon _malfTutorItem;

    [Token(Token = "0x400CAC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Weapon _currentPlayerWeapon;

    [Token(Token = "0x400CAC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly string _brokenWeaponId;

    [Token(Token = "0x400CAC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _weaponTutorCompleted;

    [Token(Token = "0x400CAC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Player.FirearmController _tutorWeaponFirearmController;

    [Token(Token = "0x400CAC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private ETutorState _malfTutorstate;

    [Token(Token = "0x600E177")]
    [Address(RVA = "0xC7E5B0", Offset = "0xC7CFB0", VA = "0x180C7E5B0")]
    public MalfunctionTutorialHintController(
        TutorialHintData hint,
        Player player,
        Action<TutorialHintData> showHint,
        Action<TutorialHintData> closeHint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E177 token=0x600E177 RVA=0xC7E5B0");
    }

    [Token(Token = "0x600E178")]
    [Address(RVA = "0xC7E7F0", Offset = "0xC7D1F0", VA = "0x180C7E7F0")]
    private void StartMalfunctionTutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E178 token=0x600E178 RVA=0xC7E7F0");
    }

    [Token(Token = "0x600E179")]
    [Address(RVA = "0xC7EA90", Offset = "0xC7D490", VA = "0x180C7EA90")]
    private void InventoryControllerOnActiveEventAdded(ItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E179 token=0x600E179 RVA=0xC7EA90");
    }

    [Token(Token = "0x600E17A")]
    [Address(RVA = "0xC7EBD0", Offset = "0xC7D5D0", VA = "0x180C7EBD0")]
    private void ActiveWeaponHandler(Player.AbstractHandsController prevController, Player.AbstractHandsController newController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17A token=0x600E17A RVA=0xC7EBD0");
    }

    [Token(Token = "0x600E17B")]
    [Address(RVA = "0xC7F0A0", Offset = "0xC7DAA0", VA = "0x180C7F0A0")]
    [AsyncStateMachine(typeof(_003CWaitForIdleOperationInTutorialWeapon_003Ed__11))]
    private Task WaitForIdleOperationInTutorialWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17B token=0x600E17B RVA=0xC7F0A0");
    }

    [Token(Token = "0x600E17C")]
    [Address(RVA = "0xC7F250", Offset = "0xC7DC50", VA = "0x180C7F250")]
    private void MalfNotificationHandler(Notification obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17C token=0x600E17C RVA=0xC7F250");
    }

    [Token(Token = "0x600E17D")]
    [Address(RVA = "0xC7F4A0", Offset = "0xC7DEA0", VA = "0x180C7F4A0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E17D token=0x600E17D RVA=0xC7F4A0");
    }
}
