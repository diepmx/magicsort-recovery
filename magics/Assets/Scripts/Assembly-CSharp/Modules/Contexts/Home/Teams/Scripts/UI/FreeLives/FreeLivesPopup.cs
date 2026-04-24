using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.RefillPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI.FreeLives
{
	// Token: 0x02000591 RID: 1425
	public class FreeLivesPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x0000E501 File Offset: 0x0000C701
		private int _livesCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x0000E504 File Offset: 0x0000C704
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x0000E506 File Offset: 0x0000C706
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x0000E509 File Offset: 0x0000C709
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x0000E50C File Offset: 0x0000C70C
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x0000E50F File Offset: 0x0000C70F
		private void Awake()
		{
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x0000E511 File Offset: 0x0000C711
		private void OnDestroy()
		{
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x0000E513 File Offset: 0x0000C713
		private void OnRequestButtonSelected()
		{
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x0000E515 File Offset: 0x0000C715
		private void UpdateView()
		{
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x0000E517 File Offset: 0x0000C717
		private void OnLifeClaimed(string messageId, string userId)
		{
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0000E519 File Offset: 0x0000C719
		private void CloseButtonSelected()
		{
		}

		// Token: 0x0400178C RID: 6028
		[SerializeField]
		private LifeRewardedButton _rewardedButton;

		// Token: 0x0400178D RID: 6029
		[SerializeField]
		private LifeRewardedButton _rewardedButtonNoLife;

		// Token: 0x0400178E RID: 6030
		[SerializeField]
		private TMP_Text _totalFreeLivesText;

		// Token: 0x0400178F RID: 6031
		[SerializeField]
		private FreeLiveViewAdapter _viewAdapter;

		// Token: 0x04001790 RID: 6032
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001791 RID: 6033
		[SerializeField]
		private ScrollBar _scrollbar;

		// Token: 0x04001792 RID: 6034
		[SerializeField]
		private GameObject _noLifePanel;

		// Token: 0x04001793 RID: 6035
		[SerializeField]
		private GameObject _livesPanel;

		// Token: 0x04001794 RID: 6036
		[SerializeField]
		private Button _requestButton;

		// Token: 0x04001795 RID: 6037
		[SerializeField]
		private GameObject _requestButtonContainer;

		// Token: 0x04001796 RID: 6038
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x04001797 RID: 6039
		private List<FreeLiveViewModel> _freeLives;

		// Token: 0x04001798 RID: 6040
		private bool _anyLifeClaimed;

		// Token: 0x04001799 RID: 6041
		private TeamsService _teamsService;
	}
}
