using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000572 RID: 1394
	public class TeamChangePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A10 RID: 10768 RVA: 0x0000E1B1 File Offset: 0x0000C3B1
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0000E1B3 File Offset: 0x0000C3B3
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x0000E1B6 File Offset: 0x0000C3B6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x0000E1B9 File Offset: 0x0000C3B9
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		private void UpdateView()
		{
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0000E1BE File Offset: 0x0000C3BE
		private void Awake()
		{
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		private void OnDestroy()
		{
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0000E1C2 File Offset: 0x0000C3C2
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x0000E1C4 File Offset: 0x0000C3C4
		private void OnChangeButtonSelected()
		{
		}

		// Token: 0x040016BE RID: 5822
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040016BF RID: 5823
		[SerializeField]
		private Button _changeButton;

		// Token: 0x040016C0 RID: 5824
		[SerializeField]
		private TMP_Text _curTeamText;

		// Token: 0x040016C1 RID: 5825
		[SerializeField]
		private TMP_Text _newTeamText;

		// Token: 0x040016C2 RID: 5826
		[SerializeField]
		private SpriteRenderer _curTeamBadge;

		// Token: 0x040016C3 RID: 5827
		[SerializeField]
		private SpriteRenderer _newTeamBadge;

		// Token: 0x040016C4 RID: 5828
		[SerializeField]
		private GameObject _warningContainer;

		// Token: 0x040016C5 RID: 5829
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x040016C6 RID: 5830
		[SerializeField]
		private float _defaultHeight;

		// Token: 0x040016C7 RID: 5831
		[SerializeField]
		private float _heightWithWarning;

		// Token: 0x040016C8 RID: 5832
		[SerializeField]
		private TeamPopupHeightAdjuster _heightAdjuster;

		// Token: 0x040016C9 RID: 5833
		private TeamChangePopupArguments _arguments;
	}
}
