using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B32 RID: 2866
	public class DailyPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060062E1 RID: 25313 RVA: 0x000203A3 File Offset: 0x0001E5A3
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060062E2 RID: 25314 RVA: 0x000203A5 File Offset: 0x0001E5A5
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060062E3 RID: 25315 RVA: 0x000203A8 File Offset: 0x0001E5A8
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060062E4 RID: 25316 RVA: 0x000203AB File Offset: 0x0001E5AB
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060062E5 RID: 25317 RVA: 0x000203AE File Offset: 0x0001E5AE
		public void ShowIntroduce()
		{
		}

		// Token: 0x060062E6 RID: 25318 RVA: 0x000203B0 File Offset: 0x0001E5B0
		public Tween PlayClaimDay(DateTime dateTime)
		{
			return null;
		}

		// Token: 0x060062E7 RID: 25319 RVA: 0x000203B3 File Offset: 0x0001E5B3
		public void SetDailyViewModel(DailyViewModel viewModel)
		{
		}

		// Token: 0x060062E8 RID: 25320 RVA: 0x000203B5 File Offset: 0x0001E5B5
		public void SetUnclaimedViewAtDate(DateTime dateTime)
		{
		}

		// Token: 0x04003917 RID: 14615
		[SerializeField]
		private DailyController _dailyController;
	}
}
