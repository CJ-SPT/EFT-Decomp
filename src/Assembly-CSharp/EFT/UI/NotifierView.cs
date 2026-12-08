// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Communications;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039D0")]
public sealed class NotifierView : UIElement, INotificationViewFactory
{
    [Token(Token = "0x20039D1")]
    public interface IProfileChangeHandler
    {
        [Token(Token = "0x60161E7")]
        void OnProfileChangeApplied(ENotificationRequirements requirements);
    }

    [Serializable]
    [Token(Token = "0x20039D2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012A56")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012A57")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ProfileChangeEventNotification, string> _003C_003E9__27_0;

        [Token(Token = "0x4012A58")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ProfileChangeEventNotification, ENotificationRequirements> _003C_003E9__27_1;

        [Token(Token = "0x60161E8")]
        [Address(RVA = "0x15E6550", Offset = "0x15E4F50", VA = "0x1815E6550")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E8 token=0x60161E8 RVA=0x15E6550");
        }

        [Token(Token = "0x60161E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E9 token=0x60161E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60161EA")]
        [Address(RVA = "0xDBC2B0", Offset = "0xDBACB0", VA = "0x180DBC2B0")]
        internal string _003CCheckProfileChanges_003Eb__27_0(ProfileChangeEventNotification n)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161EA token=0x60161EA RVA=0xDBC2B0");
        }

        [Token(Token = "0x60161EB")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal ENotificationRequirements _003CCheckProfileChanges_003Eb__27_1(ProfileChangeEventNotification n)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161EB token=0x60161EB RVA=0x7BF060");
        }
    }

    [Token(Token = "0x20039D3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4012A59")]
        [FieldOffset(Offset = "0x10")]
        public Notification notification;

        [Token(Token = "0x60161EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161EC token=0x60161EC RVA=0x6C2000");
        }

