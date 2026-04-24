using System;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008A8 RID: 2216
	public class MagicStreakTournamentLeaderboardElement : BasicView
	{
		// Token: 0x060047E4 RID: 18404 RVA: 0x00017753 File Offset: 0x00015953
		public void Awake()
		{
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x00017755 File Offset: 0x00015955
		public void SetModel(MagicStreakTournamentLeaderboardPlayerViewModel playerViewModel)
		{
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x00017757 File Offset: 0x00015957
		public void UpdateHatCountTween(int currentCount, int targetCount, float duration)
		{
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x00017759 File Offset: 0x00015959
		public void AnimateRankChange(int currentRankIndex, int newRankIndex, float calculateScrollDuration)
		{
		}

		// Token: 0x060047E8 RID: 18408 RVA: 0x0001775B File Offset: 0x0001595B
		public void SetHatCountForRankUpAnim(int count)
		{
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x0001775D File Offset: 0x0001595D
		public void SetAndPlayShineEffect(float duration)
		{
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x0001775F File Offset: 0x0001595F
		public void AddSortingGroup(string popupGroup, int index)
		{
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x00017761 File Offset: 0x00015961
		public void RemoveSortingGroup()
		{
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x060047EC RID: 18412 RVA: 0x00017763 File Offset: 0x00015963
		// (set) Token: 0x060047ED RID: 18413 RVA: 0x00017766 File Offset: 0x00015966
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

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x060047EE RID: 18414 RVA: 0x00029F64 File Offset: 0x00028164
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060047EF RID: 18415 RVA: 0x00017768 File Offset: 0x00015968
		public override void Initialize()
		{
		}

		// Token: 0x060047F0 RID: 18416 RVA: 0x0001776A File Offset: 0x0001596A
		public void OnDestroy()
		{
		}

		// Token: 0x060047F1 RID: 18417 RVA: 0x0001776C File Offset: 0x0001596C
		public override void Recycle()
		{
		}

		// Token: 0x060047F2 RID: 18418 RVA: 0x0001776E File Offset: 0x0001596E
		public void SetRankDisplay(int rank)
		{
		}

		// Token: 0x04002927 RID: 10535
		[SerializeField]
		private int _id;

		// Token: 0x04002928 RID: 10536
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04002929 RID: 10537
		[SerializeField]
		private MagicStreakTournamentSpriteConfig _spriteConfig;

		// Token: 0x0400292A RID: 10538
		[SerializeField]
		public TextMeshPro _userNameText;

		// Token: 0x0400292B RID: 10539
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400292C RID: 10540
		[SerializeField]
		private MagicStreakTournamentLeaderboardElementMedalView _medalView;

		// Token: 0x0400292D RID: 10541
		[SerializeField]
		private MagicStreakTournamentLeaderboardElementBackgroundView _backgroundView;

		// Token: 0x0400292E RID: 10542
		[SerializeField]
		private MagicStreakTournamentLeaderboardElementRewardView _rewardView;

		// Token: 0x0400292F RID: 10543
		[SerializeField]
		private MagicStreakTournamentLeaderboardElementRewardImage _hatImage;

		// Token: 0x04002930 RID: 10544
		private static readonly int ShineLocation;
	}
}
