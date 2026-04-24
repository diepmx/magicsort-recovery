using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003B8 RID: 952
	public class BoosterButton : MonoBehaviour
	{
		// Token: 0x06001524 RID: 5412 RVA: 0x00007705 File Offset: 0x00005905
		public void OnEnable()
		{
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00007707 File Offset: 0x00005907
		public void OnDisable()
		{
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x00007709 File Offset: 0x00005909
		private void UpdateView(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0000770B File Offset: 0x0000590B
		private void UpdateView()
		{
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0000770D File Offset: 0x0000590D
		private void OnSelectSuccess()
		{
		}

		// Token: 0x04000B67 RID: 2919
		[SerializeField]
		private Button _button;

		// Token: 0x04000B68 RID: 2920
		[SerializeField]
		private BoosterPurchaseView _purchaseView;

		// Token: 0x04000B69 RID: 2921
		[SerializeField]
		private BoosterInventoryView _inventoryView;

		// Token: 0x04000B6A RID: 2922
		[SerializeField]
		private CurrencyType _currencyType;
	}
}