        [Token(Token = "0x60161ED")]
        [Address(RVA = "0x15E65F0", Offset = "0x15E4FF0", VA = "0x1815E65F0")]
        internal bool _003CShowNotification_003Eb__0(BaseNotificationView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161ED token=0x60161ED RVA=0x15E65F0");
        }
    }

    [Token(Token = "0x20039D4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4012A5A")]
        [FieldOffset(Offset = "0x10")]
        public List<ProfileChangeEventNotification> notifications;

        [Token(Token = "0x4012A5B")]
        [FieldOffset(Offset = "0x18")]
        public NotifierView _003C_003E4__this;

        [Token(Token = "0x4012A5C")]
        [FieldOffset(Offset = "0x20")]
        public ENotificationRequirements requirement;

        [Token(Token = "0x60161EE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161EE token=0x60161EE RVA=0x6C2000");
        }

        [Token(Token = "0x60161EF")]
        [Address(RVA = "0x15E6640", Offset = "0x15E5040", VA = "0x1815E6640")]
        internal void _003CCheckProfileChanges_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161EF token=0x60161EF RVA=0x15E6640");
        }
    }

    [Token(Token = "0x4012A4A")]
    private const string APPLIED_PROFILE_CHANGES = "UI/Messaging/applied_profile_changes";

    [Token(Token = "0x4012A4B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BaseNotificationView _defaultNotificationTemplate;

    [Token(Token = "0x4012A4C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4012A4D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BaseNotificationView[] _notificationTemplates;

    [Token(Token = "0x4012A4E")]
    [FieldOffset(Offset = "0x88")]
    private NotificationManager _notificationManager;

    [Token(Token = "0x4012A4F")]
    private const int POOL_SIZE = 4;

    [Token(Token = "0x4012A50")]
    [FieldOffset(Offset = "0x90")]
    private readonly Queue<BaseNotificationView> _pool;

    [Token(Token = "0x4012A51")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<BaseNotificationView> _visibleNotifications;

    [Token(Token = "0x4012A52")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Queue<Notification> _notificationsQueue;

    [Token(Token = "0x4012A53")]
    [FieldOffset(Offset = "0xA8")]
    private IProfileChangeHandler _profileChangeHandler;

    [Token(Token = "0x4012A54")]
    [FieldOffset(Offset = "0xB0")]
    private DialogWindowContext _profileChangeMessageContext;

    [Token(Token = "0x4012A55")]
    [FieldOffset(Offset = "0xB8")]
    private bool _isProcessingQueuedNotification;

    [Token(Token = "0x60161D6")]
    [Address(RVA = "0x15E4AA0", Offset = "0x15E34A0", VA = "0x1815E4AA0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D6 token=0x60161D6 RVA=0x15E4AA0");
    }

    [Token(Token = "0x60161D7")]
    [Address(RVA = "0x15E4CC0", Offset = "0x15E36C0", VA = "0x1815E4CC0")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D7 token=0x60161D7 RVA=0x15E4CC0");
    }

    [Token(Token = "0x60161D8")]
    [Address(RVA = "0x15E4CD0", Offset = "0x15E36D0", VA = "0x1815E4CD0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D8 token=0x60161D8 RVA=0x15E4CD0");
    }

    [Token(Token = "0x60161D9")]
    [Address(RVA = "0x15E4CD0", Offset = "0x15E36D0", VA = "0x1815E4CD0")]
    private void ProcessQueuedNotifications()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D9 token=0x60161D9 RVA=0x15E4CD0");
    }

    [Token(Token = "0x60161DA")]
    [Address(RVA = "0x15E4D60", Offset = "0x15E3760", VA = "0x1815E4D60")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DA token=0x60161DA RVA=0x15E4D60");
    }

    [Token(Token = "0x60161DB")]
    [Address(RVA = "0x15E4EC0", Offset = "0x15E38C0", VA = "0x1815E4EC0")]
    public void SetProfileChangeHandlerState(IProfileChangeHandler profileChangeHandler, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DB token=0x60161DB RVA=0x15E4EC0");
    }

    [Token(Token = "0x60161DC")]
    [Address(RVA = "0x15E4FB0", Offset = "0x15E39B0", VA = "0x1815E4FB0")]
    private bool ShowNotification(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DC token=0x60161DC RVA=0x15E4FB0");
    }

    [Token(Token = "0x60161DD")]
    [Address(RVA = "0x15E5170", Offset = "0x15E3B70", VA = "0x1815E5170")]
    private void OnNotificationHide(Notification notification, BaseNotificationView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DD token=0x60161DD RVA=0x15E5170");
    }

    [Token(Token = "0x60161DE")]
    [Address(RVA = "0x15E5240", Offset = "0x15E3C40", VA = "0x1815E5240")]
    private static void PlaySound(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DE token=0x60161DE RVA=0x15E5240");
    }

    [Token(Token = "0x60161DF")]
    private BaseNotificationView EFT_002EUI_002EINotificationViewFactory_002ECreateNotificationView<TNotification>(
        TNotification notification
    )
        where TNotification : Notification
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161DF token=0x60161DF RVA=unavailable");
    }

    [Token(Token = "0x60161E0")]
    [Address(RVA = "0x15E54D0", Offset = "0x15E3ED0", VA = "0x1815E54D0", Slot = "20")]
    private BaseNotificationView EFT_002EUI_002EINotificationViewFactory_002ECreateDefaultView(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E0 token=0x60161E0 RVA=0x15E54D0");
    }

    [Token(Token = "0x60161E1")]
    [Address(RVA = "0x15E55E0", Offset = "0x15E3FE0", VA = "0x1815E55E0")]
    private void SetupNotificationView(BaseNotificationView notificationView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E1 token=0x60161E1 RVA=0x15E55E0");
    }

    [Token(Token = "0x60161E2")]
    [Address(RVA = "0x15E57E0", Offset = "0x15E41E0", VA = "0x1815E57E0")]
    private void RemoveNotificationView(Notification _, BaseNotificationView baseNotificationView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E2 token=0x60161E2 RVA=0x15E57E0");
    }

    [Token(Token = "0x60161E3")]
    [Address(RVA = "0x15E5A20", Offset = "0x15E4420", VA = "0x1815E5A20")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E3 token=0x60161E3 RVA=0x15E5A20");
    }

    [Token(Token = "0x60161E4")]
    [Address(RVA = "0x15E5B20", Offset = "0x15E4520", VA = "0x1815E5B20")]
    private void CheckProfileChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E4 token=0x60161E4 RVA=0x15E5B20");
    }

    [Token(Token = "0x60161E5")]
    [Address(RVA = "0x15E6070", Offset = "0x15E4A70", VA = "0x1815E6070")]
    private void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E5 token=0x60161E5 RVA=0x15E6070");
    }

    [Token(Token = "0x60161E6")]
    [Address(RVA = "0x15E61D0", Offset = "0x15E4BD0", VA = "0x1815E61D0")]
    public NotifierView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161E6 token=0x60161E6 RVA=0x15E61D0");
    }
}
