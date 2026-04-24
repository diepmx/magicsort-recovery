using System;
using DG.Tweening;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Contexts.Home.UI.Settings;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006F9 RID: 1785
	public class HomeUIRoot : UIRoot
	{
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x0600382D RID: 14381 RVA: 0x00012A20 File Offset: 0x00010C20
		public HomeController HomeController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x00012A23 File Offset: 0x00010C23
		public HomeStoreController HomeStoreController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x00012A26 File Offset: 0x00010C26
		public LeaderboardController LeaderboardController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x00012A29 File Offset: 0x00010C29
		public TeamsController TeamsController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06003831 RID: 14385 RVA: 0x00012A2C File Offset: 0x00010C2C
		public SwipeMenuManager SwipeMenuManager
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06003832 RID: 14386 RVA: 0x00012A2F File Offset: 0x00010C2F
		public ProfileButton ProfileButton
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06003833 RID: 14387 RVA: 0x00012A32 File Offset: 0x00010C32
		public CollectionController CollectionController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x00012A35 File Offset: 0x00010C35
		public override void Awake()
		{
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x00012A37 File Offset: 0x00010C37
		public override void Initialize()
		{
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x00012A39 File Offset: 0x00010C39
		public override void Show()
		{
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x00012A3B File Offset: 0x00010C3B
		public override void Hide()
		{
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x00012A3D File Offset: 0x00010C3D
		public void HideHomeUI()
		{
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x00012A3F File Offset: 0x00010C3F
		public Sequence ShowHomeUI()
		{
			return null;
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x00012A42 File Offset: 0x00010C42
		public override void Dispose()
		{
		}

		// Token: 0x04001FB2 RID: 8114
		[SerializeField]
		private HomeController _homeController;

		// Token: 0x04001FB3 RID: 8115
		[SerializeField]
		private HomeStoreController _homeStoreController;

		// Token: 0x04001FB4 RID: 8116
		[SerializeField]
		private LeaderboardController _leaderboardController;

		// Token: 0x04001FB5 RID: 8117
		[SerializeField]
		private TeamsController _teamsController;

		// Token: 0x04001FB6 RID: 8118
		[SerializeField]
		private SwipeMenuManager _swipeMenuManager;

		// Token: 0x04001FB7 RID: 8119
		[SerializeField]
		private ProfileButton _profileButton;

		// Token: 0x04001FB8 RID: 8120
		[SerializeField]
		private CollectionController _collectionController;

		// Token: 0x04001FB9 RID: 8121
		[SerializeField]
		private SettingsController _settingsController;

		// Token: 0x04001FBA RID: 8122
		[SerializeField]
		private Transform _bottomPanel;

		// Token: 0x04001FBB RID: 8123
		private HomeAnimationsConfig _homeAnimationsConfig;

		// Token: 0x04001FBC RID: 8124
		private Vector3 _bottomPanelInitialPosition;
	}
}
