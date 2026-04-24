using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x0200034A RID: 842
	public class MagicBottleAnimationView : MonoBehaviour
	{
		// Token: 0x060011AA RID: 4522 RVA: 0x00006738 File Offset: 0x00004938
		private void Awake()
		{
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0000673A File Offset: 0x0000493A
		public Tween PlayEnterAnimation()
		{
			return null;
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0000673D File Offset: 0x0000493D
		public Tween PlayJumpToInLevelPositionAnimation(Vector3 bottleTargetPosition, BottleItem bottleComponent, int bottleRowCount)
		{
			return null;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x00006740 File Offset: 0x00004940
		private Tween SampleZRotation()
		{
			return null;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00006743 File Offset: 0x00004943
		private Sequence PlayScaleXY()
		{
			return null;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00006746 File Offset: 0x00004946
		private Tween PlayShine()
		{
			return null;
		}

		// Token: 0x040009C2 RID: 2498
		[SerializeField]
		private MagicBottleAnimationConfig _magicBottleAnimationConfig;

		// Token: 0x040009C3 RID: 2499
		[SerializeField]
		private SpriteRenderer _magicBottleBackgroundSpriteRenderer;

		// Token: 0x040009C4 RID: 2500
		[SerializeField]
		private SpriteRenderer _magicBottleBackgroundSpriteRenderer2;

		// Token: 0x040009C5 RID: 2501
		[SerializeField]
		private SpriteRenderer _magicBottleFrontSpriteRenderer;

		// Token: 0x040009C6 RID: 2502
		[SerializeField]
		private List<ParticleSystem> _particleSystems;

		// Token: 0x040009C7 RID: 2503
		[SerializeField]
		private ParticleSystem _sitParticle;

		// Token: 0x040009C8 RID: 2504
		[SerializeField]
		private SpriteRenderer _silhouetteSpriteRenderer;

		// Token: 0x040009C9 RID: 2505
		[SerializeField]
		private SpriteRenderer _rotationGlowSpriteRenderer;

		// Token: 0x040009CA RID: 2506
		[SerializeField]
		private ParticleSystem _magicBottleTrailParticle;

		// Token: 0x040009CB RID: 2507
		private Color _magicBottleBackgroundSpriteRenderer2InitialColor;

		// Token: 0x040009CC RID: 2508
		private Color _silhouetteInitialColor;

		// Token: 0x040009CD RID: 2509
		private Color _rotationGlowInitialColor;

		// Token: 0x040009CE RID: 2510
		private static readonly int ShinePosition;

		// Token: 0x040009CF RID: 2511
		private Vector3 _initialLocalPosition;
	}
}
