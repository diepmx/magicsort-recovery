using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003B9 RID: 953
	public class BoosterButtonWithBottleSelection : MonoBehaviour
	{
		// Token: 0x0600152A RID: 5418 RVA: 0x00007717 File Offset: 0x00005917
		public void OnEnable()
		{
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x00007719 File Offset: 0x00005919
		public void OnDisable()
		{
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0000771B File Offset: 0x0000591B
		private void UpdateView(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0000771D File Offset: 0x0000591D
		private void UpdateView()
		{
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0000771F File Offset: 0x0000591F
		private void OnSelectSuccess()
		{
		}

		// Token: 0x04000B6B RID: 2923
		[SerializeField]
		private Button _button;

		// Token: 0x04000B6C RID: 2924
		[SerializeField]
		private BoosterPurchaseView _purchaseView;

		// Token: 0x04000B6D RID: 2925
		[SerializeField]
		private BoosterInventoryView _inventoryView;

		// Token: 0x04000B6E RID: 2926
		[SerializeField]
		protected CurrencyType _currencyType;
	}
}
