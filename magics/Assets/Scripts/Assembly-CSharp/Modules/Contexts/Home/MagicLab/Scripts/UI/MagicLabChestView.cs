using System;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200092E RID: 2350
	public class MagicLabChestView : MonoBehaviour
	{
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004E54 RID: 20052 RVA: 0x0001991D File Offset: 0x00017B1D
		public ChestView ChestView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004E55 RID: 20053 RVA: 0x00019920 File Offset: 0x00017B20
		public void Initialize(RewardModel rewardModel, MagicLabStageViewModel magicLabStageViewModel)
		{
		}

		// Token: 0x06004E56 RID: 20054 RVA: 0x00019922 File Offset: 0x00017B22
		public void SetButtonScale(float scale)
		{
		}

		// Token: 0x06004E57 RID: 20055 RVA: 0x00019924 File Offset: 0x00017B24
		public Tween PlayButtonScale()
		{
			return null;
		}

		// Token: 0x06004E58 RID: 20056 RVA: 0x00019927 File Offset: 0x00017B27
		public void PlayButtonFx()
		{
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x00019929 File Offset: 0x00017B29
		public void Dispose()
		{
		}

		// Token: 0x06004E5A RID: 20058 RVA: 0x0001992B File Offset: 0x00017B2B
		private void ClaimChest()
		{
		}

		// Token: 0x04002D08 RID: 11528
		[SerializeField]
		private ChestView _chestView;

		// Token: 0x04002D09 RID: 11529
		[SerializeField]
		private GameObject _claimedTickGameObject;

		// Token: 0x04002D0A RID: 11530
		[SerializeField]
		private Button _claimButton;

		// Token: 0x04002D0B RID: 11531
		[SerializeField]
		private MagicLabController _magicLabController;

		// Token: 0x04002D0C RID: 11532
		[SerializeField]
		private ParticleSystem _claimFx;

		// Token: 0x04002D0D RID: 11533
		private int _stageId;
	}
}
