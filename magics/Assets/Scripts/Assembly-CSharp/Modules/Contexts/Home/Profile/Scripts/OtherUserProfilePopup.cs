using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000741 RID: 1857
	public class OtherUserProfilePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06003A30 RID: 14896 RVA: 0x00013331 File Offset: 0x00011531
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x00013333 File Offset: 0x00011533
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x00013336 File Offset: 0x00011536
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x00013339 File Offset: 0x00011539
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x0001333C File Offset: 0x0001153C
		private void ShowPopupAsync()
		{
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x0001333E File Offset: 0x0001153E
		private void ClosePopupAsync()
		{
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x00013340 File Offset: 0x00011540
		private void Awake()
		{
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x00013342 File Offset: 0x00011542
		private void OnDestroy()
		{
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x00013344 File Offset: 0x00011544
		private void ClosePopup()
		{
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x00013346 File Offset: 0x00011546
		private void OnTeamsButtonSelected()
		{
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x00013348 File Offset: 0x00011548
		private void UpdateViews()
		{
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x0001334A File Offset: 0x0001154A
		private string GetChampionsLeagueWinCountText(int winCount)
		{
			return null;
		}

		// Token: 0x04002154 RID: 8532
		[SerializeField]
		private Transform _container;

		// Token: 0x04002155 RID: 8533
		[SerializeField]
		private Transform _containerTargetPosition;

		// Token: 0x04002156 RID: 8534
		[SerializeField]
		private Transform _containerAnimationStartPosition;

		// Token: 0x04002157 RID: 8535
		[SerializeField]
		private ProfilePopupAnimationConfig _animationConfig;

		// Token: 0x04002158 RID: 8536
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002159 RID: 8537
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x0400215A RID: 8538
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x0400215B RID: 8539
		[SerializeField]
		private List<Button> _profilePopupCloseButtons;

		// Token: 0x0400215C RID: 8540
		[SerializeField]
		private TMP_Text _levelText;

		// Token: 0x0400215D RID: 8541
		[SerializeField]
		private TMP_Text _firstTryWinCountText;

		// Token: 0x0400215E RID: 8542
		[SerializeField]
		private TMP_Text _streakTournamentWinCountText;

		// Token: 0x0400215F RID: 8543
		[SerializeField]
		private TMP_Text _weeklyWinCountText;

		// Token: 0x04002160 RID: 8544
		[SerializeField]
		private TMP_Text _broomStreakMaxStreakText;

		// Token: 0x04002161 RID: 8545
		[SerializeField]
		private TMP_Text _jetpackRaceWinCountText;

		// Token: 0x04002162 RID: 8546
		[SerializeField]
		private TMP_Text _skyJumpWinCountText;

		// Token: 0x04002163 RID: 8547
		[SerializeField]
		private TextMeshPro _bronzeWinCountText;

		// Token: 0x04002164 RID: 8548
		[SerializeField]
		private TextMeshPro _silverWinCountText;

		// Token: 0x04002165 RID: 8549
		[SerializeField]
		private TextMeshPro _goldWinCountText;

		// Token: 0x04002166 RID: 8550
		[SerializeField]
		private TextMeshPro _emeraldWinCountText;

		// Token: 0x04002167 RID: 8551
		[SerializeField]
		private TextMeshPro _diamondWinCountText;

		// Token: 0x04002168 RID: 8552
		[SerializeField]
		private TextMeshPro _teamNameText;

		// Token: 0x04002169 RID: 8553
		[SerializeField]
		private SpriteRenderer _teamBadge;

		// Token: 0x0400216A RID: 8554
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x0400216B RID: 8555
		[SerializeField]
		private Sprite _noTeamBadgeSprite;

		// Token: 0x0400216C RID: 8556
		[SerializeField]
		private SpriteRenderer _tokenSpriteRenderer;

		// Token: 0x0400216D RID: 8557
		[SerializeField]
		private Button _teamsButton;

		// Token: 0x0400216E RID: 8558
		[SerializeField]
		private FriendProfileController _friendProfileController;

		// Token: 0x0400216F RID: 8559
		private bool _isAnimating;

		// Token: 0x04002170 RID: 8560
		private Tween _animationTween;

		// Token: 0x04002171 RID: 8561
		private OtherUserProfilePopupArguements _args;
	}
}
