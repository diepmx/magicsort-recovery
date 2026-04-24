using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050A RID: 1290
	public class TowerWinStreakAreYouSureAnimation : MonoBehaviour
	{
		// Token: 0x0600261D RID: 9757 RVA: 0x0000CDB3 File Offset: 0x0000AFB3
		private void Awake()
		{
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x0000CDB5 File Offset: 0x0000AFB5
		public void PlayAreYouSureAnim()
		{
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x0000CDB7 File Offset: 0x0000AFB7
		public void Hide()
		{
		}

		// Token: 0x04001464 RID: 5220
		[SerializeField]
		private TowerCatView _catView;

		// Token: 0x04001465 RID: 5221
		[SerializeField]
		private TowerWinStreakAreYouSureAnimationConfig _config;

		// Token: 0x04001466 RID: 5222
		[SerializeField]
		private Transform _broomTransform;

		// Token: 0x04001467 RID: 5223
		[SerializeField]
		private ParticleSystem _smokeParticle;

		// Token: 0x04001468 RID: 5224
		private Sequence _areYouSureSequence;

		// Token: 0x04001469 RID: 5225
		private Vector3 _initialCatPosition;

		// Token: 0x0400146A RID: 5226
		private Vector3 _initialBroomPosition;

		// Token: 0x0400146B RID: 5227
		private Vector3 _initialBroomRotation;
	}
}
