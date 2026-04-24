using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AEF RID: 2799
	public class BroomStreakCatLobbyView : MonoBehaviour
	{
		// Token: 0x06005FBD RID: 24509 RVA: 0x0001F3CF File Offset: 0x0001D5CF
		private void Update()
		{
		}

		// Token: 0x06005FBE RID: 24510 RVA: 0x0001F3D1 File Offset: 0x0001D5D1
		private void PlayNextAnimation()
		{
		}

		// Token: 0x06005FBF RID: 24511 RVA: 0x0001F3D3 File Offset: 0x0001D5D3
		public void AnimEvent()
		{
		}

		// Token: 0x06005FC0 RID: 24512 RVA: 0x0001F3D5 File Offset: 0x0001D5D5
		private void OnDestroy()
		{
		}

		// Token: 0x04003772 RID: 14194
		[SerializeField]
		private Animator _animator;

		// Token: 0x04003773 RID: 14195
		[SerializeField]
		private Transform _broomTransform;

		// Token: 0x04003774 RID: 14196
		[SerializeField]
		private BroomStreakCatLobbyAnimationConfig _config;

		// Token: 0x04003775 RID: 14197
		private float _timeSinceLastAction;

		// Token: 0x04003776 RID: 14198
		private int _currentAnimationIndex;

		// Token: 0x04003777 RID: 14199
		private static readonly int CheckAroundTrigger;

		// Token: 0x04003778 RID: 14200
		private static readonly int BroomHitTrigger;

		// Token: 0x04003779 RID: 14201
		private Sequence _broomSequence;
	}
}
