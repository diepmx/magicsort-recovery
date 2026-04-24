using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004EA RID: 1258
	public class CatLobbyView : MonoBehaviour
	{
		// Token: 0x06002481 RID: 9345 RVA: 0x0000C4F7 File Offset: 0x0000A6F7
		private void Update()
		{
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x0000C4F9 File Offset: 0x0000A6F9
		private void PlayNextAnimation()
		{
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0000C4FB File Offset: 0x0000A6FB
		public void AnimEvent()
		{
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0000C4FD File Offset: 0x0000A6FD
		private void OnDestroy()
		{
		}

		// Token: 0x04001392 RID: 5010
		[SerializeField]
		private Animator _animator;

		// Token: 0x04001393 RID: 5011
		[SerializeField]
		private Transform _broomTransform;

		// Token: 0x04001394 RID: 5012
		[SerializeField]
		private CatLobbyAnimationConfig _config;

		// Token: 0x04001395 RID: 5013
		private float _timeSinceLastAction;

		// Token: 0x04001396 RID: 5014
		private int _currentAnimationIndex;

		// Token: 0x04001397 RID: 5015
		private static readonly int CheckAroundTrigger;

		// Token: 0x04001398 RID: 5016
		private static readonly int BroomHitTrigger;

		// Token: 0x04001399 RID: 5017
		private Sequence _broomSequence;
	}
}
