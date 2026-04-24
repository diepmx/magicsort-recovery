using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000692 RID: 1682
	public class SkyJumpWithStageLobbyButtonTimer : MonoBehaviour
	{
		// Token: 0x06003388 RID: 13192 RVA: 0x000111EE File Offset: 0x0000F3EE
		private void Awake()
		{
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000111F0 File Offset: 0x0000F3F0
		public void UpdateTimerView()
		{
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000111F2 File Offset: 0x0000F3F2
		private void OnEnable()
		{
		}

		// Token: 0x04001D08 RID: 7432
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001D09 RID: 7433
		[SerializeField]
		private TextMeshPro _joinText;

		// Token: 0x04001D0A RID: 7434
		private SkyJumpWithStageService _SkyJumpWithStageService;
	}
}
