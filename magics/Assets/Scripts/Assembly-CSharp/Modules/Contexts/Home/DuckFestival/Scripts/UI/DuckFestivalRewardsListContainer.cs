using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A30 RID: 2608
	public class DuckFestivalRewardsListContainer : MonoBehaviour
	{
		// Token: 0x06005879 RID: 22649 RVA: 0x0001CFCD File Offset: 0x0001B1CD
		public void Initialize()
		{
		}

		// Token: 0x0600587A RID: 22650 RVA: 0x0001CFCF File Offset: 0x0001B1CF
		private void OnHideButtonSelectSuccess()
		{
		}

		// Token: 0x0600587B RID: 22651 RVA: 0x0001CFD1 File Offset: 0x0001B1D1
		private void OnShowButtonSelectSuccess()
		{
		}

		// Token: 0x0600587C RID: 22652 RVA: 0x0001CFD3 File Offset: 0x0001B1D3
		public void Dispose()
		{
		}

		// Token: 0x0600587D RID: 22653 RVA: 0x0001CFD5 File Offset: 0x0001B1D5
		private void PlayAnimation()
		{
		}

		// Token: 0x040032A8 RID: 12968
		[SerializeField]
		private Button _showButton;

		// Token: 0x040032A9 RID: 12969
		[SerializeField]
		private Button _hideButton;

		// Token: 0x040032AA RID: 12970
		[SerializeField]
		private Transform _parent;

		// Token: 0x040032AB RID: 12971
		[SerializeField]
		private GameObject _rewardsListContainer;

		// Token: 0x040032AC RID: 12972
		[SerializeField]
		private ToolbarConfig _toolbarConfig;

		// Token: 0x040032AD RID: 12973
		private bool _isInitialized;

		// Token: 0x040032AE RID: 12974
		private Tween _toolbarOpeningTween;
	}
}
