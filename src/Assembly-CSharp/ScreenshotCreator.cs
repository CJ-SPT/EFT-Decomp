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

[Token(Token = "0x2000F15")]
[ExecuteInEditMode]
public class ScreenshotCreator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000F16")]
    public class CameraObject
    {
        [Token(Token = "0x2000F17")]
        public enum Hotkey
        {
            [Token(Token = "0x4005DED")]
            Hotkey,

            [Token(Token = "0x4005DEE")]
            A,

            [Token(Token = "0x4005DEF")]
            B,

            [Token(Token = "0x4005DF0")]
            C,

            [Token(Token = "0x4005DF1")]
            D,

            [Token(Token = "0x4005DF2")]
            E,

            [Token(Token = "0x4005DF3")]
            F,

            [Token(Token = "0x4005DF4")]
            G,

            [Token(Token = "0x4005DF5")]
            H,

            [Token(Token = "0x4005DF6")]
            I,

            [Token(Token = "0x4005DF7")]
            J,

            [Token(Token = "0x4005DF8")]
            K,

            [Token(Token = "0x4005DF9")]
            L,

            [Token(Token = "0x4005DFA")]
            M,

            [Token(Token = "0x4005DFB")]
            N,

            [Token(Token = "0x4005DFC")]
            O,

            [Token(Token = "0x4005DFD")]
            P,

            [Token(Token = "0x4005DFE")]
            Q,

            [Token(Token = "0x4005DFF")]
            R,

            [Token(Token = "0x4005E00")]
            S,

            [Token(Token = "0x4005E01")]
            T,

            [Token(Token = "0x4005E02")]
            U,

            [Token(Token = "0x4005E03")]
            V,

            [Token(Token = "0x4005E04")]
            W,

            [Token(Token = "0x4005E05")]
            X,

            [Token(Token = "0x4005E06")]
            Y,

            [Token(Token = "0x4005E07")]
            Z,
        }

        [Token(Token = "0x4005DE9")]
        [FieldOffset(Offset = "0x10")]
        public GameObject cam;

        [Token(Token = "0x4005DEA")]
        [FieldOffset(Offset = "0x18")]
        public bool deleteQuestion;

        [Token(Token = "0x4005DEB")]
        [FieldOffset(Offset = "0x1C")]
        public Hotkey hotkey;

        [Token(Token = "0x600666F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CameraObject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666F token=0x600666F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000F18")]
    public enum FileType
    {
        [Token(Token = "0x4005E09")]
        PNG,

        [Token(Token = "0x4005E0A")]
        JPG,
    }

    [Token(Token = "0x2000F19")]
    public enum CaptureMethod
    {
        [Token(Token = "0x4005E0C")]
        CaptureScreenshot,

        [Token(Token = "0x4005E0D")]
        RenderTexture,

        [Token(Token = "0x4005E0E")]
        Cutout,
    }

    [Token(Token = "0x2000F1A")]
    [CompilerGenerated]
    private sealed class _003CCaptureCutout_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005E0F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005E10")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005E11")]
        [FieldOffset(Offset = "0x20")]
        public ScreenshotCreator _003C_003E4__this;

        [Token(Token = "0x4005E12")]
        [FieldOffset(Offset = "0x28")]
        public int id;

        [Token(Token = "0x17000FC6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006673")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006673 token=0x6006673 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000FC7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006675")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006675 token=0x6006675 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006670")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCaptureCutout_003Ed__37(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006670 token=0x6006670 RVA=0x6C2010");
        }

        [Token(Token = "0x6006671")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006671 token=0x6006671 RVA=0x6C2000");
        }

        [Token(Token = "0x6006672")]
        [Address(RVA = "0x20C39E0", Offset = "0x20C23E0", VA = "0x1820C39E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006672 token=0x6006672 RVA=0x20C39E0");
        }

        [Token(Token = "0x6006674")]
        [Address(RVA = "0x20C4060", Offset = "0x20C2A60", VA = "0x1820C4060", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006674 token=0x6006674 RVA=0x20C4060");
        }
    }

    [Token(Token = "0x4005DD3")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public Color signatureColor;

    [Token(Token = "0x4005DD4")]
    [FieldOffset(Offset = "0x30")]
    public List<CameraObject> list;

    [Token(Token = "0x4005DD5")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public bool foldoutSettings;

    [Token(Token = "0x4005DD6")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("The name of your screenshot or screenshot session. Camera name and current date will be added automatically.")]
    public string customName;

    [Token(Token = "0x4005DD7")]
    [FieldOffset(Offset = "0x48")]
    public string customDirectory;

    [Token(Token = "0x4005DD8")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public int lastCamID;

    [Token(Token = "0x4005DD9")]
    [FieldOffset(Offset = "0x58")]
    [HideInInspector]
    public Camera lastCam;

    [Token(Token = "0x4005DDA")]
    [FieldOffset(Offset = "0x60")]
    public bool includeCamName;

    [Token(Token = "0x4005DDB")]
    [FieldOffset(Offset = "0x61")]
    public bool includeDate;

    [Token(Token = "0x4005DDC")]
    [FieldOffset(Offset = "0x62")]
    public bool includeResolution;

    [Token(Token = "0x4005DDD")]
    [FieldOffset(Offset = "0x64")]
    public FileType fileType;

    [Token(Token = "0x4005DDE")]
    [FieldOffset(Offset = "0x68")]
    public CaptureMethod captureMethod;

    [Token(Token = "0x4005DDF")]
    [FieldOffset(Offset = "0x6C")]
    public bool singleCamera;

    [Token(Token = "0x4005DE0")]
    [FieldOffset(Offset = "0x70")]
    public float renderSizeMultiplier;

    [Token(Token = "0x4005DE1")]
    [FieldOffset(Offset = "0x74")]
    public int captureSizeMultiplier;

    [Token(Token = "0x4005DE2")]
    [FieldOffset(Offset = "0x78")]
    public Vector2 cutoutPosition;

    [Token(Token = "0x4005DE3")]
    [FieldOffset(Offset = "0x80")]
    public Vector2 cutoutSize;

    [Token(Token = "0x4005DE4")]
    [FieldOffset(Offset = "0x88")]
    private GUIStyle cutoutBoxStyle;

    [Token(Token = "0x4005DE5")]
    [FieldOffset(Offset = "0x90")]
    public bool applicationPath;

    [Token(Token = "0x4005DE6")]
    [FieldOffset(Offset = "0x94")]
    private Vector2 lastP;

    [Token(Token = "0x4005DE7")]
    [FieldOffset(Offset = "0x9C")]
    private Vector2 lastS;

    [Token(Token = "0x4005DE8")]
    [FieldOffset(Offset = "0xA4")]
    private float timer;

    [Token(Token = "0x600665C")]
    [Address(RVA = "0x20C0A50", Offset = "0x20BF450", VA = "0x1820C0A50")]
    public void Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600665C token=0x600665C RVA=0x20C0A50");
    }

    [Token(Token = "0x600665D")]
    [Address(RVA = "0x20C0B00", Offset = "0x20BF500", VA = "0x1820C0B00")]
    public void RequestDelete(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600665D token=0x600665D RVA=0x20C0B00");
    }

    [Token(Token = "0x600665E")]
    [Address(RVA = "0x20C0B80", Offset = "0x20BF580", VA = "0x1820C0B80")]
    public void Delete(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600665E token=0x600665E RVA=0x20C0B80");
    }

    [Token(Token = "0x600665F")]
    [Address(RVA = "0x20C0C40", Offset = "0x20BF640", VA = "0x1820C0C40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600665F token=0x600665F RVA=0x20C0C40");
    }

    [Token(Token = "0x6006660")]
    [Address(RVA = "0x20C0D50", Offset = "0x20BF750", VA = "0x1820C0D50")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006660 token=0x6006660 RVA=0x20C0D50");
    }

    [Token(Token = "0x6006661")]
    [Address(RVA = "0x20C1160", Offset = "0x20BFB60", VA = "0x1820C1160")]
    private void activateCameraID(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006661 token=0x6006661 RVA=0x20C1160");
    }

    [Token(Token = "0x6006662")]
    [Address(RVA = "0x20C13F0", Offset = "0x20BFDF0", VA = "0x1820C13F0")]
    public string getSaveDirectory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006662 token=0x6006662 RVA=0x20C13F0");
    }

    [Token(Token = "0x6006663")]
    [Address(RVA = "0x20C1500", Offset = "0x20BFF00", VA = "0x1820C1500")]
    private string checkSaveDirectory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006663 token=0x6006663 RVA=0x20C1500");
    }

    [Token(Token = "0x6006664")]
    [Address(RVA = "0x20C1630", Offset = "0x20C0030", VA = "0x1820C1630")]
    private void initCutoutBoxStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006664 token=0x6006664 RVA=0x20C1630");
    }

    [Token(Token = "0x6006665")]
    [Address(RVA = "0x20C1960", Offset = "0x20C0360", VA = "0x1820C1960")]
    private void clampCutoutBox()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006665 token=0x6006665 RVA=0x20C1960");
    }

    [Token(Token = "0x6006666")]
    [Address(RVA = "0x20C1B60", Offset = "0x20C0560", VA = "0x1820C1B60")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006666 token=0x6006666 RVA=0x20C1B60");
    }

    [Token(Token = "0x6006667")]
    [Address(RVA = "0x20C1D30", Offset = "0x20C0730", VA = "0x1820C1D30")]
    public void CaptureCutoutVoid(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006667 token=0x6006667 RVA=0x20C1D30");
    }

    [Token(Token = "0x6006668")]
    [Address(RVA = "0x20C1D80", Offset = "0x20C0780", VA = "0x1820C1D80")]
    [IteratorStateMachine(typeof(_003CCaptureCutout_003Ed__37))]
    public IEnumerator CaptureCutout(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006668 token=0x6006668 RVA=0x20C1D80");
    }

    [Token(Token = "0x6006669")]
    [Address(RVA = "0x20C1E30", Offset = "0x20C0830", VA = "0x1820C1E30")]
    private void cutoutEmptyCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006669 token=0x6006669 RVA=0x20C1E30");
    }

    [Token(Token = "0x600666A")]
    [Address(RVA = "0x20C2100", Offset = "0x20C0B00", VA = "0x1820C2100")]
    public void CaptureScreenshots(int id, bool fallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666A token=0x600666A RVA=0x20C2100");
    }

    [Token(Token = "0x600666B")]
    [Address(RVA = "0x20C2210", Offset = "0x20C0C10", VA = "0x1820C2210")]
    public void CaptureRenderTexture(Camera attachedCam, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666B token=0x600666B RVA=0x20C2210");
    }

    [Token(Token = "0x600666C")]
    [Address(RVA = "0x20C2C00", Offset = "0x20C1600", VA = "0x1820C2C00")]
    public string getFileName(int camID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666C token=0x600666C RVA=0x20C2C00");
    }

    [Token(Token = "0x600666D")]
    [Address(RVA = "0x20C3080", Offset = "0x20C1A80", VA = "0x1820C3080")]
    public string getResolution()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666D token=0x600666D RVA=0x20C3080");
    }

    [Token(Token = "0x600666E")]
    [Address(RVA = "0x20C37E0", Offset = "0x20C21E0", VA = "0x1820C37E0")]
    public ScreenshotCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600666E token=0x600666E RVA=0x20C37E0");
    }
}
