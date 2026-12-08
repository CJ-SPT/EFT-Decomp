// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x2001668")]
internal class ChartMaterialController
    : MonoBehaviour,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
{
    [Token(Token = "0x400865D")]
    [FieldOffset(Offset = "0x0")]
    private static bool WarnedNull;

    [Token(Token = "0x400865E")]
    [FieldOffset(Offset = "0x20")]
    public bool HandleEvents;

    [Token(Token = "0x400865F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ChartDynamicMaterial materials;

    [Token(Token = "0x4008660")]
    [FieldOffset(Offset = "0x30")]
    internal ChartItemMaterialLerpEffect mLerpEffect;

    [Token(Token = "0x4008661")]
    [FieldOffset(Offset = "0x38")]
    private Color mLerpTo;

    [Token(Token = "0x4008662")]
    [FieldOffset(Offset = "0x48")]
    private Color mLerpFrom;

    [Token(Token = "0x4008663")]
    [FieldOffset(Offset = "0x58")]
    private Renderer mRenderer;

    [Token(Token = "0x4008664")]
    [FieldOffset(Offset = "0x60")]
    private Material mMat;

    [Token(Token = "0x4008665")]
    [FieldOffset(Offset = "0x68")]
    private Graphic mCanvasRenderer;

    [Token(Token = "0x4008666")]
    [FieldOffset(Offset = "0x70")]
    private bool mMouseOver;

    [Token(Token = "0x4008667")]
    [FieldOffset(Offset = "0x71")]
    private bool mMouseDown;

    [Token(Token = "0x4008668")]
    [FieldOffset(Offset = "0x74")]
    private int? CombineId;

    [Token(Token = "0x4008669")]
    [FieldOffset(Offset = "0x7C")]
    private float mAccumilatedTime;

    [Token(Token = "0x400866A")]
    [FieldOffset(Offset = "0x80")]
    private bool mLerping;

    [Token(Token = "0x1700152F")]
    internal ChartDynamicMaterial Materials
    {
        [Token(Token = "0x6009075")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06009075 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.materials;
        }
        [Token(Token = "0x6009076")]
        [Address(RVA = "0x24A2410", Offset = "0x24A0E10", VA = "0x1824A2410")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009076 token=0x6009076 RVA=0x24A2410"); }
    }

    [Token(Token = "0x6009077")]
    [Address(RVA = "0x24A2600", Offset = "0x24A1000", VA = "0x1824A2600")]
    private void SetMaterial(Material m, Material fallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009077 token=0x6009077 RVA=0x24A2600");
    }

    [Token(Token = "0x6009078")]
    [Address(RVA = "0x24A2B30", Offset = "0x24A1530", VA = "0x1824A2B30")]
    private void WarnNullItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009078 token=0x6009078 RVA=0x24A2B30");
    }

    [Token(Token = "0x6009079")]
    [Address(RVA = "0x24A2BD0", Offset = "0x24A15D0", VA = "0x1824A2BD0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009079 token=0x6009079 RVA=0x24A2BD0");
    }

    [Token(Token = "0x600907A")]
    [Address(RVA = "0x24A2C60", Offset = "0x24A1660", VA = "0x1824A2C60")]
    private int Combine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907A token=0x600907A RVA=0x24A2C60");
    }

    [Token(Token = "0x600907B")]
    [Address(RVA = "0x24A2D10", Offset = "0x24A1710", VA = "0x1824A2D10")]
    public void TriggerOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907B token=0x600907B RVA=0x24A2D10");
    }

    [Token(Token = "0x600907C")]
    [Address(RVA = "0x24A2D20", Offset = "0x24A1720", VA = "0x1824A2D20")]
    public void TriggerOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907C token=0x600907C RVA=0x24A2D20");
    }

    [Token(Token = "0x600907D")]
    [Address(RVA = "0x24A2D30", Offset = "0x24A1730", VA = "0x1824A2D30")]
    private void OnMouseEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907D token=0x600907D RVA=0x24A2D30");
    }

    [Token(Token = "0x600907E")]
    [Address(RVA = "0x24A2D50", Offset = "0x24A1750", VA = "0x1824A2D50")]
    private void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907E token=0x600907E RVA=0x24A2D50");
    }

    [Token(Token = "0x600907F")]
    [Address(RVA = "0x24A2D70", Offset = "0x24A1770", VA = "0x1824A2D70")]
    private void OnMouseDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600907F token=0x600907F RVA=0x24A2D70");
    }

    [Token(Token = "0x6009080")]
    [Address(RVA = "0x24A2D90", Offset = "0x24A1790", VA = "0x1824A2D90")]
    private void OnMouseUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009080 token=0x6009080 RVA=0x24A2D90");
    }

    [Token(Token = "0x6009081")]
    [Address(RVA = "0x24A2DB0", Offset = "0x24A17B0", VA = "0x1824A2DB0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009081 token=0x6009081 RVA=0x24A2DB0");
    }

    [Token(Token = "0x6009082")]
    [Address(RVA = "0x24A2FC0", Offset = "0x24A19C0", VA = "0x1824A2FC0")]
    private Color GetColorCombine(Material m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009082 token=0x6009082 RVA=0x24A2FC0");
    }

    [Token(Token = "0x6009083")]
    [Address(RVA = "0x24A30A0", Offset = "0x24A1AA0", VA = "0x1824A30A0")]
    private void SetColorCombine(Material m, Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009083 token=0x6009083 RVA=0x24A30A0");
    }

    [Token(Token = "0x6009084")]
    [Address(RVA = "0x24A31D0", Offset = "0x24A1BD0", VA = "0x1824A31D0")]
    private void SetRendererColor(Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009084 token=0x6009084 RVA=0x24A31D0");
    }

    [Token(Token = "0x6009085")]
    [Address(RVA = "0x24A3B30", Offset = "0x24A2530", VA = "0x1824A3B30")]
    private void SetColor(Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009085 token=0x6009085 RVA=0x24A3B30");
    }

    [Token(Token = "0x6009086")]
    [Address(RVA = "0x24A40C0", Offset = "0x24A2AC0", VA = "0x1824A40C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009086 token=0x6009086 RVA=0x24A40C0");
    }

    [Token(Token = "0x6009087")]
    [Address(RVA = "0x24A4200", Offset = "0x24A2C00", VA = "0x1824A4200")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009087 token=0x6009087 RVA=0x24A4200");
    }

    [Token(Token = "0x6009088")]
    [Address(RVA = "0x24A2D30", Offset = "0x24A1730", VA = "0x1824A2D30", Slot = "4")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009088 token=0x6009088 RVA=0x24A2D30");
    }

    [Token(Token = "0x6009089")]
    [Address(RVA = "0x24A2D50", Offset = "0x24A1750", VA = "0x1824A2D50", Slot = "5")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009089 token=0x6009089 RVA=0x24A2D50");
    }

    [Token(Token = "0x600908A")]
    [Address(RVA = "0x24A2D70", Offset = "0x24A1770", VA = "0x1824A2D70", Slot = "6")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600908A token=0x600908A RVA=0x24A2D70");
    }

    [Token(Token = "0x600908B")]
    [Address(RVA = "0x24A2D90", Offset = "0x24A1790", VA = "0x1824A2D90", Slot = "7")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600908B token=0x600908B RVA=0x24A2D90");
    }

    [Token(Token = "0x600908C")]
    [Address(RVA = "0x24A4390", Offset = "0x24A2D90", VA = "0x1824A4390")]
    public ChartMaterialController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600908C token=0x600908C RVA=0x24A4390");
    }
}
