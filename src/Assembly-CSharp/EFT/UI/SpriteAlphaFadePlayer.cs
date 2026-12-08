// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003773")]
public sealed class SpriteAlphaFadePlayer : SpriteAnimationPlayer, SpriteAlphaFadePlayer.ITweenController
{
    [Token(Token = "0x2003774")]
    public interface ITweenController
    {
        [Token(Token = "0x6015412")]
        void Run(Tween tween);

        [Token(Token = "0x6015413")]
        void Stop();
    }

    [Token(Token = "0x2003775")]
    private interface IFloatTargetGroup
    {
        [Token(Token = "0x1700377D")]
        bool HasTargets
        {
            [Token(Token = "0x6015414")]
            get;
        }

        [Token(Token = "0x6015415")]
        void CacheDefaults();

        [Token(Token = "0x6015416")]
        void ApplyValue(float value);
    }

    [Token(Token = "0x2003776")]
    private sealed class FloatTargetGroup<T> : IFloatTargetGroup
        where T : UnityEngine.Object
    {
        [Token(Token = "0x4011CDA")]
        private const float MIN_AUTHORED_VALUE = 0.0001f;

        [Token(Token = "0x4011CDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Func<T[]> _getTargets;

        [Token(Token = "0x4011CDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Func<T, float> _getValue;

        [Token(Token = "0x4011CDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Action<T, float> _setValue;

        [Token(Token = "0x4011CDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float[] _defaultValues;

        [Token(Token = "0x1700377E")]
        public bool HasTargets
        {
            [Token(Token = "0x6015417")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015417 token=0x6015417 RVA=unavailable"); }
        }

        [Token(Token = "0x6015418")]
        public FloatTargetGroup(Func<T[]> getTargets, Func<T, float> getValue, Action<T, float> setValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015418 token=0x6015418 RVA=unavailable");
        }

        [Token(Token = "0x6015419")]
        public void CacheDefaults()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015419 token=0x6015419 RVA=unavailable");
        }

        [Token(Token = "0x601541A")]
        public void ApplyValue(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601541A token=0x601541A RVA=unavailable");
        }

        [Token(Token = "0x601541B")]
        private float ReadAuthoredValue(T target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601541B token=0x601541B RVA=unavailable");
        }
    }

    [Token(Token = "0x4011CD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image[] _images;

    [Token(Token = "0x4011CD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup[] _canvasGroups;

    [Token(Token = "0x4011CD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [FormerlySerializedAs("_idleAlpha")]
    [SerializeField]
    private float _idleValue;

    [Token(Token = "0x4011CD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    [FormerlySerializedAs("_hoverAlpha")]
    [SerializeField]
    private float _hoverValue;

    [Token(Token = "0x4011CD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private IFloatTargetGroup[] _floatTargetGroups;

    [Token(Token = "0x4011CD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _progress;

    [Token(Token = "0x4011CD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Tween _progressTween;

    [Token(Token = "0x4011CD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private ITweenController _activeTweenController;

    [Token(Token = "0x60153F8")]
    [Address(RVA = "0x149FD60", Offset = "0x149E760", VA = "0x18149FD60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F8 token=0x60153F8 RVA=0x149FD60");
    }

    [Token(Token = "0x60153F9")]
    [Address(RVA = "0x149FD90", Offset = "0x149E790", VA = "0x18149FD90")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F9 token=0x60153F9 RVA=0x149FD90");
    }

    [Token(Token = "0x60153FA")]
    [Address(RVA = "0x149FE30", Offset = "0x149E830", VA = "0x18149FE30", Slot = "19")]
    public override void SetSprites(Sprite idleSprite, Sprite hoverSprite, [Optional] Sprite[] hoverAnimationSprites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FA token=0x60153FA RVA=0x149FE30");
    }

    [Token(Token = "0x60153FB")]
    [Address(RVA = "0x14A0040", Offset = "0x149EA40", VA = "0x1814A0040", Slot = "20")]
    public override void OnMouseOver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FB token=0x60153FB RVA=0x14A0040");
    }

    [Token(Token = "0x60153FC")]
    [Address(RVA = "0x14A0100", Offset = "0x149EB00", VA = "0x1814A0100", Slot = "21")]
    public override void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FC token=0x60153FC RVA=0x14A0100");
    }

    [Token(Token = "0x60153FD")]
    [Address(RVA = "0x14A01B0", Offset = "0x149EBB0", VA = "0x1814A01B0")]
    public void StartPreview(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FD token=0x60153FD RVA=0x14A01B0");
    }

    [Token(Token = "0x60153FE")]
    [Address(RVA = "0x14A0280", Offset = "0x149EC80", VA = "0x1814A0280")]
    public void StopPreview(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FE token=0x60153FE RVA=0x14A0280");
    }

    [Token(Token = "0x60153FF")]
    [Address(RVA = "0x14A0340", Offset = "0x149ED40", VA = "0x1814A0340")]
    public void ResetPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153FF token=0x60153FF RVA=0x14A0340");
    }

    [Token(Token = "0x6015400")]
    [Address(RVA = "0x14A03E0", Offset = "0x149EDE0", VA = "0x1814A03E0")]
    private void EnsureFloatTargetsCached()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015400 token=0x6015400 RVA=0x14A03E0");
    }

    [Token(Token = "0x6015401")]
    [Address(RVA = "0x14A0500", Offset = "0x149EF00", VA = "0x1814A0500")]
    private void EnsureFloatTargetGroupsInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015401 token=0x6015401 RVA=0x14A0500");
    }

    [Token(Token = "0x6015402")]
    [Address(RVA = "0x14A08A0", Offset = "0x149F2A0", VA = "0x1814A08A0")]
    private bool HasFloatTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015402 token=0x6015402 RVA=0x14A08A0");
    }

    [Token(Token = "0x6015403")]
    [Address(RVA = "0x14A0950", Offset = "0x149F350", VA = "0x1814A0950")]
    private void AnimateProgress(float targetProgress, ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015403 token=0x6015403 RVA=0x14A0950");
    }

    [Token(Token = "0x6015404")]
    [Address(RVA = "0x14A0D50", Offset = "0x149F750", VA = "0x1814A0D50")]
    private void ApplyProgress(float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015404 token=0x6015404 RVA=0x14A0D50");
    }

    [Token(Token = "0x6015405")]
    [Address(RVA = "0x14A0EC0", Offset = "0x149F8C0", VA = "0x1814A0EC0")]
    private float GetImageAlpha(Image image)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015405 token=0x6015405 RVA=0x14A0EC0");
    }

    [Token(Token = "0x6015406")]
    [Address(RVA = "0x14A0F00", Offset = "0x149F900", VA = "0x1814A0F00")]
    private void SetImageAlpha(Image image, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015406 token=0x6015406 RVA=0x14A0F00");
    }

    [Token(Token = "0x6015407")]
    [Address(RVA = "0x14A0FA0", Offset = "0x149F9A0", VA = "0x1814A0FA0")]
    private float GetCanvasGroupAlpha(CanvasGroup canvasGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015407 token=0x6015407 RVA=0x14A0FA0");
    }

    [Token(Token = "0x6015408")]
    [Address(RVA = "0x14A1040", Offset = "0x149FA40", VA = "0x1814A1040")]
    private void SetCanvasGroupAlpha(CanvasGroup canvasGroup, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015408 token=0x6015408 RVA=0x14A1040");
    }

    [Token(Token = "0x6015409")]
    [Address(RVA = "0x14A1070", Offset = "0x149FA70", VA = "0x1814A1070")]
    private void ResetProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015409 token=0x6015409 RVA=0x14A1070");
    }

    [Token(Token = "0x601540A")]
    [Address(RVA = "0x14A1160", Offset = "0x149FB60", VA = "0x1814A1160")]
    private void OnAnimationCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601540A token=0x601540A RVA=0x14A1160");
    }

    [Token(Token = "0x601540B")]
    [Address(RVA = "0x14A1270", Offset = "0x149FC70", VA = "0x1814A1270", Slot = "22")]
    private void EFT_002EUI_002ESpriteAlphaFadePlayer_002EITweenController_002ERun(Tween tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601540B token=0x601540B RVA=0x14A1270");
    }

    [Token(Token = "0x601540C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void EFT_002EUI_002ESpriteAlphaFadePlayer_002EITweenController_002EStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601540C token=0x601540C RVA=0x6C2000");
    }

    [Token(Token = "0x601540D")]
    [Address(RVA = "0x14A12B0", Offset = "0x149FCB0", VA = "0x1814A12B0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601540D token=0x601540D RVA=0x14A12B0");
    }

    [Token(Token = "0x601540E")]
    [Address(RVA = "0x14A1300", Offset = "0x149FD00", VA = "0x1814A1300")]
    public SpriteAlphaFadePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601540E token=0x601540E RVA=0x14A1300");
    }

    [Token(Token = "0x601540F")]
    [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
    [CompilerGenerated]
    private Image[] _003CEnsureFloatTargetGroupsInitialized_003Eb__18_0()
    {
        // Reimplemented token=0x0601540F nativeRVA=0x722900.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._images;
    }

    [Token(Token = "0x6015410")]
    [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
    [CompilerGenerated]
    private CanvasGroup[] _003CEnsureFloatTargetGroupsInitialized_003Eb__18_1()
    {
        // Reimplemented token=0x06015410 nativeRVA=0x702D60.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._canvasGroups;
    }

    [Token(Token = "0x6015411")]
    [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
    [CompilerGenerated]
    private float _003CAnimateProgress_003Eb__20_0()
    {
        // Reimplemented token=0x06015411 nativeRVA=0x14A1320.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._progress;
    }
}
