using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C4 RID: 964
	public class ShuffleButton : MonoBehaviour
	{
		// Token: 0x06001584 RID: 5508 RVA: 0x0000784E File Offset: 0x00005A4E
		public void OnEnable()
		{
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00007850 File Offset: 0x00005A50
		public void OnDisable()
		{
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00007852 File Offset: 0x00005A52
		private void UpdateView(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x00007854 File Offset: 0x00005A54
		private void UpdateView()
		{
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00007856 File Offset: 0x00005A56
		private void OnSelectSuccess()
		{
		}

		// Token: 0x04000B9C RID: 2972
		[SerializeField]
		private Button _button;

		// Token: 0x04000B9D RID: 2973
		[SerializeField]
		private BoosterPurchaseView _purchaseView;

		// Token: 0x04000B9E RID: 2974
		[SerializeField]
		private BoosterInventoryView _inventoryView;

		// Token: 0x04000B9F RID: 2975
		[SerializeField]
		protected CurrencyType _currencyType;
	}
}
