using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000800 RID: 2048
	public class EndlessPortalController : MonoBehaviour
	{
		// Token: 0x0600417D RID: 16765 RVA: 0x000158CD File Offset: 0x00013ACD
		public void Show()
		{
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x000158CF File Offset: 0x00013ACF
		public void Hide()
		{
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x000158D1 File Offset: 0x00013AD1
		[Button]
		public void PlayAnimation()
		{
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x000158D3 File Offset: 0x00013AD3
		private EndlessPortalStepCard GetView(Vector3 position, EndlessPortalRewardStepModel stepModel, bool isUnlocked = false)
		{
			return null;
		}

		// Token: 0x04002549 RID: 9545
		[SerializeField]
		private EndlessPortalStepFactory _endlessPortalStepFactory;

		// Token: 0x0400254A RID: 9546
		[SerializeField]
		private EndlessPortalPositionContainer _endlessPortalPositionContainer;

		// Token: 0x0400254B RID: 9547
		[SerializeField]
		private EndlessPortalAnimationConfig _animationConfig;

		// Token: 0x0400254C RID: 9548
		[SerializeField]
		private RevealAnimationConfig _simpleRewardRevealAnimationConfig;

		// Token: 0x0400254D RID: 9549
		[SerializeField]
		private RevealAnimationConfig _chestRevealAnimationConfig;

		// Token: 0x0400254E RID: 9550
		private List<EndlessPortalStepCard> _endlessPortalStepCards;

		// Token: 0x0400254F RID: 9551
		private const int MaxStep = 6;

		// Token: 0x04002550 RID: 9552
		private Sequence _sequence;

		// Token: 0x04002551 RID: 9553
		private EndlessPortalService _endlessPortalService;
	}
}
