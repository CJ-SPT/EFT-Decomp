// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200381F")]
public class EnvironmentUIRoot : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003820")]
    private struct EnvironmentEventObject
    {
        [Token(Token = "0x40120BF")]
        [FieldOffset(Offset = "0x0")]
        public EEventType EventType;

        [Token(Token = "0x40120C0")]
        [FieldOffset(Offset = "0x8")]
        public GameObject[] GameObjects;
    }

    [Token(Token = "0x40120B6")]
    [FieldOffset(Offset = "0x20")]
    public CanvasGroup Shading;

    [Token(Token = "0x40120B7")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x40120B8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private EnvironmentCameraMotion _cameraMotion;

    [Token(Token = "0x40120B9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Light[] MainScreenLights;

    [Token(Token = "0x40120BA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private GameObject[] MainScreenObjects;

    [Token(Token = "0x40120BB")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private ScreenPositionAnchor[] ScreenAnchors;

    [Token(Token = "0x40120BC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EnvironmentEventObject[] EventObjects;

    [Token(Token = "0x40120BD")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private GameObject _regularLogo;

    [Token(Token = "0x40120BE")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private GameObject _pveLogo;

    [Token(Token = "0x170037F5")]
    public bool IsActive
    {
        [Token(Token = "0x60157B1")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060157B1 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x60157B2")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060157B2 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x60157B3")]
    [Address(RVA = "0x14E7D20", Offset = "0x14E6720", VA = "0x1814E7D20", Slot = "4")]
    public virtual Task WarmupAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B3 token=0x60157B3 RVA=0x14E7D20");
    }

    [Token(Token = "0x60157B4")]
    [Address(RVA = "0x14E7DC0", Offset = "0x14E67C0", VA = "0x1814E7DC0", Slot = "5")]
    public virtual void Show(Action callbackOnShow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B4 token=0x60157B4 RVA=0x14E7DC0");
    }

    [Token(Token = "0x60157B5")]
    [Address(RVA = "0x14E7E20", Offset = "0x14E6820", VA = "0x1814E7E20", Slot = "6")]
    public virtual void Hide(Action callbackOnHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B5 token=0x60157B5 RVA=0x14E7E20");
    }

    [Token(Token = "0x60157B6")]
    [Address(RVA = "0x14E7E80", Offset = "0x14E6880", VA = "0x1814E7E80", Slot = "7")]
    public virtual void Init(Camera alignmentCamera, IReadOnlyCollection<EEventType> events, bool isMain, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B6 token=0x60157B6 RVA=0x14E7E80");
    }

    [Token(Token = "0x60157B7")]
    [Address(RVA = "0x14E8010", Offset = "0x14E6A10", VA = "0x1814E8010")]
    public void SetGameModeLogo(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B7 token=0x60157B7 RVA=0x14E8010");
    }

    [Token(Token = "0x60157B8")]
    [Address(RVA = "0x14E81C0", Offset = "0x14E6BC0", VA = "0x1814E81C0")]
    private void SetAlignmentCamera(Camera newCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B8 token=0x60157B8 RVA=0x14E81C0");
    }

    [Token(Token = "0x60157B9")]
    [Address(RVA = "0x14E8300", Offset = "0x14E6D00", VA = "0x1814E8300")]
    public void SetCameraActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157B9 token=0x60157B9 RVA=0x14E8300");
    }

    [Token(Token = "0x60157BA")]
    [Address(RVA = "0x14E8490", Offset = "0x14E6E90", VA = "0x1814E8490")]
    public void SetMain(bool isMain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BA token=0x60157BA RVA=0x14E8490");
    }

    [Token(Token = "0x60157BB")]
    [Address(RVA = "0x14E8780", Offset = "0x14E7180", VA = "0x1814E8780")]
    public bool SetEvents(IReadOnlyCollection<EEventType> events)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BB token=0x60157BB RVA=0x14E8780");
    }

    [Token(Token = "0x60157BC")]
    [Address(RVA = "0x14E88C0", Offset = "0x14E72C0", VA = "0x1814E88C0")]
    public void RandomRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BC token=0x60157BC RVA=0x14E88C0");
    }

    [Token(Token = "0x60157BD")]
    [Address(RVA = "0x14E88F0", Offset = "0x14E72F0", VA = "0x1814E88F0")]
    public void ResetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BD token=0x60157BD RVA=0x14E88F0");
    }

    [Token(Token = "0x60157BE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EnvironmentUIRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BE token=0x60157BE RVA=0x6C3700");
    }
}
