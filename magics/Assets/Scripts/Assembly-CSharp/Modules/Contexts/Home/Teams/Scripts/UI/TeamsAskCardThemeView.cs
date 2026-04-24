using System;
using EasyButtons;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000549 RID: 1353
	public class TeamsAskCardThemeView : BasicView
	{
		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x0000DDF3 File Offset: 0x0000BFF3
		// (set) Token: 0x060028E5 RID: 10469 RVA: 0x0000DDFB File Offset: 0x0000BFFB
		public override int Id { get; set; }

		// Token: 0x060028E6 RID: 10470 RVA: 0x0000DE04 File Offset: 0x0000C004
		public override void Initialize()
		{
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x00029334 File Offset: 0x00027534
		public Vector3 GetSizeByCardCount(int cardCount)
		{
			return default(Vector3);
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x0000DE06 File Offset: 0x0000C006
		public override void Recycle()
		{
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x0000DE08 File Offset: 0x0000C008
		public void SetViewModel(TeamsAskCardThemeViewModel viewModel)
		{
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x0000DE0A File Offset: 0x0000C00A
		private void Awake()
		{
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x0000DE0C File Offset: 0x0000C00C
		private void OnDestroy()
		{
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x0000DE0E File Offset: 0x0000C00E
		private void InitializeHeaderBg()
		{
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x0000DE10 File Offset: 0x0000C010
		private void InitializeMissingCards()
		{
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x0000DE12 File Offset: 0x0000C012
		private void SubscribeToCardSelected()
		{
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x0000DE14 File Offset: 0x0000C014
		private void UnsubscribeFromCardSelected()
		{
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x0000DE16 File Offset: 0x0000C016
		private void OnCardSelected(CollectionCardData cardData, TeamsAskCardViewButton selectedButton)
		{
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x0000DE18 File Offset: 0x0000C018
		[Button]
		private void InitialzeViewsEditor()
		{
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x0000DE1A File Offset: 0x0000C01A
		public string GetSelectedCardId()
		{
			return null;
		}

		// Token: 0x040015C5 RID: 5573
		[SerializeField]
		private TMP_Text _themeNameText;

		// Token: 0x040015C6 RID: 5574
		[SerializeField]
		private TMP_Text _cardCountText;

		// Token: 0x040015C7 RID: 5575
		[SerializeField]
		private SpriteRenderer _headerRenderer;

		// Token: 0x040015C8 RID: 5576
		[SerializeField]
		private Transform _cardsHolder;

		// Token: 0x040015C9 RID: 5577
		[SerializeField]
		private CollectionThemeVisualsConfig _collectionThemeVisualsConfig;

		// Token: 0x040015CA RID: 5578
		[SerializeField]
		private CollectionCardViewFactory _cardViewFactory;

		// Token: 0x040015CB RID: 5579
		[SerializeField]
		private TeamsAskCardThemeView.CardPlacementSettings _placementSettings;

		// Token: 0x040015CC RID: 5580
		[SerializeField]
		private CollectionCardView[] _cards;

		// Token: 0x040015CD RID: 5581
		[SerializeField]
		private TeamsAskCardViewButton[] _buttons;

		// Token: 0x040015CE RID: 5582
		private string _selectedCardId;

		// Token: 0x040015CF RID: 5583
		private TeamsAskCardThemeViewModel _viewModel;

		// Token: 0x040015D0 RID: 5584
		private CollectionService _collectionService;

		// Token: 0x02000EEF RID: 3823
		[Serializable]
		private struct CardPlacementSettings
		{
			// Token: 0x04004731 RID: 18225
			public float HeaderHeight;

			// Token: 0x04004732 RID: 18226
			public int MaxCardPerRow;

			// Token: 0x04004733 RID: 18227
			public Vector2 CardSize;

			// Token: 0x04004734 RID: 18228
			public Vector2 Spacing;

			// Token: 0x04004735 RID: 18229
			public float LeftMostPosition;

			// Token: 0x04004736 RID: 18230
			public Vector3 CardScale;
		}
	}
}
