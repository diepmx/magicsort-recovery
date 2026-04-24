using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000847 RID: 2119
	public class MiniGameLobbyButton : MonoBehaviour
	{
		// Token: 0x06004466 RID: 17510 RVA: 0x00016844 File Offset: 0x00014A44
		private void Awake()
		{
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x00016846 File Offset: 0x00014A46
		private void OnDestroy()
		{
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x00016848 File Offset: 0x00014A48
		private void OnEnable()
		{
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x0001684A File Offset: 0x00014A4A
		private void OnButtonClick()
		{
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x0001684C File Offset: 0x00014A4C
		public void UpdateState()
		{
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x0001684E File Offset: 0x00014A4E
		public Tween PlayCollectibleAndProgressAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x00016851 File Offset: 0x00014A51
		[Button]
		private Tween PlayCollectedKeyCountTextAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x040026FE RID: 9982
		[SerializeField]
		private Button _button;

		// Token: 0x040026FF RID: 9983
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002700 RID: 9984
		[SerializeField]
		private LobbyIconCollectibleAnimation[] _collectibleAnimations;

		// Token: 0x04002701 RID: 9985
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002702 RID: 9986
		[SerializeField]
		private TextMeshPro _collectedKeyCountText;

		// Token: 0x04002703 RID: 9987
		[SerializeField]
		private Transform _collectedKeyCountParent;

		// Token: 0x04002704 RID: 9988
		[SerializeField]
		private Transform _alertViewParent;

		// Token: 0x04002705 RID: 9989
		[SerializeField]
		private MiniGameLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04002706 RID: 9990
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04002707 RID: 9991
		private MiniGameService _service;
	}
}
