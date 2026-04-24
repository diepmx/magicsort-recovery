using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.LobbyButton
{
	// Token: 0x020005C7 RID: 1479
	public class TeamQuestLobbyButton : MonoBehaviour
	{
		// Token: 0x06002CCC RID: 11468 RVA: 0x0000EE21 File Offset: 0x0000D021
		private void Awake()
		{
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x0000EE23 File Offset: 0x0000D023
		private void OnDestroy()
		{
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x0000EE25 File Offset: 0x0000D025
		public void OnEnable()
		{
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x0000EE27 File Offset: 0x0000D027
		private void OnButtonClick()
		{
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x0000EE29 File Offset: 0x0000D029
		public void UpdateState()
		{
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x0000EE2B File Offset: 0x0000D02B
		public Tween PlayCollectableAndProgressAnimation(int mapCount)
		{
			return null;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x0000EE2E File Offset: 0x0000D02E
		private Tween PlayCollectedMapCountTextAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x0000EE31 File Offset: 0x0000D031
		private void UpdateTimerView()
		{
		}

		// Token: 0x040018D4 RID: 6356
		[SerializeField]
		private Button _button;

		// Token: 0x040018D5 RID: 6357
		[SerializeField]
		private GameObject _root;

		// Token: 0x040018D6 RID: 6358
		[SerializeField]
		private LobbyIconCollectibleAnimation[] _collectibleAnimations;

		// Token: 0x040018D7 RID: 6359
		[SerializeField]
		private TeamQuestLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x040018D8 RID: 6360
		[SerializeField]
		private TextMeshPro _collectedMapCountText;

		// Token: 0x040018D9 RID: 6361
		[SerializeField]
		private TextMeshPro _lobbyButtonAlertText;

		// Token: 0x040018DA RID: 6362
		[SerializeField]
		private GameObject _lobbyButtonAlertGO;

		// Token: 0x040018DB RID: 6363
		[SerializeField]
		private Timer _timer;

		// Token: 0x040018DC RID: 6364
		[SerializeField]
		private TextMeshPro _joinText;

		// Token: 0x040018DD RID: 6365
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x040018DE RID: 6366
		private TeamQuestService _service;
	}
}
