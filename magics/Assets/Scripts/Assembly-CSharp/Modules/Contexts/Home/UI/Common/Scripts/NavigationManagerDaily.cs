using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006FF RID: 1791
	public class NavigationManagerDaily : MonoBehaviour
	{
		// Token: 0x06003850 RID: 14416 RVA: 0x00012AC0 File Offset: 0x00010CC0
		public void Initialize()
		{
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x00012AC2 File Offset: 0x00010CC2
		public void OnEnable()
		{
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x00012AC4 File Offset: 0x00010CC4
		public void OnDisable()
		{
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x00012AC6 File Offset: 0x00010CC6
		private void SwipeToShop()
		{
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00012AC8 File Offset: 0x00010CC8
		private void SwipeToHome()
		{
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x00012ACA File Offset: 0x00010CCA
		private void SwipeToLeaderboard()
		{
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x00012ACC File Offset: 0x00010CCC
		private void SwipeToCollection()
		{
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00012ACE File Offset: 0x00010CCE
		private void SwipeToSettings()
		{
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x00012AD0 File Offset: 0x00010CD0
		private void SwipteToTeams()
		{
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x00012AD2 File Offset: 0x00010CD2
		public void MoveToPage(PageType pageType, bool playAnimation)
		{
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x00012AD4 File Offset: 0x00010CD4
		private void OnDestroy()
		{
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x00012AD6 File Offset: 0x00010CD6
		private void PlayPunchScale(List<Transform> targets, bool playAnimation)
		{
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x00012AD8 File Offset: 0x00010CD8
		private void SetSelectedIndexView(int index, bool playAnimation)
		{
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x00012ADA File Offset: 0x00010CDA
		public void SetSelectedIndexViewDirectly(int index)
		{
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x00012ADC File Offset: 0x00010CDC
		private int GetIndexByPageType(PageType pageType)
		{
			return 0;
		}

		// Token: 0x04001FE1 RID: 8161
		[SerializeField]
		private NavigationManagerAnimationConfig _config;

		// Token: 0x04001FE2 RID: 8162
		[SerializeField]
		private List<Button> _clickableButtons;

		// Token: 0x04001FE3 RID: 8163
		[SerializeField]
		private List<GameObject> _activeViews;

		// Token: 0x04001FE4 RID: 8164
		[SerializeField]
		private List<GameObject> _activeViewsJourneyOn;

		// Token: 0x04001FE5 RID: 8165
		[SerializeField]
		private List<GameObject> _activeViewsJourneyOff;

		// Token: 0x04001FE6 RID: 8166
		[SerializeField]
		private List<HomeTabTransforms> _scaleTransforms;

		// Token: 0x04001FE7 RID: 8167
		[SerializeField]
		private List<HomeTabTransforms> _scaleTransformsJourneyOn;

		// Token: 0x04001FE8 RID: 8168
		[SerializeField]
		private List<HomeTabTransforms> _scaleTransformsJourneyOff;

		// Token: 0x04001FE9 RID: 8169
		private readonly List<Tween> _tweens;

		// Token: 0x04001FEA RID: 8170
		private int _currentIndex;

		// Token: 0x04001FEB RID: 8171
		private Tween _tween;

		// Token: 0x04001FEC RID: 8172
		[SerializeField]
		private SwipeMenuManager _swipeMenuManager;
	}
}
