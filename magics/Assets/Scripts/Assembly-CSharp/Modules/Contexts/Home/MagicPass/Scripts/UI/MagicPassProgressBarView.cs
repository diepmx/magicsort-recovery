using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000904 RID: 2308
	public class MagicPassProgressBarView : MonoBehaviour
	{
		// Token: 0x06004C84 RID: 19588 RVA: 0x00018FD4 File Offset: 0x000171D4
		public void Initialize(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004C85 RID: 19589 RVA: 0x00018FD6 File Offset: 0x000171D6
		public Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x06004C86 RID: 19590 RVA: 0x00018FD9 File Offset: 0x000171D9
		public Tween PlayInitialProgressAnimation()
		{
			return null;
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x00018FDC File Offset: 0x000171DC
		private Tween UpdateFillAmount(float progressRatio, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06004C88 RID: 19592 RVA: 0x00018FDF File Offset: 0x000171DF
		private Tween UpdateProgressText(int startValue, int endValue, int maxValue, float duration)
		{
			return null;
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x00018FE2 File Offset: 0x000171E2
		private void OnButtonClicked()
		{
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x00018FE4 File Offset: 0x000171E4
		public void Dispose()
		{
		}

		// Token: 0x04002BF8 RID: 11256
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x04002BF9 RID: 11257
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x04002BFA RID: 11258
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x04002BFB RID: 11259
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x04002BFC RID: 11260
		[SerializeField]
		private TextMeshPro _stepText;

		// Token: 0x04002BFD RID: 11261
		[SerializeField]
		private Transform _stepIconsParent;

		// Token: 0x04002BFE RID: 11262
		[SerializeField]
		private Transform _stepIcon;

		// Token: 0x04002BFF RID: 11263
		[SerializeField]
		private Transform _coinIcon;

		// Token: 0x04002C00 RID: 11264
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x04002C01 RID: 11265
		[SerializeField]
		private Button _button;

		// Token: 0x04002C02 RID: 11266
		[SerializeField]
		private MagicPassAnimationConfig _animationConfig;

		// Token: 0x04002C03 RID: 11267
		[SerializeField]
		private ParticleSystem _stepCompleteParticle;

		// Token: 0x04002C04 RID: 11268
		[SerializeField]
		private Transform _starIconTransform;

		// Token: 0x04002C05 RID: 11269
		[SerializeField]
		private ParticleSystem _lockHitParticle;

		// Token: 0x04002C06 RID: 11270
		[SerializeField]
		private Transform _lockHitTransform;

		// Token: 0x04002C07 RID: 11271
		[SerializeField]
		private Transform _vaultHitTransform;

		// Token: 0x04002C08 RID: 11272
		[SerializeField]
		private ParticleSystem _vaultHitParticle;

		// Token: 0x04002C09 RID: 11273
		[SerializeField]
		private TextMeshPro _completedText;

		// Token: 0x04002C0A RID: 11274
		private MagicPassViewModel _viewModel;

		// Token: 0x04002C0B RID: 11275
		private Sequence _progressSequence;

		// Token: 0x04002C0C RID: 11276
		private float _fullDistance;
	}
}
