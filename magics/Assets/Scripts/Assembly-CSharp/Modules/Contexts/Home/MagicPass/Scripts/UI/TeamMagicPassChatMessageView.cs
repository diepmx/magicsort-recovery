using System;
using EasyButtons;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000917 RID: 2327
	public class TeamMagicPassChatMessageView : TeamMessageView
	{
		// Token: 0x06004D6C RID: 19820 RVA: 0x0001947B File Offset: 0x0001767B
		public override void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x06004D6D RID: 19821 RVA: 0x0001947D File Offset: 0x0001767D
		[Button]
		private void CenterNameText(string userName)
		{
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x0001947F File Offset: 0x0001767F
		private void Awake()
		{
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x00019481 File Offset: 0x00017681
		private void OnDestroy()
		{
		}

		// Token: 0x06004D70 RID: 19824 RVA: 0x00019483 File Offset: 0x00017683
		private void OnClaimButtonSelected()
		{
		}

		// Token: 0x06004D71 RID: 19825 RVA: 0x00019485 File Offset: 0x00017685
		[Button]
		private void ShowClaimAnimation()
		{
		}

		// Token: 0x04002C96 RID: 11414
		[SerializeField]
		private Button _claimButton;

		// Token: 0x04002C97 RID: 11415
		[SerializeField]
		private Transform _claimedButtonParent;

		// Token: 0x04002C98 RID: 11416
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x04002C99 RID: 11417
		[SerializeField]
		private TextMeshPro _coinAmountText;

		// Token: 0x04002C9A RID: 11418
		[SerializeField]
		private bool _centerNameText;

		// Token: 0x04002C9B RID: 11419
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x04002C9C RID: 11420
		[SerializeField]
		private float _sizeOfSuffix;

		// Token: 0x04002C9D RID: 11421
		[SerializeField]
		private float _containerSize;

		// Token: 0x04002C9E RID: 11422
		private MagicPassService _magicPassService;

		// Token: 0x04002C9F RID: 11423
		private TeamChatService _teamChatService;

		// Token: 0x04002CA0 RID: 11424
		private TeamsChatMessageViewModel _viewModel;
	}
}
