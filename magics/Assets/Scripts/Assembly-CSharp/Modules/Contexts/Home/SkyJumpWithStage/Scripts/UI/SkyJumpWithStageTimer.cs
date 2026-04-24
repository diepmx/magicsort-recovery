using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200069C RID: 1692
	public class SkyJumpWithStageTimer : MonoBehaviour
	{
		// Token: 0x060033D2 RID: 13266 RVA: 0x000112D0 File Offset: 0x0000F4D0
		private void Awake()
		{
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x000112D2 File Offset: 0x0000F4D2
		public void UpdateTimerView()
		{
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000112D4 File Offset: 0x0000F4D4
		private void OnEnable()
		{
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x000112D6 File Offset: 0x0000F4D6
		private void OnDisable()
		{
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x000112D8 File Offset: 0x0000F4D8
		public void OnDestroy()
		{
		}

		// Token: 0x04001D3E RID: 7486
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001D3F RID: 7487
		private SkyJumpWithStageService _service;
	}
}
