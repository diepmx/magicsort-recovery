using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B30 RID: 2864
	public class DailyPlayButton : MonoBehaviour
	{
		// Token: 0x060062D8 RID: 25304 RVA: 0x0002038B File Offset: 0x0001E58B
		private void Awake()
		{
		}

		// Token: 0x060062D9 RID: 25305 RVA: 0x0002038D File Offset: 0x0001E58D
		public void SetCurrentSelectedDateTime(DateTime dateTime)
		{
		}

		// Token: 0x060062DA RID: 25306 RVA: 0x0002038F File Offset: 0x0001E58F
		private void OnLockedDayPlayButtonClick()
		{
		}

		// Token: 0x060062DB RID: 25307 RVA: 0x00020391 File Offset: 0x0001E591
		private void OnUnlockedDayPlayButtonClick()
		{
		}

		// Token: 0x060062DC RID: 25308 RVA: 0x00020393 File Offset: 0x0001E593
		public void SetClaimedPlayButtonDateText(string text)
		{
		}

		// Token: 0x060062DD RID: 25309 RVA: 0x00020395 File Offset: 0x0001E595
		public void SetUnclaimedPlayButtonDateText(string text)
		{
		}

		// Token: 0x060062DE RID: 25310 RVA: 0x00020397 File Offset: 0x0001E597
		public void SetPlayButtonViewForState(DailyPlayButtonState state)
		{
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x00020399 File Offset: 0x0001E599
		private void OnDestroy()
		{
		}

		// Token: 0x04003906 RID: 14598
		[SerializeField]
		private Button _activePlayButton;

		// Token: 0x04003907 RID: 14599
		[SerializeField]
		private Button _pastDayPlayButton;

		// Token: 0x04003908 RID: 14600
		[SerializeField]
		private GameObject _activeButtonContainer;

		// Token: 0x04003909 RID: 14601
		[SerializeField]
		private GameObject _cooldownButtonContainer;

		// Token: 0x0400390A RID: 14602
		[SerializeField]
		private GameObject _unclaimedButtonContainer;

		// Token: 0x0400390B RID: 14603
		[SerializeField]
		private TextMeshPro _activeButtonText;

		// Token: 0x0400390C RID: 14604
		[SerializeField]
		private TextMeshPro _cooldownButtonText;

		// Token: 0x0400390D RID: 14605
		[SerializeField]
		private TextMeshPro _unclaimedButtonText;

		// Token: 0x0400390E RID: 14606
		[SerializeField]
		private RewardedButton _rewardedButton;

		// Token: 0x0400390F RID: 14607
		[SerializeField]
		private FingerView _fingerView;

		// Token: 0x04003910 RID: 14608
		private DailyService _dailyService;

		// Token: 0x04003911 RID: 14609
		private RemoteTimeService _remoteTimeService;

		// Token: 0x04003912 RID: 14610
		private DateTime _currentSelectedDateTime;
	}
}
