// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042BF")]
public sealed class AchievementNotificationManager : IConditionalNotificationManager<Achievement>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042C0")]
    [CompilerGenerated]
    private struct _003CDisplayNotificationAfterSpriteLoad_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x401588C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401588D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401588E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Achievement achievement;

        [Token(Token = "0x401588F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader imageLoader;

        [Token(Token = "0x4015890")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AchievementNotificationManager _003C_003E4__this;

        [Token(Token = "0x4015891")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601952F")]
        [Address(RVA = "0x1A3E6F0", Offset = "0x1A3D0F0", VA = "0x181A3E6F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952F token=0x601952F RVA=0x1A3E6F0");
        }

        [Token(Token = "0x6019530")]
        [Address(RVA = "0x1A3EA00", Offset = "0x1A3D400", VA = "0x181A3EA00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019530 token=0x6019530 RVA=0x1A3EA00");
        }
    }

    [Token(Token = "0x401588B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IImageLoader ImageLoader__BackingField;

    [Token(Token = "0x17003F43")]
    public IImageLoader ImageLoader
    {
        [Token(Token = "0x6019528")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019528 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImageLoader__BackingField;
        }
    }

    [Token(Token = "0x6019529")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AchievementNotificationManager(IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019529 token=0x6019529 RVA=0x700780");
    }

    [Token(Token = "0x601952A")]
    [Address(RVA = "0x1A1FC80", Offset = "0x1A1E680", VA = "0x181A1FC80", Slot = "5")]
    public void NotifyConditionalStatusChanged(Achievement achievement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952A token=0x601952A RVA=0x1A1FC80");
    }

    [Token(Token = "0x601952B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void NotifyConditionChanged(Achievement quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952B token=0x601952B RVA=0x6C2000");
    }

    [Token(Token = "0x601952C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void NotifyReward(Achievement quest, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952C token=0x601952C RVA=0x6C2000");
    }

    [Token(Token = "0x601952D")]
    [Address(RVA = "0x1A1FEA0", Offset = "0x1A1E8A0", VA = "0x181A1FEA0")]
    private void DisplayNotification(AchievementTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952D token=0x601952D RVA=0x1A1FEA0");
    }

    [Token(Token = "0x601952E")]
    [Address(RVA = "0x1A1FFE0", Offset = "0x1A1E9E0", VA = "0x181A1FFE0")]
    [AsyncStateMachine(typeof(_003CDisplayNotificationAfterSpriteLoad_003Ed__8))]
    private Task DisplayNotificationAfterSpriteLoad(Achievement achievement, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601952E token=0x601952E RVA=0x1A1FFE0");
    }
}
