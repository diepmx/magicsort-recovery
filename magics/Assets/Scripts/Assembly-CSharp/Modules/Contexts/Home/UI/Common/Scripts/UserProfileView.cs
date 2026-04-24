using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.Profile.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Profile.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x0200070A RID: 1802
	public class UserProfileView : MonoBehaviour
	{
		// Token: 0x060038CB RID: 14539 RVA: 0x00012D43 File Offset: 0x00010F43
		public void Initialize(bool isMe, string userId, bool isClickable = true)
		{
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x00012D45 File Offset: 0x00010F45
		public void Dispose()
		{
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x00012D47 File Offset: 0x00010F47
		private void OnProfileInfoUpdated()
		{
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x00012D49 File Offset: 0x00010F49
		private void OnUserTeamDataUpdated()
		{
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x00012D4B File Offset: 0x00010F4B
		private void UpdateView()
		{
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x00012D4D File Offset: 0x00010F4D
		public void SetProfileImage(string avatarId)
		{
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x00012D4F File Offset: 0x00010F4F
		public void SetUserName(string userName)
		{
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x00012D51 File Offset: 0x00010F51
		public void SetTokenImage(string token)
		{
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x00012D53 File Offset: 0x00010F53
		public void SetTeamName(string userTeamName)
		{
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x00012D55 File Offset: 0x00010F55
		public void SetFrameView(string frameId)
		{
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00012D57 File Offset: 0x00010F57
		public void SetNameStyleView(string nameStyleId, string userName)
		{
		}

		// Token: 0x04002040 RID: 8256
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002041 RID: 8257
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x04002042 RID: 8258
		[SerializeField]
		private TextMeshPro _teamText;

		// Token: 0x04002043 RID: 8259
		[SerializeField]
		private SpriteRenderer _tokenSpriteRenderer;

		// Token: 0x04002044 RID: 8260
		[SerializeField]
		private float _nameTextTokenActiveWidth;

		// Token: 0x04002045 RID: 8261
		[SerializeField]
		private float _nameTextTokenDefaultWidth;

		// Token: 0x04002046 RID: 8262
		[SerializeField]
		private float _nameTextYPositionInTeam;

		// Token: 0x04002047 RID: 8263
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x04002048 RID: 8264
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x04002049 RID: 8265
		[SerializeField]
		private ShowUserProfileButton _showUserProfileButton;

		// Token: 0x0400204A RID: 8266
		private bool _isMe;

		// Token: 0x0400204B RID: 8267
		private string _publicId;

		// Token: 0x0400204C RID: 8268
		private IPlayerService _playerService;

		// Token: 0x0400204D RID: 8269
		private TeamsService _teamsService;

		// Token: 0x0400204E RID: 8270
		private ProfileSpriteService _profileSpriteService;

		// Token: 0x0400204F RID: 8271
		private bool _initialized;
	}
}
