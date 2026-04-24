using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.World;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.Country
{
	// Token: 0x02000766 RID: 1894
	public class CountryLeaderboardController : MonoBehaviour
	{
		// Token: 0x06003BB7 RID: 15287 RVA: 0x00013A9E File Offset: 0x00011C9E
		public void Initialize()
		{
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x00013AA0 File Offset: 0x00011CA0
		public void Show()
		{
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x00013AA2 File Offset: 0x00011CA2
		public void Hide()
		{
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x00013AA4 File Offset: 0x00011CA4
		public void Deinitialize()
		{
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x00013AA6 File Offset: 0x00011CA6
		private void UpdateLeaderboards()
		{
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x00013AA8 File Offset: 0x00011CA8
		private void UpdateDegrees()
		{
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x00013AAA File Offset: 0x00011CAA
		private void UpdateViewModels()
		{
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x00013AAC File Offset: 0x00011CAC
		private void ClearViewModels()
		{
		}

		// Token: 0x04002253 RID: 8787
		private PermanentLeaderboardService _leaderboardService;

		// Token: 0x04002254 RID: 8788
		private IPlayerService _playerService;

		// Token: 0x04002255 RID: 8789
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04002256 RID: 8790
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002257 RID: 8791
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002258 RID: 8792
		[SerializeField]
		[FormerlySerializedAs("_worldViewAdapter")]
		private WorldLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04002259 RID: 8793
		private List<PermanentLeaderboardPlayerViewModel> _degreeViewModels;

		// Token: 0x0400225A RID: 8794
		private List<PermanentLeaderboardPlayerViewModel> _viewModels;

		// Token: 0x0400225B RID: 8795
		private ObjectPool<PermanentLeaderboardPlayerViewModel> _viewModelPool;

		// Token: 0x0400225C RID: 8796
		[SerializeField]
		private List<PermanentLeaderboardDegreeElementView> _leaderboardDegrees;

		// Token: 0x0400225D RID: 8797
		[FormerlySerializedAs("_stickyScrollElementController")]
		[SerializeField]
		private StickyScrollElementsController _stickyScrollElementsController;

		// Token: 0x0400225E RID: 8798
		[SerializeField]
		private GameObject _noInternetConnectionGameObject;

		// Token: 0x0400225F RID: 8799
		[SerializeField]
		private GameObject _visibleParentGameObject;

		// Token: 0x04002260 RID: 8800
		[SerializeField]
		private GameObject _heroImage;
	}
}
