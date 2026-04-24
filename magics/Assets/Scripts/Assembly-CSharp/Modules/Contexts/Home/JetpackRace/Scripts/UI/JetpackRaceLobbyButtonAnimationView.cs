using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009CA RID: 2506
	public class JetpackRaceLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x060054CB RID: 21707 RVA: 0x0001BBB4 File Offset: 0x00019DB4
		private void Awake()
		{
		}

		// Token: 0x060054CC RID: 21708 RVA: 0x0001BBB6 File Offset: 0x00019DB6
		private void OnEnable()
		{
		}

		// Token: 0x060054CD RID: 21709 RVA: 0x0001BBB8 File Offset: 0x00019DB8
		private void Update()
		{
		}

		// Token: 0x060054CE RID: 21710 RVA: 0x0001BBBA File Offset: 0x00019DBA
		private void PlayAnimation()
		{
		}

		// Token: 0x060054CF RID: 21711 RVA: 0x0001BBBC File Offset: 0x00019DBC
		public void RiseStartEvent()
		{
		}

		// Token: 0x060054D0 RID: 21712 RVA: 0x0001BBBE File Offset: 0x00019DBE
		public void DuringFallingEvent()
		{
		}

		// Token: 0x060054D1 RID: 21713 RVA: 0x0001BBC0 File Offset: 0x00019DC0
		public void PlaySmokeParticleEvent()
		{
		}

		// Token: 0x040030A3 RID: 12451
		[SerializeField]
		private Animation _animator;

		// Token: 0x040030A4 RID: 12452
		[SerializeField]
		private float _animationTypeInterval;

		// Token: 0x040030A5 RID: 12453
		[SerializeField]
		private List<ParticleSystem> _particleSystems;

		// Token: 0x040030A6 RID: 12454
		[SerializeField]
		private ParticleSystem _smokeParticle;

		// Token: 0x040030A7 RID: 12455
		[SerializeField]
		private Transform _rocketTransform;

		// Token: 0x040030A8 RID: 12456
		private float _timeSinceLastAction;

		// Token: 0x040030A9 RID: 12457
		private Vector3 _rocketInitialPosition;
	}
}
