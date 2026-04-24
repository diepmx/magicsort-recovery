using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000548 RID: 1352
	public class TeamsAskCardPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060028D7 RID: 10455 RVA: 0x0000DDD0 File Offset: 0x0000BFD0
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x0000DDD2 File Offset: 0x0000BFD2
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x0000DDDB File Offset: 0x0000BFDB
		private void UpdateView()
		{
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x0000DDDD File Offset: 0x0000BFDD
		private void Awake()
		{
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x0000DDDF File Offset: 0x0000BFDF
		private void OnDestroy()
		{
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x0000DDE1 File Offset: 0x0000BFE1
		private void OnRequestButtonSelected()
		{
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x0000DDE3 File Offset: 0x0000BFE3
		private void OnLeftPageButtonClicked()
		{
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x0000DDE5 File Offset: 0x0000BFE5
		private void OnRightPageButtonClicked()
		{
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x0000DDE7 File Offset: 0x0000BFE7
		private void IncreaseSelectedIndex(int delta)
		{
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x0000DDE9 File Offset: 0x0000BFE9
		private void OnInfoButtonClicked()
		{
		}

		// Token: 0x040015BA RID: 5562
		[SerializeField]
		private TeamsAskCardThemeViewAdapter _viewAdapter;

		// Token: 0x040015BB RID: 5563
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040015BC RID: 5564
		[SerializeField]
		private ScrollBar _scrollbar;

		// Token: 0x040015BD RID: 5565
		[SerializeField]
		private TeamsAskCardThemeView _themeView;

		// Token: 0x040015BE RID: 5566
		[SerializeField]
		private Button _leftPageButton;

		// Token: 0x040015BF RID: 5567
		[SerializeField]
		private Button _rightPageButton;

		// Token: 0x040015C0 RID: 5568
		[SerializeField]
		private TMP_Text _pageIndexText;

		// Token: 0x040015C1 RID: 5569
		[SerializeField]
		private Button _askCardButton;

		// Token: 0x040015C2 RID: 5570
		[SerializeField]
		private Button _infoButton;

		// Token: 0x040015C3 RID: 5571
		private List<TeamsAskCardThemeViewModel> _viewModels;

		// Token: 0x040015C4 RID: 5572
		private int _selectedIndex;
	}
}
