using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.Teams.Scripts.UI.Chat;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI
{
	// Token: 0x020005F7 RID: 1527
	public class TeamArenaInfoView : MonoBehaviour, ITeamChatEventView
	{
		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x0000F489 File Offset: 0x0000D689
		// (set) Token: 0x06002E00 RID: 11776 RVA: 0x0000F491 File Offset: 0x0000D691
		public bool IsVisible { get; private set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x0000F49A File Offset: 0x0000D69A
		// (set) Token: 0x06002E02 RID: 11778 RVA: 0x0000F4A2 File Offset: 0x0000D6A2
		public bool Expanded { get; private set; }

		// Token: 0x06002E03 RID: 11779 RVA: 0x0000F4AB File Offset: 0x0000D6AB
		public void Initialize(TeamArenaInfoViewModel viewModel)
		{
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x0000F4AD File Offset: 0x0000D6AD
		public bool IsExpanded()
		{
			return false;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x0000F4B0 File Offset: 0x0000D6B0
		public bool IsViewVisible()
		{
			return false;
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x0000F4B3 File Offset: 0x0000D6B3
		private void OnEnable()
		{
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x0000F4B5 File Offset: 0x0000D6B5
		private void OnDisable()
		{
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x0000F4B7 File Offset: 0x0000D6B7
		private void OnNavigationButtonSelected()
		{
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0000F4B9 File Offset: 0x0000D6B9
		private void OnToggleSelected()
		{
		}

		// Token: 0x040019C2 RID: 6594
		[SerializeField]
		private GameObject _container;

		// Token: 0x040019C3 RID: 6595
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x040019C4 RID: 6596
		[SerializeField]
		private TMP_Text _scoreText;

		// Token: 0x040019C5 RID: 6597
		[SerializeField]
		private Timer _timer;

		// Token: 0x040019C6 RID: 6598
		[SerializeField]
		private Button _navigationButton;

		// Token: 0x040019C7 RID: 6599
		[SerializeField]
		private TeamChatController _chatController;

		// Token: 0x040019C8 RID: 6600
		[SerializeField]
		private Transform _toggleContainer;

		// Token: 0x040019C9 RID: 6601
		[SerializeField]
		private Button _toggleButton;

		// Token: 0x040019CA RID: 6602
		[SerializeField]
		private Vector3 _hidePosition;

		// Token: 0x040019CB RID: 6603
		[SerializeField]
		private Vector3 _showPosition;

		// Token: 0x040019CC RID: 6604
		[SerializeField]
		private SpriteRenderer _arrowSprite;

		// Token: 0x040019CD RID: 6605
		[SerializeField]
		private float _toggleDuration;

		// Token: 0x040019CE RID: 6606
		[SerializeField]
		private AnimationCurve _animationCurve;
	}
}
