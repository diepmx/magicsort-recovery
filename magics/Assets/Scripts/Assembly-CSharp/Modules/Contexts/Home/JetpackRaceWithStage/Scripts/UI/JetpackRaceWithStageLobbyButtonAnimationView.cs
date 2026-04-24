using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200099B RID: 2459
	public class JetpackRaceWithStageLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x0600529A RID: 21146 RVA: 0x0001AF8C File Offset: 0x0001918C
		private void Awake()
		{
		}

		// Token: 0x0600529B RID: 21147 RVA: 0x0001AF8E File Offset: 0x0001918E
		private void OnEnable()
		{
		}

		// Token: 0x0600529C RID: 21148 RVA: 0x0001AF90 File Offset: 0x00019190
		private void Update()
		{
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x0001AF92 File Offset: 0x00019192
		private void PlayAnimation()
		{
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x0001AF94 File Offset: 0x00019194
		public void RiseStartEvent()
		{
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x0001AF96 File Offset: 0x00019196
		public void DuringFallingEvent()
		{
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x0001AF98 File Offset: 0x00019198
		public void PlaySmokeParticleEvent()
		{
		}

		// Token: 0x04002F77 RID: 12151
		[SerializeField]
		private Animation _animator;

		// Token: 0x04002F78 RID: 12152
		[SerializeField]
		private float _animationTypeInterval;

		// Token: 0x04002F79 RID: 12153
		[SerializeField]
		private List<ParticleSystem> _particleSystems;

		// Token: 0x04002F7A RID: 12154
		[SerializeField]
		private ParticleSystem _smokeParticle;

		// Token: 0x04002F7B RID: 12155
		[SerializeField]
		private Transform _rocketTransform;

		// Token: 0x04002F7C RID: 12156
		private float _timeSinceLastAction;

		// Token: 0x04002F7D RID: 12157
		private Vector3 _rocketInitialPosition;
	}
}
