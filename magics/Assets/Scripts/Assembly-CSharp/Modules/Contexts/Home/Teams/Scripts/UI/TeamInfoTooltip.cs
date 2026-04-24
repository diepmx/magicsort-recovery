using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000578 RID: 1400
	public class TeamInfoTooltip : MonoBehaviour
	{
		// Token: 0x06002A4A RID: 10826 RVA: 0x0000E27B File Offset: 0x0000C47B
		public void Show(TooltipArgs args)
		{
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x0000E27D File Offset: 0x0000C47D
		public void Hide()
		{
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x0000E27F File Offset: 0x0000C47F
		private void Awake()
		{
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x0000E281 File Offset: 0x0000C481
		private void OnDestroy()
		{
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x0000E283 File Offset: 0x0000C483
		private void OnKickButtonSelected()
		{
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x0000E285 File Offset: 0x0000C485
		private void OnPromoteButtonSelected()
		{
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x0000E287 File Offset: 0x0000C487
		private void OnDemoteButtonSelected()
		{
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x0000E289 File Offset: 0x0000C489
		private void OnProfileButtonSelected()
		{
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x0000E28B File Offset: 0x0000C48B
		private void Update()
		{
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x0000E28D File Offset: 0x0000C48D
		private void SetTooltipSize(int buttonCount)
		{
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x0000E28F File Offset: 0x0000C48F
		private void SetTooltipOrientation(bool reversed)
		{
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x0000E291 File Offset: 0x0000C491
		private bool IsClickInsideTooltip(Vector2 clickPosition)
		{
			return false;
		}

		// Token: 0x04001705 RID: 5893
		[SerializeField]
		private Button _kickButton;

		// Token: 0x04001706 RID: 5894
		[SerializeField]
		private Button _promoteButton;

		// Token: 0x04001707 RID: 5895
		[SerializeField]
		private Button _demoteButton;

		// Token: 0x04001708 RID: 5896
		[SerializeField]
		private Button _viewProfileButton;

		// Token: 0x04001709 RID: 5897
		[SerializeField]
		private GameObject[] _buttonHolders;

		// Token: 0x0400170A RID: 5898
		[SerializeField]
		private float _perButtonWidth;

		// Token: 0x0400170B RID: 5899
		[SerializeField]
		private float _horizontalSpacing;

		// Token: 0x0400170C RID: 5900
		[SerializeField]
		private RectTransform _contentHolder;

		// Token: 0x0400170D RID: 5901
		[SerializeField]
		private SpriteRenderer _bgRenderer;

		// Token: 0x0400170E RID: 5902
		[SerializeField]
		private GameObject _arrowUp;

		// Token: 0x0400170F RID: 5903
		[SerializeField]
		private GameObject _arrowDown;

		// Token: 0x04001710 RID: 5904
		private TeamMemberViewModel _targetUser;

		// Token: 0x04001711 RID: 5905
		private int _coLeaderCountInTeam;

		// Token: 0x04001712 RID: 5906
		private TeamsService _teamsService;

		// Token: 0x04001713 RID: 5907
		private Camera _camera;
	}
}
