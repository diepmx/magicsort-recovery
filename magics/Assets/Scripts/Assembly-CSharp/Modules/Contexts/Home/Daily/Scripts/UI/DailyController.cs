using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B2D RID: 2861
	public class DailyController : MonoBehaviour
	{
		// Token: 0x060062B3 RID: 25267 RVA: 0x00020320 File Offset: 0x0001E520
		public void Show()
		{
		}

		// Token: 0x060062B4 RID: 25268 RVA: 0x00020322 File Offset: 0x0001E522
		public void Initialize()
		{
		}

		// Token: 0x060062B5 RID: 25269 RVA: 0x00020324 File Offset: 0x0001E524
		public void Dispose()
		{
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x00020326 File Offset: 0x0001E526
		private void SelectFirstOpenDailyDateView(DailyViewModel viewModel)
		{
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x00020328 File Offset: 0x0001E528
		private void UpdateView()
		{
		}

		// Token: 0x060062B8 RID: 25272 RVA: 0x0002032A File Offset: 0x0001E52A
		private void UpdateViewByDate(DateTime date)
		{
		}

		// Token: 0x060062B9 RID: 25273 RVA: 0x0002032C File Offset: 0x0001E52C
		public void SetDailyViewModel(DailyViewModel viewModel)
		{
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x0002032E File Offset: 0x0001E52E
		public void SetUnclaimedViewAtDate(DateTime dateTime)
		{
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x00020330 File Offset: 0x0001E530
		public Sequence PlayClaimDay(DateTime dateTime)
		{
			return null;
		}

		// Token: 0x060062BC RID: 25276 RVA: 0x00020333 File Offset: 0x0001E533
		public void PlayFirstIntroduceFingerAnimation()
		{
		}

		// Token: 0x040038F2 RID: 14578
		[SerializeField]
		private DailyProgressBarController _progressBarController;

		// Token: 0x040038F3 RID: 14579
		[SerializeField]
		private DailyCalendarController _calendarController;

		// Token: 0x040038F4 RID: 14580
		[SerializeField]
		private GameObject _lockedView;

		// Token: 0x040038F5 RID: 14581
		[SerializeField]
		private GameObject _unlockedView;

		// Token: 0x040038F6 RID: 14582
		[SerializeField]
		private FingerView _fingerView;

		// Token: 0x040038F7 RID: 14583
		[SerializeField]
		public TextMeshPro _lockedText;

		// Token: 0x040038F8 RID: 14584
		[SerializeField]
		private DailyViewExtender _dailyViewExtender;

		// Token: 0x040038F9 RID: 14585
		private DailyViewModel _currentDailyViewModel;

		// Token: 0x040038FA RID: 14586
		private DailyService _dailyService;

		// Token: 0x040038FB RID: 14587
		private Sequence _mainSequence;
	}
}
