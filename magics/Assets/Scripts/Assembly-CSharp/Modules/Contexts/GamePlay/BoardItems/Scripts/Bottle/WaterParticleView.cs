using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x02000403 RID: 1027
	public class WaterParticleView : MonoBehaviour
	{
		// Token: 0x0600190C RID: 6412 RVA: 0x0000896B File Offset: 0x00006B6B
		public void Play(ColorAndColorId colorAndColorId, WaterItem waterItem, int heightToMove)
		{
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0000896D File Offset: 0x00006B6D
		public void DailyPlay(ColorAndColorId colorAndColorId, WaterItem waterItem, int waterHeightToMove)
		{
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0000896F File Offset: 0x00006B6F
		private void ClearTween()
		{
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x00008971 File Offset: 0x00006B71
		public void StopAndClearParticles()
		{
		}

		// Token: 0x04000D70 RID: 3440
		[SerializeField]
		private ParticleSystem _denseParticleSystem;

		// Token: 0x04000D71 RID: 3441
		[SerializeField]
		private List<ParticleSystem> _denseParticleSystems;

		// Token: 0x04000D72 RID: 3442
		[SerializeField]
		private ParticleSystem _bouncyParticlesSystem;

		// Token: 0x04000D73 RID: 3443
		[SerializeField]
		[FormerlySerializedAs("_particleSystems")]
		private List<ParticleSystem> _frontParticleSystems;

		// Token: 0x04000D74 RID: 3444
		[SerializeField]
		private List<ParticleSystem> _backParticleSystem;

		// Token: 0x04000D75 RID: 3445
		[SerializeField]
		private ParticleSystem _ringParticleSystem;

		// Token: 0x04000D76 RID: 3446
		[SerializeField]
		private WaterParticleConfig _waterParticleConfig;

		// Token: 0x04000D77 RID: 3447
		[SerializeField]
		private ParticleSystem _biggerDenseParticleSystem;

		// Token: 0x04000D78 RID: 3448
		[SerializeField]
		private List<ParticleSystem> _biggerDenseParticleSystems;

		// Token: 0x04000D79 RID: 3449
		private Tween _denseAndRingTween;

		// Token: 0x04000D7A RID: 3450
		private Tween _bouncyTween;
	}
}
