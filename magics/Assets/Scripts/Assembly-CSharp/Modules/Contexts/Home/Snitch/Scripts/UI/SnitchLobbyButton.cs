using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000665 RID: 1637
	public class SnitchLobbyButton : MonoBehaviour
	{
		// Token: 0x060030F6 RID: 12534 RVA: 0x000101BE File Offset: 0x0000E3BE
		private void Awake()
		{
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000101C0 File Offset: 0x0000E3C0
		private void OnDestroy()
		{
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000101C2 File Offset: 0x0000E3C2
		private void OnEnable()
		{
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000101C4 File Offset: 0x0000E3C4
		private void OnButtonClick()
		{
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x000101C6 File Offset: 0x0000E3C6
		public Tween PlayCollectibleAndProgressAnimation()
		{
			return null;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000101C9 File Offset: 0x0000E3C9
		public void UpdateState()
		{
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x000101CB File Offset: 0x0000E3CB
		[Button]
		private Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x000101CE File Offset: 0x0000E3CE
		private void SetAnimationActive(bool isActive)
		{
		}

		// Token: 0x04001BC2 RID: 7106
		[SerializeField]
		private Button _button;

		// Token: 0x04001BC3 RID: 7107
		[SerializeField]
		private GameObject _root;

		// Token: 0x04001BC4 RID: 7108
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04001BC5 RID: 7109
		[SerializeField]
		private CircleProgressBar _circleProgressBar;

		// Token: 0x04001BC6 RID: 7110
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x04001BC7 RID: 7111
		[SerializeField]
		private SnitchLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04001BC8 RID: 7112
		[SerializeField]
		private Animation _animation;

		// Token: 0x04001BC9 RID: 7113
		[SerializeField]
		private GameObject[] _animationObjects;

		// Token: 0x04001BCA RID: 7114
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04001BCB RID: 7115
		private SnitchService _service;
	}
}
