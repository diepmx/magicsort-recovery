using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050C RID: 1292
	public class TowerWinStreakAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x06002638 RID: 9784 RVA: 0x0000CE77 File Offset: 0x0000B077
		public override void Initialize()
		{
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x0000CE79 File Offset: 0x0000B079
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x0000CE7C File Offset: 0x0000B07C
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x0000CE7F File Offset: 0x0000B07F
		private void SetStickerRankText()
		{
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0000CE81 File Offset: 0x0000B081
		public override void Hide()
		{
		}

		// Token: 0x04001476 RID: 5238
		[SerializeField]
		private TowerWinStreakAreYouSureAnimation _towerWinStreakAreYouSureAnimation;

		// Token: 0x04001477 RID: 5239
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x04001478 RID: 5240
		private TowerWinStreakService _towerWinStreakService;
	}
}
