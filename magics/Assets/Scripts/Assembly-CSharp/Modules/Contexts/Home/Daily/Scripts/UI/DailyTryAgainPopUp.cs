using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B3B RID: 2875
	public class DailyTryAgainPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06006365 RID: 25445 RVA: 0x000205B1 File Offset: 0x0001E7B1
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x000205B3 File Offset: 0x0001E7B3
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x000205B6 File Offset: 0x0001E7B6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006368 RID: 25448 RVA: 0x000205B9 File Offset: 0x0001E7B9
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003946 RID: 14662
		[SerializeField]
		private Transform _tryAgainContainer;

		// Token: 0x04003947 RID: 14663
		[SerializeField]
		private TextMeshPro _coinAmountText;

		// Token: 0x04003948 RID: 14664
		[SerializeField]
		private TextMeshPro _dateText;

		// Token: 0x04003949 RID: 14665
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400394A RID: 14666
		private Tween _tween;
	}
}
