using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.World
{
	// Token: 0x02000764 RID: 1892
	public class WorldLeaderboardController : MonoBehaviour
	{
		// Token: 0x06003BA1 RID: 15265 RVA: 0x00013A59 File Offset: 0x00011C59
		public void Initialize()
		{
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x00013A5B File Offset: 0x00011C5B
		public void Deinitialize()
		{
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x00013A5D File Offset: 0x00011C5D
		public void Show()
		{
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x00013A5F File Offset: 0x00011C5F
		public void Hide()
		{
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x00013A61 File Offset: 0x00011C61
		private void UpdateLeaderboards()
		{
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x00013A63 File Offset: 0x00011C63
		private void UpdateDegrees()
		{
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x00013A65 File Offset: 0x00011C65
		private void UpdateViewModels()
		{
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x00013A67 File Offset: 0x00011C67
		private void ClearViewModels()
		{
		}

		// Token: 0x04002242 RID: 8770
		private PermanentLeaderboardService _leaderboardService;

		// Token: 0x04002243 RID: 8771
		private IPlayerService _playerService;

		// Token: 0x04002244 RID: 8772
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04002245 RID: 8773
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002246 RID: 8774
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002247 RID: 8775
		[SerializeField]
		private WorldLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04002248 RID: 8776
		private List<PermanentLeaderboardPlayerViewModel> _degreeViewModels;

		// Token: 0x04002249 RID: 8777
		private List<PermanentLeaderboardPlayerViewModel> _viewModels;

		// Token: 0x0400224A RID: 8778
		private ObjectPool<PermanentLeaderboardPlayerViewModel> _viewModelPool;

		// Token: 0x0400224B RID: 8779
		[SerializeField]
		private List<PermanentLeaderboardDegreeElementView> _leaderboardDegrees;

		// Token: 0x0400224C RID: 8780
		[SerializeField]
		private StickyScrollElementsController _stickyScrollElementsController;

		// Token: 0x0400224D RID: 8781
		[SerializeField]
		private GameObject _noInternetConnectionGameObject;

		// Token: 0x0400224E RID: 8782
		[SerializeField]
		private GameObject _visibleParentGameObject;

		// Token: 0x0400224F RID: 8783
		[SerializeField]
		private GameObject _heroImage;
	}
}
