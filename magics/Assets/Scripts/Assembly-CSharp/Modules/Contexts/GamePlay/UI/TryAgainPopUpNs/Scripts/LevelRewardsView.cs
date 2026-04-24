using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D1 RID: 721
	public class LevelRewardsView : MonoBehaviour
	{
		// Token: 0x06000D0D RID: 3341 RVA: 0x0000515F File Offset: 0x0000335F
		public void UpdateView()
		{
		}

		// Token: 0x04000615 RID: 1557
		[SerializeField]
		private GameObject _oneReward;

		// Token: 0x04000616 RID: 1558
		[SerializeField]
		private GameObject _twoRewards;

		// Token: 0x04000617 RID: 1559
		[SerializeField]
		private TextMeshPro _soloCoinText;

		// Token: 0x04000618 RID: 1560
		[SerializeField]
		private TextMeshPro _coinWithCauldronText;
	}
}
