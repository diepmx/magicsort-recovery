using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC7 RID: 3015
	public class IAPPriceView : MonoBehaviour
	{
		// Token: 0x06006850 RID: 26704 RVA: 0x00021C2F File Offset: 0x0001FE2F
		private void Awake()
		{
		}

		// Token: 0x06006851 RID: 26705 RVA: 0x00021C31 File Offset: 0x0001FE31
		private void OnDestroy()
		{
		}

		// Token: 0x06006852 RID: 26706 RVA: 0x00021C33 File Offset: 0x0001FE33
		public void Show(IAPConfigModel iapConfigModel)
		{
		}

		// Token: 0x06006853 RID: 26707 RVA: 0x00021C35 File Offset: 0x0001FE35
		public void Hide()
		{
		}

		// Token: 0x06006854 RID: 26708 RVA: 0x00021C37 File Offset: 0x0001FE37
		private void FetchAndSetIAPModel()
		{
		}

		// Token: 0x06006855 RID: 26709 RVA: 0x00021C39 File Offset: 0x0001FE39
		private bool TryFetchPrice(out string priceString)
		{
			priceString = null;
			return false;
		}

		// Token: 0x04003CB5 RID: 15541
		[SerializeField]
		private TextMeshPro _priceText;

		// Token: 0x04003CB6 RID: 15542
		[SerializeField]
		private TextMeshPro _priceTextShadow;

		// Token: 0x04003CB7 RID: 15543
		private IAPConfigModel _iapConfigModel;
	}
}
