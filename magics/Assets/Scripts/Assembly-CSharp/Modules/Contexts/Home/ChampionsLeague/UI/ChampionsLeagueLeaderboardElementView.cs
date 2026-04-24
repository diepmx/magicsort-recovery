using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ABC RID: 2748
	public abstract class ChampionsLeagueLeaderboardElementView : BasicView
	{
		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06005D1F RID: 23839 RVA: 0x0002A654 File Offset: 0x00028854
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06005D20 RID: 23840 RVA: 0x0001E529 File Offset: 0x0001C729
		// (set) Token: 0x06005D21 RID: 23841 RVA: 0x0001E531 File Offset: 0x0001C731
		public override int Id { get; set; }

		// Token: 0x06005D22 RID: 23842 RVA: 0x0001E53A File Offset: 0x0001C73A
		public override void Recycle()
		{
		}

		// Token: 0x06005D23 RID: 23843
		public abstract void SetModel(IChampionsLeagueLeaderboardViewModel championsLeagueLeaderboardViewModel);

		// Token: 0x06005D24 RID: 23844 RVA: 0x0001E53C File Offset: 0x0001C73C
		public virtual void SetRankDisplay(int newRankNumber)
		{
		}

		// Token: 0x06005D25 RID: 23845 RVA: 0x0001E53E File Offset: 0x0001C73E
		public virtual void SetHatCountForRankUpAnim(int oldHatCount)
		{
		}

		// Token: 0x06005D26 RID: 23846 RVA: 0x0001E540 File Offset: 0x0001C740
		public virtual void UpdateHatCountTween(int oldHatCount, int newHatCount, float calculateScrollDuration)
		{
		}

		// Token: 0x06005D27 RID: 23847 RVA: 0x0001E542 File Offset: 0x0001C742
		public virtual void AnimateRankChange(int currentRankIndex, int newRankIndex, float calculateScrollDuration)
		{
		}

		// Token: 0x06005D28 RID: 23848 RVA: 0x0001E544 File Offset: 0x0001C744
		public void AddSortingGroup(string popup, int i)
		{
		}

		// Token: 0x06005D29 RID: 23849 RVA: 0x0001E546 File Offset: 0x0001C746
		public void RemoveSortingGroup()
		{
		}

		// Token: 0x04003635 RID: 13877
		[SerializeField]
		protected UIElement _uiElement;
	}
}
