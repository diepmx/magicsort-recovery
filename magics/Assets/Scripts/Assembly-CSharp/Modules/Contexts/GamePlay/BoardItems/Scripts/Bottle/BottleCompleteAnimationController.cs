using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F4 RID: 1012
	public class BottleCompleteAnimationController : MonoBehaviour
	{
		// Token: 0x060017DA RID: 6106 RVA: 0x000084DF File Offset: 0x000066DF
		public Sequence PlayStopperAnimation(int bottleHeight, bool hasAnimationBlockingBlocker)
		{
			return null;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000084E2 File Offset: 0x000066E2
		public void PlayWinParticles(int bottleHeight, ColorAndColorId winParticleColor)
		{
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x000084E4 File Offset: 0x000066E4
		public Sequence PlayDefaultCompleteAnimation(int bottleHeight)
		{
			return null;
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x000084E7 File Offset: 0x000066E7
		public Sequence PlayVariantCompleteAnimation(int bottleHeight, bool hasAnimationBlockingBlocker)
		{
			return null;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000084EA File Offset: 0x000066EA
		private float GetStopperDelay(int bottleHeight)
		{
			return 0f;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000084F1 File Offset: 0x000066F1
		private Sequence CreateTwitchSequence()
		{
			return null;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000084F4 File Offset: 0x000066F4
		private Tween CreateInitialRiseTween(float startY)
		{
			return null;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000084F7 File Offset: 0x000066F7
		private Sequence CreateMoveAndScaleSequence(float startY, bool hasAnimationBlockingBlocker)
		{
			return null;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000084FA File Offset: 0x000066FA
		private void PlayBottleEndFeedback()
		{
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000084FC File Offset: 0x000066FC
		private void ResetRotation()
		{
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x000084FE File Offset: 0x000066FE
		private Sequence CreateStopperCallbackSequence(bool useNewParticles)
		{
			return null;
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x00008501 File Offset: 0x00006701
		public void SetStopperGlowRenderer(SpriteRenderer stopperGlowRenderer)
		{
		}

		// Token: 0x04000CE6 RID: 3302
		[SerializeField]
		private BottleCompleteAnimationController.WinParticleByHeight[] _winParticleByHeight;

		// Token: 0x04000CE7 RID: 3303
		[SerializeField]
		private WinParticle _winParticle;

		// Token: 0x04000CE8 RID: 3304
		[SerializeField]
		private BottleFillAnimationConfig _bottleFillAnimationConfig;

		// Token: 0x04000CE9 RID: 3305
		[SerializeField]
		private BottleStopperView _bottleStopperView;

		// Token: 0x04000CEA RID: 3306
		[SerializeField]
		private Transform _root;

		// Token: 0x04000CEB RID: 3307
		private SpriteRenderer _stopperGlowRenderer;

		// Token: 0x02000E48 RID: 3656
		[Serializable]
		public struct WinParticleByHeight
		{
			// Token: 0x040044E4 RID: 17636
			public int Height;

			// Token: 0x040044E5 RID: 17637
			public WinParticle WinParticle;
		}
	}
}
