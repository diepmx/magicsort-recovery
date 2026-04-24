using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Tests;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water
{
	// Token: 0x020003CB RID: 971
	public abstract class WaterShapeRenderer : MonoBehaviour
	{
		// Token: 0x06001619 RID: 5657 RVA: 0x00007BEA File Offset: 0x00005DEA
		public void OnEnable()
		{
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00007BEC File Offset: 0x00005DEC
		private void Initialize()
		{
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00007BEE File Offset: 0x00005DEE
		public void ToggleWaterShape(bool active)
		{
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00007BF0 File Offset: 0x00005DF0
		private void UpdateMaterialProperties()
		{
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00007BF2 File Offset: 0x00005DF2
		public void SetColorSprite(Sprite sprite)
		{
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00007BF4 File Offset: 0x00005DF4
		public void OnBottleSelected(bool canPlayAnimation)
		{
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00007BF6 File Offset: 0x00005DF6
		public void OnRisingAnimationStart()
		{
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public virtual void OnRisingAnimationEnd()
		{
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00007BFA File Offset: 0x00005DFA
		public void PlayLevelStartAnimation()
		{
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00007BFC File Offset: 0x00005DFC
		protected void PlayAnimation(EclipseAnimationConfig config)
		{
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00007BFE File Offset: 0x00005DFE
		protected void StartRisingAnimation(EclipseAnimationConfig animationConfig, float duration)
		{
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00007C00 File Offset: 0x00005E00
		private void ClearTweens()
		{
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00007C02 File Offset: 0x00005E02
		protected Tween EndRisingAnimation(EclipseAnimationConfig animationConfig, float duration)
		{
			return null;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00007C05 File Offset: 0x00005E05
		public virtual void PlayDailyBlobBelowWaterShake()
		{
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00007C07 File Offset: 0x00005E07
		private void ApplyConfig(EclipseAnimationConfig config)
		{
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x00007C09 File Offset: 0x00005E09
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00007C0B File Offset: 0x00005E0B
		public void PlayColor(ColorAndColorId colorAndColorId, float duration)
		{
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0002878C File Offset: 0x0002698C
		public Vector3 GetTopPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000287A4 File Offset: 0x000269A4
		public Vector3 GetTopLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00007C0D File Offset: 0x00005E0D
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x04000BDD RID: 3037
		[SerializeField]
		private Color _color;

		// Token: 0x04000BDE RID: 3038
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000BDF RID: 3039
		private float _speed;

		// Token: 0x04000BE0 RID: 3040
		private float _aboveWaveLength;

		// Token: 0x04000BE1 RID: 3041
		protected float _aboveWaveHeight;

		// Token: 0x04000BE2 RID: 3042
		private float _aboveWaveDirectionX;

		// Token: 0x04000BE3 RID: 3043
		private float _aboveWaveDirectionY;

		// Token: 0x04000BE4 RID: 3044
		private float _belowWaveLength;

		// Token: 0x04000BE5 RID: 3045
		protected float _belowWaveHeight;

		// Token: 0x04000BE6 RID: 3046
		private float _belowWaveDirectionX;

		// Token: 0x04000BE7 RID: 3047
		private float _belowWaveDirectionY;

		// Token: 0x04000BE8 RID: 3048
		private float _belowWaveCustomTime;

		// Token: 0x04000BE9 RID: 3049
		protected float _belowAdditionalWaveHeight;

		// Token: 0x04000BEA RID: 3050
		private MaterialPropertyBlock _propertiesCache;

		// Token: 0x04000BEB RID: 3051
		[SerializeField]
		private EclipseAnimationConfig _defaultAnimation;

		// Token: 0x04000BEC RID: 3052
		[SerializeField]
		protected EclipseAnimationConfig _onRisingAnimationEndEnd;

		// Token: 0x04000BED RID: 3053
		[SerializeField]
		private EclipseAnimationConfig _bottleSelectionAnimation;

		// Token: 0x04000BEE RID: 3054
		[SerializeField]
		private EclipseAnimationConfig _bottleEntranceAnimation;

		// Token: 0x04000BEF RID: 3055
		[SerializeField]
		private EclipseAnimationConfig _risingAnimationStart;

		// Token: 0x04000BF0 RID: 3056
		[SerializeField]
		protected EclipseAnimationConfig _risingAnimationEnd;

		// Token: 0x04000BF1 RID: 3057
		[SerializeField]
		protected EclipseAnimationConfig _risingAnimationEndStart;

		// Token: 0x04000BF2 RID: 3058
		private static readonly int Color1;

		// Token: 0x04000BF3 RID: 3059
		private static readonly int Speed;

		// Token: 0x04000BF4 RID: 3060
		private static readonly int AboveWaveLength;

		// Token: 0x04000BF5 RID: 3061
		private static readonly int AboveWaveHeight;

		// Token: 0x04000BF6 RID: 3062
		private static readonly int AboveWaveDirectionX;

		// Token: 0x04000BF7 RID: 3063
		private static readonly int AboveWaveDirectionY;

		// Token: 0x04000BF8 RID: 3064
		private static readonly int BelowWaveLength;

		// Token: 0x04000BF9 RID: 3065
		private static readonly int BelowWaveHeight;

		// Token: 0x04000BFA RID: 3066
		private static readonly int BelowWaveDirectionX;

		// Token: 0x04000BFB RID: 3067
		private static readonly int BelowWaveDirectionY;

		// Token: 0x04000BFC RID: 3068
		private static readonly int BelowWaveCustomTime;

		// Token: 0x04000BFD RID: 3069
		private static readonly int BelowAdditionalWaveHeight;

		// Token: 0x04000BFE RID: 3070
		private Tween _playAnimationTween;

		// Token: 0x04000BFF RID: 3071
		private Tween _startRisingAnimationTween;

		// Token: 0x04000C00 RID: 3072
		private Tween _colorChangeTween;

		// Token: 0x04000C01 RID: 3073
		protected Tween SlowDownRisingAnimationTween;

		// Token: 0x04000C02 RID: 3074
		protected Tween SlowDownRisingAnimationEndTween;

		// Token: 0x04000C03 RID: 3075
		protected Sequence ActiveSequence;
	}
}
