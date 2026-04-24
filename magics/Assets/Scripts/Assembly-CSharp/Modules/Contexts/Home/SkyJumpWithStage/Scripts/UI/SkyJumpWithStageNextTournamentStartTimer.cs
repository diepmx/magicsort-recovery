using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000694 RID: 1684
	public class SkyJumpWithStageNextTournamentStartTimer : MonoBehaviour
	{
		// Token: 0x06003392 RID: 13202 RVA: 0x0001120E File Offset: 0x0000F40E
		private void Awake()
		{
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x00011210 File Offset: 0x0000F410
		public void UpdateTimerView()
		{
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x00011212 File Offset: 0x0000F412
		private void OnEnable()
		{
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x00011214 File Offset: 0x0000F414
		private void OnDisable()
		{
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x00011216 File Offset: 0x0000F416
		public void OnDestroy()
		{
		}

		// Token: 0x04001D0D RID: 7437
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001D0E RID: 7438
		private SkyJumpWithStageService _service;
	}
}
