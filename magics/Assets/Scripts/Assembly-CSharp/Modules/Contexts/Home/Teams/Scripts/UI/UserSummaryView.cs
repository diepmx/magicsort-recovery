using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200058C RID: 1420
	public class UserSummaryView : BasicView
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x0002949C File Offset: 0x0002769C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x0000E480 File Offset: 0x0000C680
		// (set) Token: 0x06002AD6 RID: 10966 RVA: 0x0000E488 File Offset: 0x0000C688
		public override int Id { get; set; }

		// Token: 0x06002AD7 RID: 10967 RVA: 0x0000E491 File Offset: 0x0000C691
		public override void Initialize()
		{
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x0000E493 File Offset: 0x0000C693
		public void SetModel(TeamMemberViewModel userData, bool showHelps, int rank)
		{
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0000E495 File Offset: 0x0000C695
		public override void Recycle()
		{
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x0000E497 File Offset: 0x0000C697
		private void InitializeHelpItems(bool showHelps)
		{
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x0000E499 File Offset: 0x0000C699
		private void InitializeRank(int rank)
		{
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0000E49B File Offset: 0x0000C69B
		private void SetMemberText(MemberRole memberRole)
		{
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x0000E49D File Offset: 0x0000C69D
		private void SetUserNameTextPos(float yPos)
		{
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0000E49F File Offset: 0x0000C69F
		private void InitializeMemberRoleTextWidth()
		{
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x0000E4A1 File Offset: 0x0000C6A1
		private void Awake()
		{
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x0000E4A3 File Offset: 0x0000C6A3
		private void OnDestroy()
		{
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x0000E4A5 File Offset: 0x0000C6A5
		private void OnSelected()
		{
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x0000E4A7 File Offset: 0x0000C6A7
		public void UpdateRole()
		{
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x0000E4A9 File Offset: 0x0000C6A9
		private void SetTokenImage(TeamMemberViewModel userData)
		{
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x0000E4AB File Offset: 0x0000C6AB
		private void SetFrameView(TeamMemberViewModel viewModel)
		{
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x0000E4AD File Offset: 0x0000C6AD
		private void SetNameText(TeamMemberViewModel viewModel)
		{
		}

		// Token: 0x0400176F RID: 5999
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04001770 RID: 6000
		[SerializeField]
		private TMP_Text _nameText;

		// Token: 0x04001771 RID: 6001
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x04001772 RID: 6002
		[SerializeField]
		private TMP_Text _memberRoleText;

		// Token: 0x04001773 RID: 6003
		[SerializeField]
		private TMP_Text _levelText;

		// Token: 0x04001774 RID: 6004
		[SerializeField]
		private TMP_Text _helpText;

		// Token: 0x04001775 RID: 6005
		[SerializeField]
		private ProfileImageView _profileImage;

		// Token: 0x04001776 RID: 6006
		[SerializeField]
		private GameObject[] _helpItems;

		// Token: 0x04001777 RID: 6007
		[SerializeField]
		private SpriteRenderer _rankBgRenderer;

		// Token: 0x04001778 RID: 6008
		[SerializeField]
		private Sprite[] _rankSprites;

		// Token: 0x04001779 RID: 6009
		[SerializeField]
		private Button _button;

		// Token: 0x0400177A RID: 6010
		[SerializeField]
		private Transform _tooltipRef;

		// Token: 0x0400177B RID: 6011
		[SerializeField]
		private GameObject _adminIndicatorContainer;

		// Token: 0x0400177C RID: 6012
		[SerializeField]
		private RectTransform _userNameRect;

		// Token: 0x0400177D RID: 6013
		[SerializeField]
		private float _memberUserNameYPos;

		// Token: 0x0400177E RID: 6014
		[SerializeField]
		private float _leaderUserNameYPos;

		// Token: 0x0400177F RID: 6015
		[SerializeField]
		private SpriteRenderer _tokenImage;

		// Token: 0x04001780 RID: 6016
		[SerializeField]
		private float _nameDefaultWidth;

		// Token: 0x04001781 RID: 6017
		[SerializeField]
		private float _nameTokenWidth;

		// Token: 0x04001782 RID: 6018
		[SerializeField]
		private float _memberUserNameXPos;

		// Token: 0x04001783 RID: 6019
		[SerializeField]
		private float _memberUserNameTokenXPos;

		// Token: 0x04001784 RID: 6020
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x04001785 RID: 6021
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x04001787 RID: 6023
		private TeamMemberViewModel _userData;
	}
}
