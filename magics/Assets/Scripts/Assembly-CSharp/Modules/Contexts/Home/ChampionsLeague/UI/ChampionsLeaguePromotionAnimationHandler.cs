using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AD1 RID: 2769
	public class ChampionsLeaguePromotionAnimationHandler : MonoBehaviour
	{
		// Token: 0x06005D98 RID: 23960 RVA: 0x0001E729 File Offset: 0x0001C929
		[Button]
		public void Initialize(PromotionInfo info, int rank, string localizedLeagueName, int minRankToMoveUp)
		{
		}

		// Token: 0x06005D99 RID: 23961 RVA: 0x0001E72B File Offset: 0x0001C92B
		private void SetScrollPosition(int index)
		{
		}

		// Token: 0x06005D9A RID: 23962 RVA: 0x0001E72D File Offset: 0x0001C92D
		private Tween GetScrollTween(int index)
		{
			return null;
		}

		// Token: 0x06005D9B RID: 23963 RVA: 0x0001E730 File Offset: 0x0001C930
		private float GetScrollPosition(int index)
		{
			return 0f;
		}

		// Token: 0x0400367E RID: 13950
		[SerializeField]
		private Transform _parent;

		// Token: 0x0400367F RID: 13951
		[SerializeField]
		private float _scrollAmountPerCup;

		// Token: 0x04003680 RID: 13952
		[SerializeField]
		private List<ChampionsLeaguePromotionCupView> _cupViews;

		// Token: 0x04003681 RID: 13953
		[SerializeField]
		private List<GameObject> _arrows;

		// Token: 0x04003682 RID: 13954
		[SerializeField]
		private FloatOptions _scrollOptions;

		// Token: 0x04003683 RID: 13955
		[SerializeField]
		private GameObject _congratulationsParent;

		// Token: 0x04003684 RID: 13956
		[SerializeField]
		private List<Fadeable> _congratulationsFadeables;

		// Token: 0x04003685 RID: 13957
		[SerializeField]
		private FloatOptions _congratulationsFadeOptions;

		// Token: 0x04003686 RID: 13958
		[SerializeField]
		private GameObject _winParent;

		// Token: 0x04003687 RID: 13959
		[SerializeField]
		private List<Fadeable> _winFadeables;

		// Token: 0x04003688 RID: 13960
		[SerializeField]
		private FloatOptions _winFadeOptions;

		// Token: 0x04003689 RID: 13961
		[SerializeField]
		private Vector2Options _winMoveOptions;

		// Token: 0x0400368A RID: 13962
		[SerializeField]
		private GameObject _staleParent;

		// Token: 0x0400368B RID: 13963
		[SerializeField]
		private TextMeshPro _leagueNameText;

		// Token: 0x0400368C RID: 13964
		[SerializeField]
		private TextMeshPro _winDescriptionText;

		// Token: 0x0400368D RID: 13965
		[SerializeField]
		private TextMeshPro _staleLeagueNameText;

		// Token: 0x0400368E RID: 13966
		[SerializeField]
		private TextMeshPro _staleDescriptionText;

		// Token: 0x0400368F RID: 13967
		[SerializeField]
		private TextMeshPro _loseDescriptionText;

		// Token: 0x04003690 RID: 13968
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04003691 RID: 13969
		[SerializeField]
		private float _particleActivationTime;

		// Token: 0x04003692 RID: 13970
		[SerializeField]
		private float _winBlastActivationTime;
	}
}
