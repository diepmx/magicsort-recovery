using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B2E RID: 2862
	public class DailyDateView : MonoBehaviour
	{
		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x060062BE RID: 25278 RVA: 0x0002033D File Offset: 0x0001E53D
		// (set) Token: 0x060062BF RID: 25279 RVA: 0x00020345 File Offset: 0x0001E545
		public DailyDateModel DailyDateModel { get; private set; }

		// Token: 0x060062C0 RID: 25280 RVA: 0x0002034E File Offset: 0x0001E54E
		private void Awake()
		{
		}

		// Token: 0x060062C1 RID: 25281 RVA: 0x00020350 File Offset: 0x0001E550
		private void OnDailyDateButtonClicked()
		{
		}

		// Token: 0x060062C2 RID: 25282 RVA: 0x00020352 File Offset: 0x0001E552
		public void SetDailyDateModel(DailyDateModel dailyDateModel)
		{
		}

		// Token: 0x060062C3 RID: 25283 RVA: 0x00020354 File Offset: 0x0001E554
		public void SetAnimationConfig(DailyAnimationConfig animationConfig)
		{
		}

		// Token: 0x060062C4 RID: 25284 RVA: 0x00020356 File Offset: 0x0001E556
		public void SetDailyDateView(DailyDateModel dailyDateModel)
		{
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x00020358 File Offset: 0x0001E558
		public void SetSelectedView()
		{
		}

		// Token: 0x060062C6 RID: 25286 RVA: 0x0002035A File Offset: 0x0001E55A
		private void SetUpcomingView()
		{
		}

		// Token: 0x060062C7 RID: 25287 RVA: 0x0002035C File Offset: 0x0001E55C
		public void SetUnclaimedView()
		{
		}

		// Token: 0x060062C8 RID: 25288 RVA: 0x0002035E File Offset: 0x0001E55E
		private void SetClaimedView()
		{
		}

		// Token: 0x060062C9 RID: 25289 RVA: 0x00020360 File Offset: 0x0001E560
		private void SetUnlockedView()
		{
		}

		// Token: 0x060062CA RID: 25290 RVA: 0x00020362 File Offset: 0x0001E562
		private void SetLockedView()
		{
		}

		// Token: 0x060062CB RID: 25291 RVA: 0x00020364 File Offset: 0x0001E564
		private void SetAllTexts(string text)
		{
		}

		// Token: 0x060062CC RID: 25292 RVA: 0x00020366 File Offset: 0x0001E566
		public void ToggleDailyDateView(bool toggle)
		{
		}

		// Token: 0x060062CD RID: 25293 RVA: 0x00020368 File Offset: 0x0001E568
		public void SetBackUnselectedView()
		{
		}

		// Token: 0x060062CE RID: 25294 RVA: 0x0002036A File Offset: 0x0001E56A
		public void SetCalendarController(DailyCalendarController calendarController)
		{
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x0002036C File Offset: 0x0001E56C
		public Sequence PlayDateComplete()
		{
			return null;
		}

		// Token: 0x060062D0 RID: 25296 RVA: 0x0002036F File Offset: 0x0001E56F
		private void DisableTexts()
		{
		}

		// Token: 0x060062D1 RID: 25297 RVA: 0x00020371 File Offset: 0x0001E571
		private void OnDestroy()
		{
		}

		// Token: 0x040038FC RID: 14588
		[SerializeField]
		private Button _dailyDateButton;

		// Token: 0x040038FD RID: 14589
		[SerializeField]
		private SpriteRenderer _dailySpriteBackground;

		// Token: 0x040038FE RID: 14590
		[SerializeField]
		private SpriteRenderer _tickSprite;

		// Token: 0x040038FF RID: 14591
		[SerializeField]
		private TextMeshPro _dailyDateUpcomingText;

		// Token: 0x04003900 RID: 14592
		[SerializeField]
		private TextMeshPro _dailyDateDefaultText;

		// Token: 0x04003901 RID: 14593
		[SerializeField]
		private TextMeshPro _dailyDateActiveText;

		// Token: 0x04003903 RID: 14595
		private DailyCalendarController _calendarController;

		// Token: 0x04003904 RID: 14596
		private DailyAnimationConfig _animationConfig;
	}
}
