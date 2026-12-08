// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using EFT.Interactive;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.BattleTimer;

[Token(Token = "0x2003E10")]
public class ExitTimerPanel : TimerPanel
{
    [Token(Token = "0x2003E11")]
    public enum EVisitedStatus
    {
        [Token(Token = "0x40140DA")]
        NotVisited,

        [Token(Token = "0x40140DB")]
        Visited,

        [Token(Token = "0x40140DC")]
        Locked,

        [Token(Token = "0x40140DD")]
        BufferZone,
    }

    [Serializable]
    [Token(Token = "0x2003E12")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40140DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40140DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ExfiltrationRequirement, bool> _003C_003E9__46_0;

        [Token(Token = "0x40140E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ExfiltrationRequirement, bool> _003C_003E9__46_1;

        [Token(Token = "0x6017943")]
        [Address(RVA = "0x17EEB90", Offset = "0x17ED590", VA = "0x1817EEB90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017943 token=0x6017943 RVA=0x17EEB90");
        }

        [Token(Token = "0x6017944")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017944 token=0x6017944 RVA=0x6C2000");
        }

        [Token(Token = "0x6017945")]
        [Address(RVA = "0x17EEC30", Offset = "0x17ED630", VA = "0x1817EEC30")]
        internal bool _003CUpdateVisitedStatus_003Eb__46_0(ExfiltrationRequirement rq)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017945 token=0x6017945 RVA=0x17EEC30");
        }

        [Token(Token = "0x6017946")]
        [Address(RVA = "0xD5B9C0", Offset = "0xD5A3C0", VA = "0x180D5B9C0")]
        internal bool _003CUpdateVisitedStatus_003Eb__46_1(ExfiltrationRequirement r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017946 token=0x6017946 RVA=0xD5B9C0");
        }
    }

    [Token(Token = "0x2003E13")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x40140E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x6017947")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017947 token=0x6017947 RVA=0x6C2000");
        }

