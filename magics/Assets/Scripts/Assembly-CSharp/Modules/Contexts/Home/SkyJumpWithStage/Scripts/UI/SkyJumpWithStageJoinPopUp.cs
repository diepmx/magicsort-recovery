using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200068E RID: 1678
	public class SkyJumpWithStageJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600336B RID: 13163 RVA: 0x00011164 File Offset: 0x0000F364
		private void Awake()
		{
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x00011166 File Offset: 0x0000F366
		private void OnDestroy()
		{
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x00011168 File Offset: 0x0000F368
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x0001116A File Offset: 0x0000F36A
		private void OnJoinJoinButtonDown()
		{
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x0001116C File Offset: 0x0000F36C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x0001116F File Offset: 0x0000F36F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x00011172 File Offset: 0x0000F372
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001CE8 RID: 7400
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001CE9 RID: 7401
		[SerializeField]
		private Button _joinButton;

		// Token: 0x04001CEA RID: 7402
		[SerializeField]
		private GameObject _joinableUIContainer;

		// Token: 0x04001CEB RID: 7403
		[SerializeField]
		private GameObject _notJoinableUIContainer;

		// Token: 0x04001CEC RID: 7404
		[SerializeField]
		private Transform[] _stageArtParents;

		// Token: 0x04001CED RID: 7405
		[SerializeField]
		private TextMeshPro[] _stageArtRewardTexts;

		// Token: 0x04001CEE RID: 7406
		[SerializeField]
		private Transform[] _stageCurrentBackgrounds;

		// Token: 0x04001CEF RID: 7407
		[SerializeField]
		private Transform[] _stageChecksTransforms;

		// Token: 0x04001CF0 RID: 7408
		[SerializeField]
		private Transform[] _stageChestsTransforms;

		// Token: 0x04001CF1 RID: 7409
		[SerializeField]
		private TextMeshPro[] _stageIndexTexts;

		// Token: 0x04001CF2 RID: 7410
		[SerializeField]
		private TextMeshPro _levelInfoText;

		// Token: 0x04001CF3 RID: 7411
		private SkyJumpWithStageService _SkyJumpWithStageService;

		// Token: 0x04001CF4 RID: 7412
		private SkyJumpWithStageJoinPopUpArguments _popUpArguments;

		// Token: 0x04001CF5 RID: 7413
		private const string beat_levels_text_localization_term = "SkyJumpWithStageJoinPopupInfo";

		// Token: 0x04001CF6 RID: 7414
		private const string stage_text_localization_term = "SkyJumpWithStageJoinPopupStage";
	}
}
