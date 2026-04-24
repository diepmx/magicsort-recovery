using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x02000602 RID: 1538
	public class TeamArenaRewardsContainer : MonoBehaviour
	{
		// Token: 0x06002E57 RID: 11863 RVA: 0x0000F5A9 File Offset: 0x0000D7A9
		public void Initialize()
		{
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x0000F5AB File Offset: 0x0000D7AB
		private void OnHideButtonSelectSuccess()
		{
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x0000F5AD File Offset: 0x0000D7AD
		private void OnShowButtonSelectSuccess()
		{
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x0000F5AF File Offset: 0x0000D7AF
		public void Dispose()
		{
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x0000F5B1 File Offset: 0x0000D7B1
		private void PlayAnimation()
		{
		}

		// Token: 0x04001A1B RID: 6683
		[SerializeField]
		private Button _showButton;

		// Token: 0x04001A1C RID: 6684
		[SerializeField]
		private Button _hideButton;

		// Token: 0x04001A1D RID: 6685
		[SerializeField]
		private Transform _parent;

		// Token: 0x04001A1E RID: 6686
		[SerializeField]
		private GameObject _rewardsListContainer;

		// Token: 0x04001A1F RID: 6687
		[SerializeField]
		private ToolbarConfig _toolbarConfig;

		// Token: 0x04001A20 RID: 6688
		private bool _isInitialized;

		// Token: 0x04001A21 RID: 6689
		private Tween _toolbarOpeningTween;
	}
}
