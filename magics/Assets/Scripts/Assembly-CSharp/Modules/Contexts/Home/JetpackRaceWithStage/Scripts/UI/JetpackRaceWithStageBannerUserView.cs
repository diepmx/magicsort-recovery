using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000992 RID: 2450
	public class JetpackRaceWithStageBannerUserView : MonoBehaviour
	{
		// Token: 0x06005245 RID: 21061 RVA: 0x0001AE0F File Offset: 0x0001900F
		public void SetViewModel(JetpackRaceWithStageLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x06005246 RID: 21062 RVA: 0x0001AE11 File Offset: 0x00019011
		public void SetRankView(int rank)
		{
		}

		// Token: 0x06005247 RID: 21063 RVA: 0x0001AE13 File Offset: 0x00019013
		public Sequence AnimateRankChangeView(int newRank, float scaleDuration, AnimationCurve scaleInCurve, AnimationCurve scaleOutCurve)
		{
			return null;
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x0001AE16 File Offset: 0x00019016
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x06005249 RID: 21065 RVA: 0x0001AE19 File Offset: 0x00019019
		public bool IsMe()
		{
			return false;
		}

		// Token: 0x0600524A RID: 21066 RVA: 0x0001AE1C File Offset: 0x0001901C
		public void SetRankText(int rank)
		{
		}

		// Token: 0x0600524B RID: 21067 RVA: 0x0001AE1E File Offset: 0x0001901E
		public void SetSortingGroupOrder(int order)
		{
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x0001AE20 File Offset: 0x00019020
		public void Show()
		{
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x0001AE22 File Offset: 0x00019022
		public void Hide()
		{
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x0001AE24 File Offset: 0x00019024
		public void Dispose()
		{
		}

		// Token: 0x04002F34 RID: 12084
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x04002F35 RID: 12085
		[SerializeField]
		private SpriteRenderer _numberBackgroundRenderer;

		// Token: 0x04002F36 RID: 12086
		[SerializeField]
		private Sprite _userBackground;

		// Token: 0x04002F37 RID: 12087
		[SerializeField]
		private Sprite _defaultBackground;

		// Token: 0x04002F38 RID: 12088
		[SerializeField]
		private Sprite _defaultNumberBackground;

		// Token: 0x04002F39 RID: 12089
		[SerializeField]
		private Sprite _userNumberBackground;

		// Token: 0x04002F3A RID: 12090
		[SerializeField]
		private TextMeshPro _userRank;

		// Token: 0x04002F3B RID: 12091
		[SerializeField]
		private TextMeshPro _remainingScore;

		// Token: 0x04002F3C RID: 12092
		[SerializeField]
		private GameObject _goldMedal;

		// Token: 0x04002F3D RID: 12093
		[SerializeField]
		private GameObject _defaultMedal;

		// Token: 0x04002F3E RID: 12094
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04002F3F RID: 12095
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002F40 RID: 12096
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x04002F41 RID: 12097
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x04002F42 RID: 12098
		private bool _isMe;

		// Token: 0x04002F43 RID: 12099
		private int _score;

		// Token: 0x04002F44 RID: 12100
		private int _rank;
	}
}
