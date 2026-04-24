using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x0200094A RID: 2378
	public class MagicBottleLobbyButton : MonoBehaviour
	{
		// Token: 0x06004F82 RID: 20354 RVA: 0x00019F39 File Offset: 0x00018139
		private void Awake()
		{
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x00019F3B File Offset: 0x0001813B
		private void OnDestroy()
		{
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x00019F3D File Offset: 0x0001813D
		public void OnEnable()
		{
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x00019F3F File Offset: 0x0001813F
		private void OnButtonClick()
		{
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x00019F41 File Offset: 0x00018141
		public Tween PlayCollectibleAndProgressAnimation()
		{
			return null;
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x00019F44 File Offset: 0x00018144
		private void UpdateState()
		{
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x00019F46 File Offset: 0x00018146
		[Button]
		private Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x04002DB2 RID: 11698
		[SerializeField]
		private Button _button;

		// Token: 0x04002DB3 RID: 11699
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002DB4 RID: 11700
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04002DB5 RID: 11701
		[SerializeField]
		private CircleProgressBar _circleProgressBar;

		// Token: 0x04002DB6 RID: 11702
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x04002DB7 RID: 11703
		[SerializeField]
		private TowerWinStreakLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04002DB8 RID: 11704
		private MagicBottleService _service;
	}
}
