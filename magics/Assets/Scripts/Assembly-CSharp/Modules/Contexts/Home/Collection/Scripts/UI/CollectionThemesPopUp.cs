using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9F RID: 2719
	public class CollectionThemesPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005C6D RID: 23661 RVA: 0x0001E1BF File Offset: 0x0001C3BF
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005C6E RID: 23662 RVA: 0x0001E1C1 File Offset: 0x0001C3C1
		private void OnCardClicked(int cardIndex)
		{
		}

		// Token: 0x06005C6F RID: 23663 RVA: 0x0001E1C3 File Offset: 0x0001C3C3
		private void UpdateVisuals()
		{
		}

		// Token: 0x06005C70 RID: 23664 RVA: 0x0001E1C5 File Offset: 0x0001C3C5
		private void UpdatePopupVisuals()
		{
		}

		// Token: 0x06005C71 RID: 23665 RVA: 0x0001E1C7 File Offset: 0x0001C3C7
		private void UpdateProgress()
		{
		}

		// Token: 0x06005C72 RID: 23666 RVA: 0x0001E1C9 File Offset: 0x0001C3C9
		private void UpdateCardVisuals()
		{
		}

		// Token: 0x06005C73 RID: 23667 RVA: 0x0001E1CB File Offset: 0x0001C3CB
		private void UpdatePageText()
		{
		}

		// Token: 0x06005C74 RID: 23668 RVA: 0x0001E1CD File Offset: 0x0001C3CD
		private void OnNextThemeButtonClicked()
		{
		}

		// Token: 0x06005C75 RID: 23669 RVA: 0x0001E1CF File Offset: 0x0001C3CF
		private void OnPreviousThemeButtonClicked()
		{
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x0001E1D1 File Offset: 0x0001C3D1
		private void MarkActiveThemeCardsAsSeen()
		{
		}

		// Token: 0x06005C77 RID: 23671 RVA: 0x0001E1D3 File Offset: 0x0001C3D3
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005C78 RID: 23672 RVA: 0x0001E1D6 File Offset: 0x0001C3D6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x0001E1D9 File Offset: 0x0001C3D9
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400359D RID: 13725
		[SerializeField]
		private CollectionThemeVisualsConfig _visualsConfig;

		// Token: 0x0400359E RID: 13726
		[SerializeField]
		private List<CollectionCardView> _cardViews;

		// Token: 0x0400359F RID: 13727
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x040035A0 RID: 13728
		[SerializeField]
		private SpriteRenderer _titleBackground;

		// Token: 0x040035A1 RID: 13729
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x040035A2 RID: 13730
		[SerializeField]
		private CollectionProgressView _progressView;

		// Token: 0x040035A3 RID: 13731
		[SerializeField]
		private Transform _rewardParent;

		// Token: 0x040035A4 RID: 13732
		[SerializeField]
		private TextMeshPro _activePageText;

		// Token: 0x040035A5 RID: 13733
		[SerializeField]
		private Button _nextThemeButton;

		// Token: 0x040035A6 RID: 13734
		[SerializeField]
		private Button _previousThemeButton;

		// Token: 0x040035A7 RID: 13735
		[SerializeField]
		private CollectionCardSendRequestView _sendRequestView;

		// Token: 0x040035A8 RID: 13736
		[SerializeField]
		private ToolbarButton _cardsToolbarButton;

		// Token: 0x040035A9 RID: 13737
		private CollectionViewModel _viewModel;

		// Token: 0x040035AA RID: 13738
		private List<CollectionThemeData> _allThemesData;

		// Token: 0x040035AB RID: 13739
		private CollectionThemeData _activeThemeData;

		// Token: 0x040035AC RID: 13740
		private int _activeThemeIndex;

		// Token: 0x040035AD RID: 13741
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040035AE RID: 13742
		private const string card_tooltip_localization_term = "CollectionCollectCardsToSet";
	}
}
