using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200092F RID: 2351
	public class MagicLabController : MonoBehaviour
	{
		// Token: 0x06004E5C RID: 20060 RVA: 0x00019935 File Offset: 0x00017B35
		public void Initialize(MagicLabViewModel magicLabViewModel)
		{
		}

		// Token: 0x06004E5D RID: 20061 RVA: 0x00019937 File Offset: 0x00017B37
		public void TryPlayTasksAndStageCompleteAnimationOfLastSeenStage(MagicLabViewModel magicLabViewModel)
		{
		}

		// Token: 0x06004E5E RID: 20062 RVA: 0x00019939 File Offset: 0x00017B39
		private Sequence OpenStageWithAnimation(int currentStageId)
		{
			return null;
		}

		// Token: 0x06004E5F RID: 20063 RVA: 0x0001993C File Offset: 0x00017B3C
		public Sequence PlayStageCompleteAnimation(MagicLabViewModel magicLabViewModel)
		{
			return null;
		}

		// Token: 0x06004E60 RID: 20064 RVA: 0x0001993F File Offset: 0x00017B3F
		public void Dispose()
		{
		}

		// Token: 0x06004E61 RID: 20065 RVA: 0x00019941 File Offset: 0x00017B41
		public void OpenStage(int stageId)
		{
		}

		// Token: 0x06004E62 RID: 20066 RVA: 0x00019943 File Offset: 0x00017B43
		public void ClaimChest(int stageId)
		{
		}

		// Token: 0x04002D0E RID: 11534
		[SerializeField]
		private MagicLabPopUpConfig _magicLabPopUpConfig;

		// Token: 0x04002D0F RID: 11535
		[SerializeField]
		private MagicLabTimer _magicLabTimer;

		// Token: 0x04002D10 RID: 11536
		[SerializeField]
		private MagicLabCauldronView _magicLabCauldronView;

		// Token: 0x04002D11 RID: 11537
		[SerializeField]
		private List<MagicLabStageView> _magicLabStageView;

		// Token: 0x04002D12 RID: 11538
		[SerializeField]
		private List<MagicLabChestView> _chestViews;

		// Token: 0x04002D13 RID: 11539
		[SerializeField]
		private MagicLabChestProgressbar _magicLabChestProgressbar;

		// Token: 0x04002D14 RID: 11540
		private int _lastSeenStageId;

		// Token: 0x04002D15 RID: 11541
		private int _currentStageId;

		// Token: 0x04002D16 RID: 11542
		private RewardService _rewardService;

		// Token: 0x04002D17 RID: 11543
		private MagicLabService _magicLabService;
	}
}
