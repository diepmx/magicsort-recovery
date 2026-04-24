using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000515 RID: 1301
	public class TowerWinStreakPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060026E3 RID: 9955 RVA: 0x0000D280 File Offset: 0x0000B480
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x0000D282 File Offset: 0x0000B482
		private void SetFallDownView()
		{
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x0000D284 File Offset: 0x0000B484
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x0000D286 File Offset: 0x0000B486
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x0000D288 File Offset: 0x0000B488
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x0000D28A File Offset: 0x0000B48A
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0000D28D File Offset: 0x0000B48D
		private void SetFirstShowView()
		{
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x0000D28F File Offset: 0x0000B48F
		private void SetInProgressView()
		{
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x0000D291 File Offset: 0x0000B491
		private void SetResultView()
		{
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x0000D293 File Offset: 0x0000B493
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x0000D296 File Offset: 0x0000B496
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x0000D299 File Offset: 0x0000B499
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040014CC RID: 5324
		[SerializeField]
		private TowerView _towerView;

		// Token: 0x040014CD RID: 5325
		[SerializeField]
		private GameObject _continueButton;

		// Token: 0x040014CE RID: 5326
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x040014CF RID: 5327
		[SerializeField]
		private TextMeshPro[] _headerBroomTexts;

		// Token: 0x040014D0 RID: 5328
		[SerializeField]
		private TextMeshPro[] _headerStreakTexts;

		// Token: 0x040014D1 RID: 5329
		private TowerWinStreakService _towerWinStreakService;

		// Token: 0x040014D2 RID: 5330
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
