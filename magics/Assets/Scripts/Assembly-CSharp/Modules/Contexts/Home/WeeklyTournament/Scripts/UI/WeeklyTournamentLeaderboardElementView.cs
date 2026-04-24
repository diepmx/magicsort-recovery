using System;
using System.Collections.Generic;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E3 RID: 1251
	public class WeeklyTournamentLeaderboardElementView : BasicView
	{
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x0000C2D9 File Offset: 0x0000A4D9
		// (set) Token: 0x0600242D RID: 9261 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x0600242E RID: 9262 RVA: 0x0002913C File Offset: 0x0002733C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x0000C2DE File Offset: 0x0000A4DE
		public override void Initialize()
		{
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		public void Awake()
		{
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x0000C2E2 File Offset: 0x0000A4E2
		public void SetModel(WeeklyTournamentLeaderboardPlayerViewModel model)
		{
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		private void SetBackgrounds(bool isUser)
		{
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x0000C2E6 File Offset: 0x0000A4E6
		private void ApplyUserSprites()
		{
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		private void ApplyCompetitorSprites()
		{
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x0000C2EA File Offset: 0x0000A4EA
		public void OnDestroy()
		{
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x0000C2EC File Offset: 0x0000A4EC
		public override void Recycle()
		{
		}

		// Token: 0x04001363 RID: 4963
		[SerializeField]
		private int _id;

		// Token: 0x04001364 RID: 4964
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04001365 RID: 4965
		[SerializeField]
		private RankView _rankView;

		// Token: 0x04001366 RID: 4966
		[SerializeField]
		private LeaderboardElementNameView _nameView;

		// Token: 0x04001367 RID: 4967
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x04001368 RID: 4968
		[SerializeField]
		private TextMeshPro _teamText;

		// Token: 0x04001369 RID: 4969
		[SerializeField]
		private TextMeshPro _score;

		// Token: 0x0400136A RID: 4970
		[SerializeField]
		private TextMeshPro _myScore;

		// Token: 0x0400136B RID: 4971
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400136C RID: 4972
		[SerializeField]
		private List<GameObject> _userObjects;

		// Token: 0x0400136D RID: 4973
		[SerializeField]
		private List<GameObject> _otherObjects;

		// Token: 0x0400136E RID: 4974
		[SerializeField]
		private StreakTournamentRewardImage _rewardView;

		// Token: 0x0400136F RID: 4975
		[SerializeField]
		private UserProfileView _profileUpdater;
	}
}
