using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000808 RID: 2056
	public class EndlessPortalStepCard : BasicView
	{
		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x00015BF2 File Offset: 0x00013DF2
		// (set) Token: 0x060041FB RID: 16891 RVA: 0x00015BFA File Offset: 0x00013DFA
		public override int Id { get; set; }

		// Token: 0x060041FC RID: 16892 RVA: 0x00015C03 File Offset: 0x00013E03
		public override void Initialize()
		{
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x00015C05 File Offset: 0x00013E05
		public override void Recycle()
		{
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x00015C07 File Offset: 0x00013E07
		public void SetStepModel(EndlessPortalRewardStepModel model, bool isUnlocked)
		{
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x00015C09 File Offset: 0x00013E09
		public Sequence UnlockButtonAndPlayLockFallAnimation()
		{
			return null;
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x00015C0C File Offset: 0x00013E0C
		public Sequence PlayRewardRevealAnimations(List<RewardModel> rewardModels)
		{
			return null;
		}

		// Token: 0x0400259E RID: 9630
		[SerializeField]
		private EndlessPortalStepCardRewardContainer _rewardContainer;

		// Token: 0x0400259F RID: 9631
		[SerializeField]
		private EndlessPortalStepCardLockAnimationView _lockAnimationView;

		// Token: 0x040025A0 RID: 9632
		[SerializeField]
		private EndlessPortalIAPButtonController _iapButtonController;

		// Token: 0x040025A1 RID: 9633
		[SerializeField]
		private Transform _iapButtonContainer;

		// Token: 0x040025A2 RID: 9634
		[SerializeField]
		private Transform _tickContainer;

		// Token: 0x040025A3 RID: 9635
		[SerializeField]
		private ParticleSystem _tickParticle;

		// Token: 0x040025A4 RID: 9636
		[SerializeField]
		private EndlessPortalAnimationConfig _animationConfig;
	}
}
