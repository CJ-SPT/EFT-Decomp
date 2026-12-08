// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000C90")]
public class FinalStatisticsConsequences : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000C91")]
    private struct ConsequenceConfig
    {
        [Token(Token = "0x4004B0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string ViewID;

        [Token(Token = "0x4004B0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Sprite BackgroundImage;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C92")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4004B0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004B10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004B11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FinalStatisticsConsequences _003C_003E4__this;

        [Token(Token = "0x4004B12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EndingElement currentEnding;

        [Token(Token = "0x4004B13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isPve;

        [Token(Token = "0x4004B14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public FinalStatisticsScreen.FinalStatsArgs args;

        [Token(Token = "0x4004B15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Consequence[] _003C_003E7__wrap1;

        [Token(Token = "0x4004B16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4004B17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6005794")]
        [Address(RVA = "0x1F178E0", Offset = "0x1F162E0", VA = "0x181F178E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005794 token=0x6005794 RVA=0x1F178E0");
        }

        [Token(Token = "0x6005795")]
        [Address(RVA = "0x1F18000", Offset = "0x1F16A00", VA = "0x181F18000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005795 token=0x6005795 RVA=0x1F18000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C93")]
    [CompilerGenerated]
    private struct _003CShowConsequence_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4004B18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004B19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004B1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConsequenceConfig config;

        [Token(Token = "0x4004B1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public FinalStatisticsConsequences _003C_003E4__this;

        [Token(Token = "0x4004B1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public FinalStatisticsScreen.FinalStatsArgs args;

        [Token(Token = "0x4004B1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string captionKey;

        [Token(Token = "0x4004B1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CanvasGroup _003Ccg_003E5__2;

        [Token(Token = "0x4004B1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4004B20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6005796")]
        [Address(RVA = "0x1F18060", Offset = "0x1F16A60", VA = "0x181F18060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005796 token=0x6005796 RVA=0x1F18060");
        }

        [Token(Token = "0x6005797")]
        [Address(RVA = "0x1F18750", Offset = "0x1F17150", VA = "0x181F18750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005797 token=0x6005797 RVA=0x1F18750");
        }
    }

    [Token(Token = "0x2000C94")]
    [CompilerGenerated]
    private sealed class _003CTypeText_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004B21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004B22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004B23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FinalStatisticsConsequences _003C_003E4__this;

        [Token(Token = "0x4004B24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string captionKey;

        [Token(Token = "0x17000D55")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600579B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579B token=0x600579B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D56")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600579D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579D token=0x600579D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005798")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTypeText_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005798 token=0x6005798 RVA=0x6C2010");
        }

        [Token(Token = "0x6005799")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005799 token=0x6005799 RVA=0x6C2000");
        }

        [Token(Token = "0x600579A")]
        [Address(RVA = "0x1F187B0", Offset = "0x1F171B0", VA = "0x181F187B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579A token=0x600579A RVA=0x1F187B0");
        }

        [Token(Token = "0x600579C")]
        [Address(RVA = "0x1F18A40", Offset = "0x1F17440", VA = "0x181F18A40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600579C token=0x600579C RVA=0x1F18A40");
        }
    }

    [Token(Token = "0x4004B05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AspectRatioFitter _imageAspectRatioFitter;

    [Token(Token = "0x4004B06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4004B07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ConsequenceConfig[] _consequencesContent;

    [Token(Token = "0x4004B08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TMP_Text _captionLabel;

    [Token(Token = "0x4004B09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4004B0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4004B0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _isClicked;

    [Token(Token = "0x4004B0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _localizationLoaded;

    [Token(Token = "0x600578C")]
    [Address(RVA = "0x1F17070", Offset = "0x1F15A70", VA = "0x181F17070")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578C token=0x600578C RVA=0x1F17070");
    }

    [Token(Token = "0x600578D")]
    [Address(RVA = "0x1F17120", Offset = "0x1F15B20", VA = "0x181F17120")]
    private void OnNextButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578D token=0x600578D RVA=0x1F17120");
    }

    [Token(Token = "0x600578E")]
    [Address(RVA = "0x1F17130", Offset = "0x1F15B30", VA = "0x181F17130")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__11))]
    public Task Show(FinalStatisticsScreen.FinalStatsArgs args, EndingElement currentEnding, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578E token=0x600578E RVA=0x1F17130");
    }

    [Token(Token = "0x600578F")]
    [Address(RVA = "0x1F173C0", Offset = "0x1F15DC0", VA = "0x181F173C0")]
    private bool TryGetConsequenceConfig(string viewId, out ConsequenceConfig consequenceConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578F token=0x600578F RVA=0x1F173C0");
    }

    [Token(Token = "0x6005790")]
    [Address(RVA = "0x1F174C0", Offset = "0x1F15EC0", VA = "0x181F174C0")]
    [AsyncStateMachine(typeof(_003CShowConsequence_003Ed__13))]
    private Task ShowConsequence(FinalStatisticsScreen.FinalStatsArgs args, ConsequenceConfig config, string captionKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005790 token=0x6005790 RVA=0x1F174C0");
    }

    [Token(Token = "0x6005791")]
    [Address(RVA = "0x1F177B0", Offset = "0x1F161B0", VA = "0x181F177B0")]
    [IteratorStateMachine(typeof(_003CTypeText_003Ed__14))]
    private IEnumerator TypeText(string captionKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005791 token=0x6005791 RVA=0x1F177B0");
    }

    [Token(Token = "0x6005792")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FinalStatisticsConsequences()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005792 token=0x6005792 RVA=0x6C3700");
    }

    [Token(Token = "0x6005793")]
    [Address(RVA = "0x1F178B0", Offset = "0x1F162B0", VA = "0x181F178B0")]
    [CompilerGenerated]
    private void _003CTypeText_003Eb__14_0(string val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005793 token=0x6005793 RVA=0x1F178B0");
    }
}
