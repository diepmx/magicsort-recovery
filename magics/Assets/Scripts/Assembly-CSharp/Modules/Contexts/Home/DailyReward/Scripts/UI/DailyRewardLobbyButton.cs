using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.DailyReward.Scripts.UI
{
	// Token: 0x02000A59 RID: 2649
	public class DailyRewardLobbyButton : MonoBehaviour
	{
		// Token: 0x06005A03 RID: 23043 RVA: 0x0001D79A File Offset: 0x0001B99A
		private void Awake()
		{
		}

		// Token: 0x06005A04 RID: 23044 RVA: 0x0001D79C File Offset: 0x0001B99C
		private void OnDestroy()
		{
		}

		// Token: 0x06005A05 RID: 23045 RVA: 0x0001D79E File Offset: 0x0001B99E
		private void OnEnable()
		{
		}

		// Token: 0x06005A06 RID: 23046 RVA: 0x0001D7A0 File Offset: 0x0001B9A0
		private void UpdateState()
		{
		}

		// Token: 0x06005A07 RID: 23047 RVA: 0x0001D7A2 File Offset: 0x0001B9A2
		private void OnButtonClick()
		{
		}

		// Token: 0x06005A08 RID: 23048 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
		private void OnTimeIsUp()
		{
		}

		// Token: 0x04003394 RID: 13204
		[SerializeField]
		private Button _button;

		// Token: 0x04003395 RID: 13205
		[SerializeField]
		private GameObject _root;

		// Token: 0x04003396 RID: 13206
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003397 RID: 13207
		private DailyRewardService _service;
	}
}
