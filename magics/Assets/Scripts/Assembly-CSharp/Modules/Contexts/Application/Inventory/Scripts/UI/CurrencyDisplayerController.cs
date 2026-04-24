using System;
using DG.Tweening;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB3 RID: 2995
	public class CurrencyDisplayerController : MonoBehaviour, ISecondUpdate
	{
		// Token: 0x06006785 RID: 26501 RVA: 0x00021885 File Offset: 0x0001FA85
		protected virtual void Awake()
		{
		}

		// Token: 0x06006786 RID: 26502 RVA: 0x00021887 File Offset: 0x0001FA87
		public void OnDestroy()
		{
		}

		// Token: 0x06006787 RID: 26503 RVA: 0x00021889 File Offset: 0x0001FA89
		private void PlayAmount(int amount)
		{
		}

		// Token: 0x06006788 RID: 26504 RVA: 0x0002188B File Offset: 0x0001FA8B
		private void SetAmount(int amount)
		{
		}

		// Token: 0x06006789 RID: 26505 RVA: 0x0002188D File Offset: 0x0001FA8D
		private void OnCurrencyDateIsChanged(CurrencyType currencyType, DateTime endDate)
		{
		}

		// Token: 0x0600678A RID: 26506 RVA: 0x0002188F File Offset: 0x0001FA8F
		private void OnCurrencyAmountIsChanged(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x0600678B RID: 26507 RVA: 0x00021891 File Offset: 0x0001FA91
		public void SecondUpdate()
		{
		}

		// Token: 0x0600678C RID: 26508 RVA: 0x00021893 File Offset: 0x0001FA93
		public void UpdateView()
		{
		}

		// Token: 0x0600678D RID: 26509 RVA: 0x00021895 File Offset: 0x0001FA95
		private void SetAmountText(string text)
		{
		}

		// Token: 0x0600678E RID: 26510 RVA: 0x00021897 File Offset: 0x0001FA97
		protected void SetRemainingDurationText(string text)
		{
		}

		// Token: 0x0600678F RID: 26511 RVA: 0x00021899 File Offset: 0x0001FA99
		private void OnEnable()
		{
		}

		// Token: 0x06006790 RID: 26512 RVA: 0x0002189B File Offset: 0x0001FA9B
		private void OnDisable()
		{
		}

		// Token: 0x06006791 RID: 26513 RVA: 0x0002189D File Offset: 0x0001FA9D
		protected virtual void UpdateViews(bool active)
		{
		}

		// Token: 0x06006792 RID: 26514 RVA: 0x0002189F File Offset: 0x0001FA9F
		protected virtual bool HasTime(CurrencyType currencyType)
		{
			return false;
		}

		// Token: 0x06006793 RID: 26515 RVA: 0x000218A2 File Offset: 0x0001FAA2
		public virtual void OnCurrencyArrive()
		{
		}

		// Token: 0x04003C39 RID: 15417
		[SerializeField]
		private TextMeshPro _amountText;

		// Token: 0x04003C3A RID: 15418
		[SerializeField]
		private TextMeshPro _remainingDurationText;

		// Token: 0x04003C3B RID: 15419
		[SerializeField]
		protected CurrencyType _currencyType;

		// Token: 0x04003C3C RID: 15420
		protected InventoryService _inventoryService;

		// Token: 0x04003C3D RID: 15421
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003C3E RID: 15422
		private int _oldAmount;

		// Token: 0x04003C3F RID: 15423
		private Tween _amountChangeTween;

		// Token: 0x04003C40 RID: 15424
		[SerializeField]
		private GameObject _amountImageGameObject;

		// Token: 0x04003C41 RID: 15425
		[SerializeField]
		private GameObject _durationImageGameObject;
	}
}
