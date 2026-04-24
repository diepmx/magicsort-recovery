using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000693 RID: 1683
	public class SkyJumpWithStageNextTournamentEndTimer : MonoBehaviour
	{
		// Token: 0x0600338C RID: 13196 RVA: 0x000111FC File Offset: 0x0000F3FC
		private void Awake()
		{
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x000111FE File Offset: 0x0000F3FE
		public void UpdateTimerView()
		{
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x00011200 File Offset: 0x0000F400
		private void OnEnable()
		{
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x00011202 File Offset: 0x0000F402
		private void OnDisable()
		{
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x00011204 File Offset: 0x0000F404
		public void OnDestroy()
		{
		}

		// Token: 0x04001D0B RID: 7435
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001D0C RID: 7436
		private SkyJumpWithStageService _service;
	}
}
