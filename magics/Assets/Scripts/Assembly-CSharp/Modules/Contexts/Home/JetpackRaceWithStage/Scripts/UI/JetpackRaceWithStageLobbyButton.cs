using System;
using DG.Tweening;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200099A RID: 2458
	public class JetpackRaceWithStageLobbyButton : MonoBehaviour
	{
		// Token: 0x06005292 RID: 21138 RVA: 0x0001AF75 File Offset: 0x00019175
		private void Awake()
		{
		}

		// Token: 0x06005293 RID: 21139 RVA: 0x0001AF77 File Offset: 0x00019177
		private void OnDestroy()
		{
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x0001AF79 File Offset: 0x00019179
		public void OnEnable()
		{
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x0001AF7B File Offset: 0x0001917B
		private void OnButtonClick()
		{
		}

		// Token: 0x06005296 RID: 21142 RVA: 0x0001AF7D File Offset: 0x0001917D
		private void UpdateState()
		{
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x0001AF7F File Offset: 0x0001917F
		public Tween PlayCollectibleAnimation()
		{
			return null;
		}

		// Token: 0x06005298 RID: 21144 RVA: 0x0001AF82 File Offset: 0x00019182
		public void SetScoreText()
		{
		}

		// Token: 0x04002F6F RID: 12143
		[SerializeField]
		private Button _button;

		// Token: 0x04002F70 RID: 12144
		[SerializeField]
		private JetpackRaceWithStageTimer _timer;

		// Token: 0x04002F71 RID: 12145
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04002F72 RID: 12146
		[SerializeField]
		private GameObject _rankObject;

		// Token: 0x04002F73 RID: 12147
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002F74 RID: 12148
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002F75 RID: 12149
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04002F76 RID: 12150
		private JetpackRaceWithStageService _service;
	}
}
