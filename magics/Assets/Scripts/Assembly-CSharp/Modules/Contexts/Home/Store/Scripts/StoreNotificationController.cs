using System;
using Modules.Contexts.Home.DailyReward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200062F RID: 1583
	public class StoreNotificationController : MonoBehaviour
	{
		// Token: 0x06002FA6 RID: 12198 RVA: 0x0000FC0F File Offset: 0x0000DE0F
		private void Awake()
		{
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x0000FC11 File Offset: 0x0000DE11
		private void OnDestroy()
		{
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x0000FC13 File Offset: 0x0000DE13
		private void UpdateVisual()
		{
		}

		// Token: 0x04001ADE RID: 6878
		[SerializeField]
		private GameObject _notificationContainer;

		// Token: 0x04001ADF RID: 6879
		private DailyRewardService _dailyRewardService;
	}
}
