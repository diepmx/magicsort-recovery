using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x020004FF RID: 1279
	public class InLevelTowerWinStreakView : MonoBehaviour
	{
		// Token: 0x060025A8 RID: 9640 RVA: 0x0000CC0B File Offset: 0x0000AE0B
		public void Show()
		{
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x0000CC0D File Offset: 0x0000AE0D
		public void Hide()
		{
		}

		// Token: 0x04001421 RID: 5153
		[SerializeField]
		private TextMeshPro _streakText;

		// Token: 0x04001422 RID: 5154
		private TowerWinStreakService _service;
	}
}
