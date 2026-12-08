// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CFB")]
public class Screenshot360 : MonoBehaviour
{
    [Token(Token = "0x2000CFC")]
    private class HiddenGO
    {
        [Token(Token = "0x4004CC8")]
        [FieldOffset(Offset = "0x10")]
        public GameObject HiddenGameObject;

        [Token(Token = "0x4004CC9")]
        [FieldOffset(Offset = "0x18")]
        public bool IsActive;

        [Token(Token = "0x6005942")]
        [Address(RVA = "0x1F3A340", Offset = "0x1F38D40", VA = "0x181F3A340")]
        public HiddenGO(GameObject obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005942 token=0x6005942 RVA=0x1F3A340");
        }

        [Token(Token = "0x6005943")]
        [Address(RVA = "0x1F3A490", Offset = "0x1F38E90", VA = "0x181F3A490")]
        public void AfterScreenshot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005943 token=0x6005943 RVA=0x1F3A490");
        }
    }

    [Token(Token = "0x2000CFD")]
    [CompilerGenerated]
    private sealed class _003CSaveRenderedResult_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004CCA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004CCB")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004CCC")]
        [FieldOffset(Offset = "0x20")]
        public int counter;

        [Token(Token = "0x4004CCD")]
        [FieldOffset(Offset = "0x28")]
        public Screenshot360[] comp360;

        [Token(Token = "0x17000D78")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005947")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005947 token=0x6005947 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D79")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005949")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005949 token=0x6005949 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005944")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSaveRenderedResult_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005944 token=0x6005944 RVA=0x6C2010");
        }

        [Token(Token = "0x6005945")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005945 token=0x6005945 RVA=0x6C2000");
        }

        [Token(Token = "0x6005946")]
        [Address(RVA = "0x1F3A4B0", Offset = "0x1F38EB0", VA = "0x181F3A4B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005946 token=0x6005946 RVA=0x1F3A4B0");
        }

        [Token(Token = "0x6005948")]
        [Address(RVA = "0x1F3A660", Offset = "0x1F39060", VA = "0x181F3A660", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005948 token=0x6005948 RVA=0x1F3A660");
        }
    }

    [Token(Token = "0x4004CC4")]
    [FieldOffset(Offset = "0x20")]
    public string _saveToFilePath;

    [Token(Token = "0x4004CC5")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4004CC6")]
    [FieldOffset(Offset = "0x30")]
    private Camera _cam;

    [Token(Token = "0x4004CC7")]
    [FieldOffset(Offset = "0x0")]
    private static List<HiddenGO> _hiddenGOs;

    [Token(Token = "0x6005936")]
    [Address(RVA = "0x1F38020", Offset = "0x1F36A20", VA = "0x181F38020")]
    private void SetupCameraPostEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005936 token=0x6005936 RVA=0x1F38020");
    }

    [Token(Token = "0x6005937")]
    [Address(RVA = "0x1F38350", Offset = "0x1F36D50", VA = "0x181F38350")]
    public void Setup(int resolution, string saveToFile, Vector3 direction, Vector3 up, int cameraDepth, PrismEffects masterPrismEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005937 token=0x6005937 RVA=0x1F38350");
    }

    [Token(Token = "0x6005938")]
    [Address(RVA = "0x1F388C0", Offset = "0x1F372C0", VA = "0x181F388C0")]
    public void ReadAndStoreResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005938 token=0x6005938 RVA=0x1F388C0");
    }

    [Token(Token = "0x6005939")]
    [Address(RVA = "0x1F38F50", Offset = "0x1F37950", VA = "0x181F38F50")]
    [IteratorStateMachine(typeof(_003CSaveRenderedResult_003Ed__8))]
    private static IEnumerator SaveRenderedResult(Screenshot360[] comp360, int counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005939 token=0x6005939 RVA=0x1F38F50");
    }

    [Token(Token = "0x600593A")]
    [Address(RVA = "0x1F39000", Offset = "0x1F37A00", VA = "0x181F39000")]
    private static Camera GetCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593A token=0x600593A RVA=0x1F39000");
    }

    [Token(Token = "0x600593B")]
    [Address(RVA = "0x1F39150", Offset = "0x1F37B50", VA = "0x181F39150")]
    public static void Make360Screenshot(int cubemapSize, bool alignToHorizon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593B token=0x600593B RVA=0x1F39150");
    }

    [Token(Token = "0x600593C")]
    [Address(RVA = "0x1F399C0", Offset = "0x1F383C0", VA = "0x181F399C0")]
    private static void AddHiddenObject(Type monoBehaviourType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593C token=0x600593C RVA=0x1F399C0");
    }

    [Token(Token = "0x600593D")]
    [Address(RVA = "0x1F39BA0", Offset = "0x1F385A0", VA = "0x181F39BA0")]
    private static void AddHiddenObject(GameObject go)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593D token=0x600593D RVA=0x1F39BA0");
    }

    [Token(Token = "0x600593E")]
    [Address(RVA = "0x1F39C60", Offset = "0x1F38660", VA = "0x181F39C60")]
    private static void HideUnneededObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593E token=0x600593E RVA=0x1F39C60");
    }

    [Token(Token = "0x600593F")]
    [Address(RVA = "0x1F39F80", Offset = "0x1F38980", VA = "0x181F39F80")]
    private static void ShowPreviouslyHiddenObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600593F token=0x600593F RVA=0x1F39F80");
    }

    [Token(Token = "0x6005940")]
    [Address(RVA = "0x1F3A190", Offset = "0x1F38B90", VA = "0x181F3A190")]
    public Screenshot360()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005940 token=0x6005940 RVA=0x1F3A190");
    }

    [Token(Token = "0x6005941")]
    [Address(RVA = "0x1F3A260", Offset = "0x1F38C60", VA = "0x181F3A260")]
    static Screenshot360()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005941 token=0x6005941 RVA=0x1F3A260");
    }
}
