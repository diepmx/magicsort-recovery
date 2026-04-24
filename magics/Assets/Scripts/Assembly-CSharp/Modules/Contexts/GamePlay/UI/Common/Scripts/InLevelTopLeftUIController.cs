using System;
using Modules.Contexts.Home.BroomStreak.Scripts;
using Modules.Contexts.Home.BroomStreak.Scripts.UI;
using Modules.Contexts.Home.TowerWinStreak.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000324 RID: 804
	public class InLevelTopLeftUIController : MonoBehaviour
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x00005880 File Offset: 0x00003A80
		private void Awake()
		{
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00005882 File Offset: 0x00003A82
		public void OnDestroy()
		{
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00005884 File Offset: 0x00003A84
		private void UpdateStateOnLevelEntrance(int bottleRowCount)
		{
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00005886 File Offset: 0x00003A86
		private void UpdateState()
		{
		}

		// Token: 0x04000846 RID: 2118
		[SerializeField]
		private InLevelBroomStreakView _inLevelBroomStreakView;

		// Token: 0x04000847 RID: 2119
		[SerializeField]
		private InLevelTowerWinStreakView _inLevelTowerWinStreakView;

		// Token: 0x04000848 RID: 2120
		[SerializeField]
		private GameObject _currencyDisplayerController;

		// Token: 0x04000849 RID: 2121
		[SerializeField]
		private GameObject _currencyDisplayerControllerNewBackground;

		// Token: 0x0400084A RID: 2122
		private GameObject _currentCurrencyDisplayerController;

		// Token: 0x0400084B RID: 2123
		private BroomStreakService _broomStreakService;

		// Token: 0x0400084C RID: 2124
		private TowerWinStreakService _towerWinStreakService;
	}
}
