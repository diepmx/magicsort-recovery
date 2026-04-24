using System;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200086B RID: 2155
	public class MiniGameTridentView : MonoBehaviour
	{
		// Token: 0x060045BB RID: 17851 RVA: 0x00016DAB File Offset: 0x00014FAB
		public void PlayHitAnimation(Vector3 hitPosition, bool isLastHit)
		{
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x00016DAD File Offset: 0x00014FAD
		public void SetAvailable(bool isAvailable)
		{
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x00016DAF File Offset: 0x00014FAF
		public bool IsAvailable()
		{
			return false;
		}

		// Token: 0x040027E4 RID: 10212
		[SerializeField]
		private Transform _viewParent;

		// Token: 0x040027E5 RID: 10213
		[SerializeField]
		private Animator _animator;

		// Token: 0x040027E6 RID: 10214
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x040027E7 RID: 10215
		private static readonly int _hitTrigger;

		// Token: 0x040027E8 RID: 10216
		private static readonly int _lastHitTrigger;

		// Token: 0x040027E9 RID: 10217
		private bool _isAvailable;
	}
}
