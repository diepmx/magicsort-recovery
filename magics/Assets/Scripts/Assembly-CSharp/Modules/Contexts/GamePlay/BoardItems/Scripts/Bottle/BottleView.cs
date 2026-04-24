using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FE RID: 1022
	public class BottleView : AItemView
	{
		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x0000884C File Offset: 0x00006A4C
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x00008854 File Offset: 0x00006A54
		public BottleOutlines BottleOutlines { get; private set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0000885D File Offset: 0x00006A5D
		public WaterParticleView WaterParticleView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x00008860 File Offset: 0x00006A60
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x00008868 File Offset: 0x00006A68
		public float BottleBoundsHeightOffset { get; private set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x00008871 File Offset: 0x00006A71
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x00008879 File Offset: 0x00006A79
		public float BottleBoundsHeightExtraMargin { get; private set; }

		// Token: 0x060018D7 RID: 6359 RVA: 0x00008882 File Offset: 0x00006A82
		public override void Initialize()
		{
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x00008884 File Offset: 0x00006A84
		public override void Show()
		{
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x00008886 File Offset: 0x00006A86
		public override void Hide()
		{
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x00008888 File Offset: 0x00006A88
		public override void Spawn()
		{
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x0000888A File Offset: 0x00006A8A
		public void Prepare(int height, int bottleAndWaterVariant, int frontSortOrder, int backSortOrder)
		{
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0000888C File Offset: 0x00006A8C
		public override void Recycle()
		{
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0000888E File Offset: 0x00006A8E
		[Button]
		public void OnFilled(int bottleHeight, ColorAndColorId winParticleColor, Sorting sorting, bool hasAnimationBlockingBlocker)
		{
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00008890 File Offset: 0x00006A90
		[Button]
		public void OnUndoFilled()
		{
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x00008892 File Offset: 0x00006A92
		public Transform GetWaterLineTransformLeft()
		{
			return null;
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x00008895 File Offset: 0x00006A95
		public Transform GetWaterLineTransformRight()
		{
			return null;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00028AEC File Offset: 0x00026CEC
		public Vector3 GetBlobUpPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x00008898 File Offset: 0x00006A98
		public WaterLineStartView GetRightWaterLineStartView()
		{
			return null;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0000889B File Offset: 0x00006A9B
		public WaterLineStartView GetLeftWaterLineStartView()
		{
			return null;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0000889E File Offset: 0x00006A9E
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x000088A0 File Offset: 0x00006AA0
		private void SetBottleHeightAndVariant(int height, int variant)
		{
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x000088A2 File Offset: 0x00006AA2
		private void EnableBottleVisuals(BottleByHeight bottleByHeight)
		{
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000088A4 File Offset: 0x00006AA4
		private void DisableBottleVisuals(BottleByHeight bottleByHeight)
		{
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000088A6 File Offset: 0x00006AA6
		public void BottleRevealAnimation(int bottleHeight, float delay)
		{
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000088A8 File Offset: 0x00006AA8
		public void HideBottle()
		{
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000088AA File Offset: 0x00006AAA
		[Button]
		public void MagicBottleRevealAnimation()
		{
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x000088AC File Offset: 0x00006AAC
		public Tween PlayShuffleAnimation(Vector3 initialPosition)
		{
			return null;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000088AF File Offset: 0x00006AAF
		public Tween PlayShuffleAnimationForGenerator(Vector3 initialPosition)
		{
			return null;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000088B2 File Offset: 0x00006AB2
		public Tween PlayGeneratorFillAnimation()
		{
			return null;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000088B5 File Offset: 0x00006AB5
		public Tween PlayGeneratorExplosionAnimation(Vector3 toPosition)
		{
			return null;
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x000088B8 File Offset: 0x00006AB8
		public Tween PlayGeneratorClipsAnimation(Vector3 toPosition)
		{
			return null;
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000088BB File Offset: 0x00006ABB
		public void DailyBottleStretchIn()
		{
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000088BD File Offset: 0x00006ABD
		public void DailyBottleStretchOut()
		{
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00028B04 File Offset: 0x00026D04
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000088BF File Offset: 0x00006ABF
		public void PlaySnitchHitToBottleFx()
		{
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x000088C1 File Offset: 0x00006AC1
		public void PlayEmptyBottleFx()
		{
		}

		// Token: 0x04000D49 RID: 3401
		[SerializeField]
		private Animation _animation;

		// Token: 0x04000D4A RID: 3402
		[SerializeField]
		private SpriteRenderer _spriteRendererFront;

		// Token: 0x04000D4B RID: 3403
		[SerializeField]
		private SpriteRenderer _spriteRendererBack;

		// Token: 0x04000D4C RID: 3404
		[SerializeField]
		private SpriteRenderer _additiveSprite;

		// Token: 0x04000D4D RID: 3405
		[SerializeField]
		private SpriteRenderer _multiplySprite;

		// Token: 0x04000D4E RID: 3406
		[SerializeField]
		private List<BottleByHeight> _bottleByHeights;

		// Token: 0x04000D4F RID: 3407
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000D50 RID: 3408
		[SerializeField]
		private WaterParticleView _waterParticleView;

		// Token: 0x04000D51 RID: 3409
		[SerializeField]
		private ParticleSystem _revealParticleFor4Unit;

		// Token: 0x04000D52 RID: 3410
		[SerializeField]
		private ParticleSystem _revealParticleFor2Unit;

		// Token: 0x04000D53 RID: 3411
		[SerializeField]
		private ParticleSystem _revealParticleFor1Unit;

		// Token: 0x04000D54 RID: 3412
		[SerializeField]
		private BottleStopperView _bottleStopperView;

		// Token: 0x04000D55 RID: 3413
		[SerializeField]
		private BottleFillAnimationConfig _bottleFillAnimationConfig;

		// Token: 0x04000D56 RID: 3414
		[SerializeField]
		public BottleShuffleAnimationConfig _bottleShuffleAnimationConfig;

		// Token: 0x04000D57 RID: 3415
		[SerializeField]
		public BottleShuffleAnimationConfig _bottleShuffleAnimationConfigForGenerator;

		// Token: 0x04000D58 RID: 3416
		[SerializeField]
		private BottleAnimationForGeneratorConfig _bottleAnimationForGeneratorConfig;

		// Token: 0x04000D59 RID: 3417
		[SerializeField]
		private BottleRevealAnimationConfig _bottleRevealAnimationConfigFor4Unit;

		// Token: 0x04000D5A RID: 3418
		[SerializeField]
		private BottleRevealAnimationConfig _bottleRevealAnimationConfigFor2Unit;

		// Token: 0x04000D5B RID: 3419
		[SerializeField]
		private BottleRevealAnimationConfig _bottleRevealAnimationConfigFor1Unit;

		// Token: 0x04000D5C RID: 3420
		[SerializeField]
		private DailyBottleStretchAnimationConfig _dailyBottleStretchAnimationConfig;

		// Token: 0x04000D5D RID: 3421
		[SerializeField]
		private Transform _snitchTargetPosition;

		// Token: 0x04000D5E RID: 3422
		[SerializeField]
		private ParticleSystem _snitchHitToBottleFx;

		// Token: 0x04000D5F RID: 3423
		[SerializeField]
		private BottleCompleteAnimationController _bottleCompleteAnimationController;

		// Token: 0x04000D60 RID: 3424
		[SerializeField]
		private ParticleSystem _bottleEmptyParticle;

		// Token: 0x04000D63 RID: 3427
		private BottleRevealAnimationConfig _bottleRevealAnimationConfig;

		// Token: 0x04000D64 RID: 3428
		private Tween _scaleTween;

		// Token: 0x04000D65 RID: 3429
		private BottleByHeight _bottleByHeight;
	}
}
