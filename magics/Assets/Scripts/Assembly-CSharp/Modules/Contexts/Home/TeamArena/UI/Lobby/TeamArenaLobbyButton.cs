using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Lobby
{
	// Token: 0x02000611 RID: 1553
	public class TeamArenaLobbyButton : MonoBehaviour
	{
		// Token: 0x06002EB5 RID: 11957 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		private void Awake()
		{
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x0000F6F2 File Offset: 0x0000D8F2
		private void OnDestroy()
		{
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x0000F6F4 File Offset: 0x0000D8F4
		private void OnEnable()
		{
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x0000F6F6 File Offset: 0x0000D8F6
		private void UpdateView()
		{
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		private void OnButtonSelected()
		{
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x0000F6FA File Offset: 0x0000D8FA
		public Tween PlayCollectableAnimation()
		{
			return null;
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x0000F6FD File Offset: 0x0000D8FD
		[Button]
		public Tween PlayProgressAnimation(int progressToShow)
		{
			return null;
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x0000F700 File Offset: 0x0000D900
		[Button]
		private Tween PlayCollectedKeyCountTextAnimation(int progressCount)
		{
			return null;
		}

		// Token: 0x04001A63 RID: 6755
		[SerializeField]
		private GameObject _root;

		// Token: 0x04001A64 RID: 6756
		[SerializeField]
		private Button _button;

		// Token: 0x04001A65 RID: 6757
		[SerializeField]
		private GameObject _notificationContainer;

		// Token: 0x04001A66 RID: 6758
		[SerializeField]
		private TMP_Text _notificationText;

		// Token: 0x04001A67 RID: 6759
		[SerializeField]
		private GameObject _rankContainer;

		// Token: 0x04001A68 RID: 6760
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x04001A69 RID: 6761
		[SerializeField]
		private TMP_Text _earnedProgressText;

		// Token: 0x04001A6A RID: 6762
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001A6B RID: 6763
		[SerializeField]
		private GameObject _timerContainer;

		// Token: 0x04001A6C RID: 6764
		[SerializeField]
		private GameObject _joinTextContainer;

		// Token: 0x04001A6D RID: 6765
		[SerializeField]
		private LobbyIconCollectibleAnimation[] _collectibleAnimations;

		// Token: 0x04001A6E RID: 6766
		[SerializeField]
		private TeamArenaLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04001A6F RID: 6767
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04001A70 RID: 6768
		private TeamArenaService _teamArenaService;

		// Token: 0x04001A71 RID: 6769
		private bool _isVisible;

		// Token: 0x04001A72 RID: 6770
		private TeamArenaLobbyIconViewModel _viewModel;
	}
}
