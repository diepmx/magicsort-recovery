using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x0200034C RID: 844
	public class PillowView : MonoBehaviour
	{
		// Token: 0x060011BB RID: 4539 RVA: 0x00006779 File Offset: 0x00004979
		public Tween PlayEnterAnimation(BottleItem bottleComponent, int bottleRowCount, int highestBottleCountInOneRow)
		{
			return null;
		}

		// Token: 0x040009D3 RID: 2515
		[SerializeField]
		private PillowViewAnimationConfig _pillowViewAnimationConfig;

		// Token: 0x040009D4 RID: 2516
		[SerializeField]
		private MagicBottleAnimationView _magicBottleAnimationView;

		// Token: 0x040009D5 RID: 2517
		[SerializeField]
		private Transform _pillowRotationPivotTransform;

		// Token: 0x040009D6 RID: 2518
		[SerializeField]
		private SpriteRenderer _shadow;

		// Token: 0x040009D7 RID: 2519
		[SerializeField]
		private ParticleSystem _pillowParticle;

		// Token: 0x040009D8 RID: 2520
		[SerializeField]
		private List<ParticleSystem> _allParticles;
	}
}
