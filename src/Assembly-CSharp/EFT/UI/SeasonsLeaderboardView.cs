// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A39")]
public class SeasonsLeaderboardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A3A")]
    [CompilerGenerated]
    private struct _003C_003CSetupPlayer_003Eg__RebuildLayout_007C23_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4012CD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012CD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012CDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsLeaderboardView _003C_003E4__this;

        [Token(Token = "0x4012CDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016448")]
        [Address(RVA = "0x1619680", Offset = "0x1618080", VA = "0x181619680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016448 token=0x6016448 RVA=0x1619680");
        }

        [Token(Token = "0x6016449")]
        [Address(RVA = "0x1619880", Offset = "0x1618280", VA = "0x181619880", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016449 token=0x6016449 RVA=0x1619880");
        }
    }

    [Token(Token = "0x4012CC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _playerState;

    [Token(Token = "0x4012CC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _placeLabel;

    [Token(Token = "0x4012CC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _nicknameLabel;

    [Token(Token = "0x4012CC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _expLabel;

    [Token(Token = "0x4012CC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Button _inspectButton;

    [Token(Token = "0x4012CC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _prestigeImage;

    [Token(Token = "0x4012CC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _memberImage;

    [Token(Token = "0x4012CC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _playerInfoRow;

    [Token(Token = "0x4012CCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _playerOwnerLabel;

    [Token(Token = "0x4012CCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _playerOwnerLine;

    [Token(Token = "0x4012CCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject[] _hoverObjects;

    [Token(Token = "0x4012CCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image[] _backgrounds;

    [Token(Token = "0x4012CCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _ownerColor;

    [Token(Token = "0x4012CCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color _rankUpColor;

    [Token(Token = "0x4012CD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _rankStayColor;

    [Token(Token = "0x4012CD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _rankDownColor;

    [Token(Token = "0x4012CD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _rankUpLabelColor;

    [Token(Token = "0x4012CD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Color _rankStayLabelColor;

    [Token(Token = "0x4012CD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Color _rankDownLabelColor;

    [Token(Token = "0x4012CD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static ChatSpecialIconSettings _iconsSettings;

    [Token(Token = "0x4012CD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private string _aid;

    [Token(Token = "0x4012CD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Action<string> _inspectAction;

    [Token(Token = "0x601643E")]
    [Address(RVA = "0x16185B0", Offset = "0x1616FB0", VA = "0x1816185B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643E token=0x601643E RVA=0x16185B0");
    }

    [Token(Token = "0x601643F")]
    [Address(RVA = "0x1618660", Offset = "0x1617060", VA = "0x181618660")]
    public void SetupPlayer(
        int place,
        string nickname,
        string aid,
        EMemberCategory category,
        int prestige,
        long exp,
        bool owner,
        int changeRank,
        Action<string> inspectAction,
        EGameMode prestigeGameMode = EGameMode.Regular
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643F token=0x601643F RVA=0x1618660");
    }

    [Token(Token = "0x6016440")]
    [Address(RVA = "0x1619060", Offset = "0x1617A60", VA = "0x181619060")]
    public void SetInspectButtonInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016440 token=0x6016440 RVA=0x1619060");
    }

    [Token(Token = "0x6016441")]
    [Address(RVA = "0x1619090", Offset = "0x1617A90", VA = "0x181619090")]
    private void ValidateColor(bool owner, int changeRank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016441 token=0x6016441 RVA=0x1619090");
    }

    [Token(Token = "0x6016442")]
    [Address(RVA = "0x16191A0", Offset = "0x1617BA0", VA = "0x1816191A0", Slot = "19")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016442 token=0x6016442 RVA=0x16191A0");
    }

    [Token(Token = "0x6016443")]
    [Address(RVA = "0x16192A0", Offset = "0x1617CA0", VA = "0x1816192A0", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016443 token=0x6016443 RVA=0x16192A0");
    }

    [Token(Token = "0x6016444")]
    [Address(RVA = "0x16193A0", Offset = "0x1617DA0", VA = "0x1816193A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016444 token=0x6016444 RVA=0x16193A0");
    }

    [Token(Token = "0x6016445")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SeasonsLeaderboardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016445 token=0x6016445 RVA=0xBD6320");
    }

    [Token(Token = "0x6016446")]
    [Address(RVA = "0x16194A0", Offset = "0x1617EA0", VA = "0x1816194A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016446 token=0x6016446 RVA=0x16194A0");
    }

    [Token(Token = "0x6016447")]
    [Address(RVA = "0x16194D0", Offset = "0x1617ED0", VA = "0x1816194D0")]
    [AsyncStateMachine(typeof(_003C_003CSetupPlayer_003Eg__RebuildLayout_007C23_0_003Ed))]
    [CompilerGenerated]
    private Task _003CSetupPlayer_003Eg__RebuildLayout_007C23_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016447 token=0x6016447 RVA=0x16194D0");
    }
}
