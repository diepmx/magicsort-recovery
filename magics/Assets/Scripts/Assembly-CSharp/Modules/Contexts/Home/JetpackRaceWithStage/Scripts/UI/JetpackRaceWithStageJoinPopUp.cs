using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000997 RID: 2455
	public class JetpackRaceWithStageJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600526F RID: 21103 RVA: 0x0001AE98 File Offset: 0x00019098
		private void Awake()
		{
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x0001AE9A File Offset: 0x0001909A
		private void OnDestroy()
		{
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x0001AE9C File Offset: 0x0001909C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x0001AE9E File Offset: 0x0001909E
		public void OnJoinButtonDown()
		{
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x0001AEA0 File Offset: 0x000190A0
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x0001AEA3 File Offset: 0x000190A3
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x0001AEA6 File Offset: 0x000190A6
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002F59 RID: 12121
		private JetpackRaceWithStageService _jetpackRaceWithStageService;

		// Token: 0x04002F5A RID: 12122
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002F5B RID: 12123
		[SerializeField]
		private Button _button;

		// Token: 0x04002F5C RID: 12124
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04002F5D RID: 12125
		[SerializeField]
		private GameObject _joinButtonWithLimitlessLifeView;

		// Token: 0x04002F5E RID: 12126
		[SerializeField]
		private GameObject _joinButtonWithoutLimitlessLifeView;

		// Token: 0x04002F5F RID: 12127
		[SerializeField]
		private List<GameObject> _viewsByStages;

		// Token: 0x04002F60 RID: 12128
		[SerializeField]
		private List<ToolbarButton> _buttons;

		// Token: 0x04002F61 RID: 12129
		[SerializeField]
		private GameObject _closeButtonGameObject;

		// Token: 0x04002F62 RID: 12130
		private bool _isRewardIntroduced;
	}
}
