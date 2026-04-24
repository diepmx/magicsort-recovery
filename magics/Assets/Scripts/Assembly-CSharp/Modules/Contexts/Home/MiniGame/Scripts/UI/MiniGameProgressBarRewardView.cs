using System;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000851 RID: 2129
	public class MiniGameProgressBarRewardView : MonoBehaviour
	{
		// Token: 0x060044BF RID: 17599 RVA: 0x00016A21 File Offset: 0x00014C21
		public void Initialize(MiniGameStageViewModel viewModel)
		{
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x00016A23 File Offset: 0x00014C23
		private void InitializeReward()
		{
		}

		// Token: 0x060044C1 RID: 17601 RVA: 0x00016A25 File Offset: 0x00014C25
		public Tween PlayClaimAnimation()
		{
			return null;
		}

		// Token: 0x060044C2 RID: 17602 RVA: 0x00029E14 File Offset: 0x00028014
		public Vector3 GetProgressBarStagePosition()
		{
			return default(Vector3);
		}

		// Token: 0x060044C3 RID: 17603 RVA: 0x00016A28 File Offset: 0x00014C28
		public void Dispose()
		{
		}

		// Token: 0x0400273F RID: 10047
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04002740 RID: 10048
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x04002741 RID: 10049
		[SerializeField]
		private ParticleSystem _stageMoveEndParticle;

		// Token: 0x04002742 RID: 10050
		[SerializeField]
		private Transform _rewardParent;

		// Token: 0x04002743 RID: 10051
		[SerializeField]
		private Transform _claimedView;

		// Token: 0x04002744 RID: 10052
		[SerializeField]
		private Vector3 _progressBarStagePosition;

		// Token: 0x04002745 RID: 10053
		private MiniGameStageViewModel _viewModel;

		// Token: 0x04002746 RID: 10054
		private CurrencyView _currencyView;

		// Token: 0x04002747 RID: 10055
		private ChestView _chestView;
	}
}