        [Token(Token = "0x6017948")]
        [Address(RVA = "0x17EEC80", Offset = "0x17ED680", VA = "0x1817EEC80")]
        internal bool _003CGetTotalDiscount_003Eb__0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017948 token=0x6017948 RVA=0x17EEC80");
        }
    }

    [Token(Token = "0x2003E14")]
    [CompilerGenerated]
    private sealed class _003CCo_ChangeColor_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40140E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40140E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40140E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExitTimerPanel _003C_003E4__this;

        [Token(Token = "0x40140E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Color to;

        [Token(Token = "0x40140E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x17003B93")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601794C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794C token=0x601794C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B94")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601794E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794E token=0x601794E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017949")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_ChangeColor_003Ed__56(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017949 token=0x6017949 RVA=0x6C2010");
        }

        [Token(Token = "0x601794A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794A token=0x601794A RVA=0x6C2000");
        }

        [Token(Token = "0x601794B")]
        [Address(RVA = "0x17EED30", Offset = "0x17ED730", VA = "0x1817EED30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794B token=0x601794B RVA=0x17EED30");
        }

        [Token(Token = "0x601794D")]
        [Address(RVA = "0x17EF280", Offset = "0x17EDC80", VA = "0x1817EF280", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601794D token=0x601794D RVA=0x17EF280");
        }
    }

    [Token(Token = "0x40140B5")]
    private const string BUFFER_ZONE_TIMER_LOCALE = "Buffer_zone_timer";

    [Token(Token = "0x40140B6")]
    private const int BUFFER_ZONE_WARNING_TIME = 10;

    [Token(Token = "0x40140B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected GameObject _itemsObject;

    [Token(Token = "0x40140B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _itemsToBringLabel;

    [Token(Token = "0x40140B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _pointStatusLabel;

    [Token(Token = "0x40140BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _pointName;

    [Token(Token = "0x40140BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x40140BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _requirementImage;

    [Token(Token = "0x40140BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _timerImage;

    [Token(Token = "0x40140BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _bufferZoneTimerIcon;

    [Token(Token = "0x40140BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _visitedTextColor;

    [Token(Token = "0x40140C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Color _notVisitedTextColor;

    [Token(Token = "0x40140C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Color _lockedTextColor;

    [Token(Token = "0x40140C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Color _secretExitTextColor;

    [Token(Token = "0x40140C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Color _bufferZoneBackgroundColor;

    [Token(Token = "0x40140C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Color _bufferZoneTextColor;

    [Token(Token = "0x40140C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private Color _defaultTimerColor;

    [Token(Token = "0x40140C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private Color _warningTimerColor;

    [Token(Token = "0x40140C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Color _defaultTimerBackgroundColor;

    [Token(Token = "0x40140C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private Color _warningTimerBackgroundColor;

    [Token(Token = "0x40140C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private GameObject _discountStats;

    [Token(Token = "0x40140CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [SerializeField]
    private TextMeshProUGUI _totalDiscount;

    [Token(Token = "0x40140CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [SerializeField]
    private TextMeshProUGUI _fencerRep;

    [Token(Token = "0x40140CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x40140CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    protected ExfiltrationPoint _point;

    [Token(Token = "0x40140CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private Coroutine _moveCoroutine;

    [Token(Token = "0x40140CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private DateTime _startingDateTime;

    [Token(Token = "0x40140D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private EVisitedStatus _visited;

    [Token(Token = "0x40140D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CC")]
    private EPlayerSide _side;

    [Token(Token = "0x40140D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private int _index;

    [Token(Token = "0x40140D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private string _profileId;

    [Token(Token = "0x40140D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private int _raidID;

    [Token(Token = "0x40140D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E4")]
    private bool _isActivateBufferZoneTimer;

    [Token(Token = "0x40140D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E5")]
    private bool _anotherTimerConditions;

    [Token(Token = "0x40140D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private int _secondsInBufferZoneLeft;

    [Token(Token = "0x40140D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1EC")]
    private bool _isSecretExitTimer;

    [Token(Token = "0x17003B91")]
    public bool CanBeShown
    {
        [Token(Token = "0x6017930")]
        [Address(RVA = "0x17ECB60", Offset = "0x17EB560", VA = "0x1817ECB60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017930 token=0x6017930 RVA=0x17ECB60"); }
    }

    [Token(Token = "0x17003B92")]
    public bool IsVisible
    {
        [Token(Token = "0x6017931")]
        [Address(RVA = "0x1762690", Offset = "0x1761090", VA = "0x181762690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017931 token=0x6017931 RVA=0x1762690"); }
    }

    [Token(Token = "0x6017932")]
    [Address(RVA = "0x17ECBB0", Offset = "0x17EB5B0", VA = "0x1817ECBB0", Slot = "24")]
    public virtual void Show(
        DateTime dateTime,
        EPlayerSide side,
        int index,
        StringBuilder stringBuilder,
        string profileId,
        int raidID,
        [Optional] ExfiltrationPoint point,
        bool isActiveBufferZoneTimer = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017932 token=0x6017932 RVA=0x17ECBB0");
    }

    [Token(Token = "0x6017933")]
    [Address(RVA = "0x17ECEF0", Offset = "0x17EB8F0", VA = "0x1817ECEF0", Slot = "21")]
    protected override void OnLocaleUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017933 token=0x6017933 RVA=0x17ECEF0");
    }

    [Token(Token = "0x6017934")]
    [Address(RVA = "0x17ED260", Offset = "0x17EBC60", VA = "0x1817ED260")]
    public void SetVisitedStatus(EVisitedStatus visited)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017934 token=0x6017934 RVA=0x17ED260");
    }

    [Token(Token = "0x6017935")]
    [Address(RVA = "0x17ED2B0", Offset = "0x17EBCB0", VA = "0x1817ED2B0")]
    public void RedrawCurrentVisitedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017935 token=0x6017935 RVA=0x17ED2B0");
    }

    [Token(Token = "0x6017936")]
    [Address(RVA = "0x17ED3F0", Offset = "0x17EBDF0", VA = "0x1817ED3F0")]
    public void ForceLockedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017936 token=0x6017936 RVA=0x17ED3F0");
    }

    [Token(Token = "0x6017937")]
    [Address(RVA = "0x17ED4E0", Offset = "0x17EBEE0", VA = "0x1817ED4E0")]
    public void UpdateVisitedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017937 token=0x6017937 RVA=0x17ED4E0");
    }

    [Token(Token = "0x6017938")]
    [Address(RVA = "0x17EDCC0", Offset = "0x17EC6C0", VA = "0x1817EDCC0")]
    private float GetTotalDiscount(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017938 token=0x6017938 RVA=0x17EDCC0");
    }

    [Token(Token = "0x6017939")]
    [Address(RVA = "0x17EDF50", Offset = "0x17EC950", VA = "0x1817EDF50")]
    public void SetTimerColor(EMainTimerState status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017939 token=0x6017939 RVA=0x17EDF50");
    }

    [Token(Token = "0x601793A")]
    [Address(RVA = "0x17EE070", Offset = "0x17ECA70", VA = "0x1817EE070")]
    private void SetBufferZoneTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793A token=0x601793A RVA=0x17EE070");
    }

    [Token(Token = "0x601793B")]
    [Address(RVA = "0x17EE150", Offset = "0x17ECB50", VA = "0x1817EE150", Slot = "25")]
    protected virtual void SetTimerTextActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793B token=0x601793B RVA=0x17EE150");
    }

    [Token(Token = "0x601793C")]
    [Address(RVA = "0x17EE380", Offset = "0x17ECD80", VA = "0x1817EE380")]
    private bool HasTimerRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793C token=0x601793C RVA=0x17EE380");
    }

    [Token(Token = "0x601793D")]
    [Address(RVA = "0x17EE500", Offset = "0x17ECF00", VA = "0x1817EE500")]
    protected TimeSpan GetTimerRequirementTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793D token=0x601793D RVA=0x17EE500");
    }

    [Token(Token = "0x601793E")]
    [Address(RVA = "0x17EE6A0", Offset = "0x17ED0A0", VA = "0x1817EE6A0")]
    private TimeSpan GetBufferZoneTimerTimeLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793E token=0x601793E RVA=0x17EE6A0");
    }

    [Token(Token = "0x601793F")]
    [Address(RVA = "0x17EE800", Offset = "0x17ED200", VA = "0x1817EE800", Slot = "22")]
    protected override void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601793F token=0x601793F RVA=0x17EE800");
    }

    [Token(Token = "0x6017940")]
    [Address(RVA = "0x17EEA10", Offset = "0x17ED410", VA = "0x1817EEA10", Slot = "23")]
    protected override void SetTimerText(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017940 token=0x6017940 RVA=0x17EEA10");
    }

    [Token(Token = "0x6017941")]
    [Address(RVA = "0x17EEAE0", Offset = "0x17ED4E0", VA = "0x1817EEAE0")]
    [IteratorStateMachine(typeof(_003CCo_ChangeColor_003Ed__56))]
    public IEnumerator Co_ChangeColor(Color to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017941 token=0x6017941 RVA=0x17EEAE0");
    }

    [Token(Token = "0x6017942")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ExitTimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017942 token=0x6017942 RVA=0xBD6320");
    }
}
