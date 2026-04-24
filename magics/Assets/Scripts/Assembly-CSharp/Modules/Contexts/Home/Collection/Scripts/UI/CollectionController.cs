using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A94 RID: 2708
	public class CollectionController : MonoBehaviour
	{
		// Token: 0x06005C00 RID: 23552 RVA: 0x0001E02E File Offset: 0x0001C22E
		public void Initialize()
		{
		}

		// Token: 0x06005C01 RID: 23553 RVA: 0x0001E030 File Offset: 0x0001C230
		public void Dispose()
		{
		}

		// Token: 0x06005C02 RID: 23554 RVA: 0x0001E032 File Offset: 0x0001C232
		private void UpdateView()
		{
		}

		// Token: 0x06005C03 RID: 23555 RVA: 0x0001E034 File Offset: 0x0001C234
		private void InitializeName()
		{
		}

		// Token: 0x06005C04 RID: 23556 RVA: 0x0001E036 File Offset: 0x0001C236
		private void InitializeThemes()
		{
		}

		// Token: 0x06005C05 RID: 23557 RVA: 0x0001E038 File Offset: 0x0001C238
		private void UpdateScrollbar()
		{
		}

		// Token: 0x06005C06 RID: 23558 RVA: 0x0001E03A File Offset: 0x0001C23A
		private void InitializeRewards()
		{
		}

		// Token: 0x06005C07 RID: 23559 RVA: 0x0001E03C File Offset: 0x0001C23C
		private void InitializeProgress()
		{
		}

		// Token: 0x06005C08 RID: 23560 RVA: 0x0001E03E File Offset: 0x0001C23E
		private void SetComingSoonViewActive(bool isActive)
		{
		}

		// Token: 0x06005C09 RID: 23561 RVA: 0x0001E040 File Offset: 0x0001C240
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x06005C0A RID: 23562 RVA: 0x0001E042 File Offset: 0x0001C242
		private void OnBonusChestClicked()
		{
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x0001E044 File Offset: 0x0001C244
		private void OnInfoButtonClicked()
		{
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x0001E046 File Offset: 0x0001C246
		private void OnTokenClicked()
		{
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x0001E048 File Offset: 0x0001C248
		private void UpdateTimerView(DateTime endDate)
		{
		}

		// Token: 0x06005C0E RID: 23566 RVA: 0x0001E04A File Offset: 0x0001C24A
		public void Show()
		{
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x0001E04C File Offset: 0x0001C24C
		public void Hide()
		{
		}

		// Token: 0x04003540 RID: 13632
		[SerializeField]
		private Transform _mainContainer;

		// Token: 0x04003541 RID: 13633
		[SerializeField]
		private Transform _comingSoonContainer;

		// Token: 0x04003542 RID: 13634
		[SerializeField]
		private CollectionThemeVisualsConfig _visualsConfig;

		// Token: 0x04003543 RID: 13635
		[SerializeField]
		private ProfileSpriteConfig _profileSpriteConfig;

		// Token: 0x04003544 RID: 13636
		[SerializeField]
		private CollectionThemeView[] _themeViews;

		// Token: 0x04003545 RID: 13637
		[SerializeField]
		private CollectionProgressView _progressView;

		// Token: 0x04003546 RID: 13638
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04003547 RID: 13639
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04003548 RID: 13640
		[SerializeField]
		private CollectionThemeScrollViewAdapter _scrollViewAdapter;

		// Token: 0x04003549 RID: 13641
		[SerializeField]
		private CollectionThemeScrollContainerView _scrollContainerView;

		// Token: 0x0400354A RID: 13642
		[SerializeField]
		private TextMeshPro _collectionNameText;

		// Token: 0x0400354B RID: 13643
		[SerializeField]
		private TextMeshPro _collectionCoinRewardsText;

		// Token: 0x0400354C RID: 13644
		[SerializeField]
		private TextMeshPro _collectionBoosterRewardsText;

		// Token: 0x0400354D RID: 13645
		[SerializeField]
		private SpriteRenderer _collectionTokenRenderer;

		// Token: 0x0400354E RID: 13646
		[SerializeField]
		private Button _bonusChestButton;

		// Token: 0x0400354F RID: 13647
		[SerializeField]
		private Button _infoButton;

		// Token: 0x04003550 RID: 13648
		[SerializeField]
		private Button _tokenButton;

		// Token: 0x04003551 RID: 13649
		[SerializeField]
		private ToolbarButton _chestToolbarButton;

		// Token: 0x04003552 RID: 13650
		[SerializeField]
		private ToolbarButton _cardsToolbarButton;

		// Token: 0x04003553 RID: 13651
		[SerializeField]
		private TextMeshPro _comingSoonText;

		// Token: 0x04003554 RID: 13652
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003555 RID: 13653
		private CollectionService _service;

		// Token: 0x04003556 RID: 13654
		private CollectionViewModel _viewModel;

		// Token: 0x04003557 RID: 13655
		private const string update_localization_term = "CollectionUpdate";

		// Token: 0x04003558 RID: 13656
		private const string coming_soon_localization_term = "CollectionNewComingSoon";

		// Token: 0x04003559 RID: 13657
		private const string unlock_localization_term = "CollectionUnlock";

		// Token: 0x0400355A RID: 13658
		private const string cards_tooltip_text = "CollectionCollectCardsToComplete";
	}
}
