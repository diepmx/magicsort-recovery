using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.Social;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A09 RID: 2569
	public class FriendsInvitePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060056AB RID: 22187 RVA: 0x0001C61F File Offset: 0x0001A81F
		private void Awake()
		{
		}

		// Token: 0x060056AC RID: 22188 RVA: 0x0001C621 File Offset: 0x0001A821
		private void OnDestroy()
		{
		}

		// Token: 0x060056AD RID: 22189 RVA: 0x0001C623 File Offset: 0x0001A823
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060056AE RID: 22190 RVA: 0x0001C625 File Offset: 0x0001A825
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060056AF RID: 22191 RVA: 0x0001C628 File Offset: 0x0001A828
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x0001C62B File Offset: 0x0001A82B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060056B1 RID: 22193 RVA: 0x0001C62E File Offset: 0x0001A82E
		private void OnInviteButtonSelected()
		{
		}

		// Token: 0x060056B2 RID: 22194 RVA: 0x0001C630 File Offset: 0x0001A830
		private void OnInfoButtonSelected()
		{
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x0001C632 File Offset: 0x0001A832
		[Button]
		private void UpdateView()
		{
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x0001C634 File Offset: 0x0001A834
		private void InitializeRewardPositions()
		{
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x0001C636 File Offset: 0x0001A836
		private void InitializePlusSigns()
		{
		}

		// Token: 0x060056B6 RID: 22198 RVA: 0x0001C638 File Offset: 0x0001A838
		private void ReturnViews()
		{
		}

		// Token: 0x040031A0 RID: 12704
		[SerializeField]
		private Button _inviteButton;

		// Token: 0x040031A1 RID: 12705
		[SerializeField]
		private Button _infoButton;

		// Token: 0x040031A2 RID: 12706
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040031A3 RID: 12707
		[SerializeField]
		private GameObject _rewardsContainer;

		// Token: 0x040031A4 RID: 12708
		[SerializeField]
		private List<GameObject> _plusPool;

		// Token: 0x040031A5 RID: 12709
		[SerializeField]
		private Transform _rewardParent;

		// Token: 0x040031A6 RID: 12710
		[SerializeField]
		private float _rewardContainerWidth;

		// Token: 0x040031A7 RID: 12711
		[SerializeField]
		private float _perRewardWidth;

		// Token: 0x040031A8 RID: 12712
		[SerializeField]
		private float _spacingBetweenRewards;

		// Token: 0x040031A9 RID: 12713
		[SerializeField]
		private TMP_Text _inviteFriendText;

		// Token: 0x040031AA RID: 12714
		private ReferralService _referralService;

		// Token: 0x040031AB RID: 12715
		private List<CurrencyView> _currencyViews;
	}
}
