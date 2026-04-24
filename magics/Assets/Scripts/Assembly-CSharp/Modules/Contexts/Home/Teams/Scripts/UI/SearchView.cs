using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200056F RID: 1391
	public class SearchView : MonoBehaviour
	{
		// Token: 0x060029FC RID: 10748 RVA: 0x0000E174 File Offset: 0x0000C374
		public void Show()
		{
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x0000E176 File Offset: 0x0000C376
		public void Hide()
		{
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x0000E178 File Offset: 0x0000C378
		public void Initialize()
		{
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x0000E17A File Offset: 0x0000C37A
		public void Dispose()
		{
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x0000E17C File Offset: 0x0000C37C
		private void OnNameInputFieldSelected()
		{
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x0000E17E File Offset: 0x0000C37E
		private void OnSearchButtonSelected()
		{
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x0000E180 File Offset: 0x0000C380
		private void OnClearInputButtonSelected()
		{
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x0000E182 File Offset: 0x0000C382
		private void OnSuggestionsButtonSelected()
		{
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x0000E184 File Offset: 0x0000C384
		private void OnSearchInputChanged(string value)
		{
		}

		// Token: 0x040016A8 RID: 5800
		[SerializeField]
		private TMP_InputField _searchInputField;

		// Token: 0x040016A9 RID: 5801
		[SerializeField]
		private Button _searchInputFieldButton;

		// Token: 0x040016AA RID: 5802
		[SerializeField]
		private TMP_Text _searchPlaceHolder;

		// Token: 0x040016AB RID: 5803
		[SerializeField]
		private Button _searchButton;

		// Token: 0x040016AC RID: 5804
		[SerializeField]
		private Button _clearInputButton;

		// Token: 0x040016AD RID: 5805
		[SerializeField]
		private Button _showSuggestionsButton;

		// Token: 0x040016AE RID: 5806
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040016AF RID: 5807
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040016B0 RID: 5808
		[SerializeField]
		private TeamsSummaryViewAdapter _summaryViewAdapter;

		// Token: 0x040016B1 RID: 5809
		[SerializeField]
		private GameObject _joinTitleContainer;

		// Token: 0x040016B2 RID: 5810
		[SerializeField]
		private GameObject _showSuggestionContainer;

		// Token: 0x040016B3 RID: 5811
		private TeamsService _teamsService;
	}
}
