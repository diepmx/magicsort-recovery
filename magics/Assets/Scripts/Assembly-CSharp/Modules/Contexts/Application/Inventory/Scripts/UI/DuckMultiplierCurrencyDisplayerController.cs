using System;
using Modules.Contexts.Home.DuckFestival.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BBB RID: 3003
	public class DuckMultiplierCurrencyDisplayerController : CurrencyDisplayerController
	{
		// Token: 0x060067EA RID: 26602 RVA: 0x00021A2A File Offset: 0x0001FC2A
		protected override void Awake()
		{
		}

		// Token: 0x060067EB RID: 26603 RVA: 0x00021A2C File Offset: 0x0001FC2C
		protected override void UpdateViews(bool active)
		{
		}

		// Token: 0x060067EC RID: 26604 RVA: 0x00021A2E File Offset: 0x0001FC2E
		private void UpdateTimeText()
		{
		}

		// Token: 0x060067ED RID: 26605 RVA: 0x00021A30 File Offset: 0x0001FC30
		private void OnStateChange()
		{
		}

		// Token: 0x060067EE RID: 26606 RVA: 0x00021A32 File Offset: 0x0001FC32
		private void PlayAppearAnimation()
		{
		}

		// Token: 0x060067EF RID: 26607 RVA: 0x00021A34 File Offset: 0x0001FC34
		private void PlayDisappearAnimation()
		{
		}

		// Token: 0x060067F0 RID: 26608 RVA: 0x00021A36 File Offset: 0x0001FC36
		public void TryPlayAnimation()
		{
		}

		// Token: 0x060067F1 RID: 26609 RVA: 0x00021A38 File Offset: 0x0001FC38
		private bool HasLevelWin()
		{
			return false;
		}

		// Token: 0x060067F2 RID: 26610 RVA: 0x0002AC3C File Offset: 0x00028E3C
		private DateTimeOffset GetClampedEventMultiplierEndDate(DateTime multiplierEndDate)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060067F3 RID: 26611 RVA: 0x00021A3B File Offset: 0x0001FC3B
		protected override bool HasTime(CurrencyType currencyType)
		{
			return false;
		}

		// Token: 0x04003C78 RID: 15480
		[SerializeField]
		private GameObject _multiplierContainer;

		// Token: 0x04003C79 RID: 15481
		[SerializeField]
		private DuckFestivalLobbyMultiplierAnimation _multiplierAnimation;

		// Token: 0x04003C7A RID: 15482
		private bool _lastState;

		// Token: 0x04003C7B RID: 15483
		private DuckFestivalService _service;
	}
}
