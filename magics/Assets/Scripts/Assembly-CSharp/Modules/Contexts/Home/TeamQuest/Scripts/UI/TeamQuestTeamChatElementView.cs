using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.Teams.Scripts.UI.Chat;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005C0 RID: 1472
	public class TeamQuestTeamChatElementView : MonoBehaviour, ITeamChatEventView
	{
		// Token: 0x06002C79 RID: 11385 RVA: 0x0000EBA1 File Offset: 0x0000CDA1
		private void Awake()
		{
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x0000EBA3 File Offset: 0x0000CDA3
		private void OnDestroy()
		{
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x0000EBA5 File Offset: 0x0000CDA5
		public bool IsExpanded()
		{
			return false;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x0000EBA8 File Offset: 0x0000CDA8
		public bool IsViewVisible()
		{
			return false;
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x0000EBAB File Offset: 0x0000CDAB
		public void Initialize(TeamQuestTeamChatElementViewModel viewModel)
		{
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x0000EBAD File Offset: 0x0000CDAD
		public void Dispose()
		{
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x0000EBAF File Offset: 0x0000CDAF
		private void UpdateView(TeamQuestTeamChatElementViewModel viewModel)
		{
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x0000EBB1 File Offset: 0x0000CDB1
		private void OnButtonClick()
		{
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x0000EBB3 File Offset: 0x0000CDB3
		private void OnArrowButtonClick()
		{
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x0000EBB5 File Offset: 0x0000CDB5
		private void SetInitialVisibility()
		{
		}

		// Token: 0x04001897 RID: 6295
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001898 RID: 6296
		[SerializeField]
		private TMP_Text _mapText;

		// Token: 0x04001899 RID: 6297
		[SerializeField]
		private Button _button;

		// Token: 0x0400189A RID: 6298
		[SerializeField]
		private Button _arrowButton;

		// Token: 0x0400189B RID: 6299
		[SerializeField]
		private GameObject _downArrow;

		// Token: 0x0400189C RID: 6300
		[SerializeField]
		private GameObject _upArrow;

		// Token: 0x0400189D RID: 6301
		[SerializeField]
		private TeamQuestPopupAnimationConfig _animationConfig;

		// Token: 0x0400189E RID: 6302
		[SerializeField]
		private GameObject _background;

		// Token: 0x0400189F RID: 6303
		[SerializeField]
		private GameObject _container;

		// Token: 0x040018A0 RID: 6304
		[SerializeField]
		private TeamChatController _chatController;

		// Token: 0x040018A1 RID: 6305
		private TeamQuestService _teamQuestService;

		// Token: 0x040018A2 RID: 6306
		private TeamQuestTeamChatElementViewModel _viewModel;

		// Token: 0x040018A3 RID: 6307
		private bool _expanded;

		// Token: 0x040018A4 RID: 6308
		private bool _isVisible;
	}
}
