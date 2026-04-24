using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B29 RID: 2857
	public class DailyCalendarController : MonoBehaviour
	{
		// Token: 0x0600629E RID: 25246 RVA: 0x000202E2 File Offset: 0x0001E4E2
		public void Initialize()
		{
		}

		// Token: 0x0600629F RID: 25247 RVA: 0x000202E4 File Offset: 0x0001E4E4
		public void Dispose()
		{
		}

		// Token: 0x060062A0 RID: 25248 RVA: 0x000202E6 File Offset: 0x0001E4E6
		public void SetPlayButtonDate(DateTime dateTime)
		{
		}

		// Token: 0x060062A1 RID: 25249 RVA: 0x000202E8 File Offset: 0x0001E4E8
		public void SetDailyPlayButtonViewForState(DailyPlayButtonState state)
		{
		}

		// Token: 0x060062A2 RID: 25250 RVA: 0x000202EA File Offset: 0x0001E4EA
		public void SetDailyPlayButtonView(DailyDateModel dateModel)
		{
		}

		// Token: 0x060062A3 RID: 25251 RVA: 0x000202EC File Offset: 0x0001E4EC
		public void SelectFirstOpenDailyDateView(DailyViewModel viewModel)
		{
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x000202EE File Offset: 0x0001E4EE
		public void SetCurrentSelectedDailyDate(DailyDateView dailyDateView)
		{
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x000202F0 File Offset: 0x0001E4F0
		public void SetDailyDateViews(DailyViewModel viewModels)
		{
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x000202F2 File Offset: 0x0001E4F2
		private void ResetAllDailyDateViews()
		{
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x000202F4 File Offset: 0x0001E4F4
		public DailyDateView GetDailyDateView(int day)
		{
			return null;
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x000202F7 File Offset: 0x0001E4F7
		public void SetMonthText(DateTime dateTime)
		{
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x000202F9 File Offset: 0x0001E4F9
		public Sequence PlayIndividualDateClaim(DateTime dateToPlay)
		{
			return null;
		}

		// Token: 0x040038E0 RID: 14560
		[SerializeField]
		private List<DailyDateView> _dailyDateViews;

		// Token: 0x040038E1 RID: 14561
		[SerializeField]
		private DailyAnimationConfig _animationConfig;

		// Token: 0x040038E2 RID: 14562
		[SerializeField]
		private TextMeshPro _monthText;

		// Token: 0x040038E3 RID: 14563
		[SerializeField]
		private DailyPlayButton _dailyPlayButton;

		// Token: 0x040038E4 RID: 14564
		[SerializeField]
		public DailySpriteConfig SpriteConfig;

		// Token: 0x040038E5 RID: 14565
		private DailyDateView _currentDailyDateView;
	}
}
