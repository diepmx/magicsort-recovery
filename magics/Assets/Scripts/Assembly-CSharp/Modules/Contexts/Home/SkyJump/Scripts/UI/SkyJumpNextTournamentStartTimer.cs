using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006CB RID: 1739
	public class SkyJumpNextTournamentStartTimer : MonoBehaviour
	{
		// Token: 0x0600366C RID: 13932 RVA: 0x00012273 File Offset: 0x00010473
		private void Awake()
		{
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x00012275 File Offset: 0x00010475
		public void UpdateTimerView()
		{
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x00012277 File Offset: 0x00010477
		private void OnEnable()
		{
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x00012279 File Offset: 0x00010479
		private void OnDisable()
		{
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0001227B File Offset: 0x0001047B
		public void OnDestroy()
		{
		}

		// Token: 0x04001E85 RID: 7813
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001E86 RID: 7814
		private SkyJumpService _service;
	}
}
