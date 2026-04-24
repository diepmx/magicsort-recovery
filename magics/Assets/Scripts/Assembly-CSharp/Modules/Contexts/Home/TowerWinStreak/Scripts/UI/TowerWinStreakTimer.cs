using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000517 RID: 1303
	public class TowerWinStreakTimer : MonoBehaviour
	{
		// Token: 0x060026F1 RID: 9969 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		public void UpdateTimerView()
		{
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0000D2AE File Offset: 0x0000B4AE
		private void OnEnable()
		{
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		private void OnDisable()
		{
		}

		// Token: 0x040014D4 RID: 5332
		[SerializeField]
		private Timer _timer;
	}
}
