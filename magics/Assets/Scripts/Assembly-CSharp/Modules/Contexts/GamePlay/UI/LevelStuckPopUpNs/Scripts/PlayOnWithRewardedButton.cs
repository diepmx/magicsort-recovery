using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.PlayOn.Scripts.PlayOnWithRewarded;
using Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000312 RID: 786
	public class PlayOnWithRewardedButton : MonoBehaviour
	{
		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06000E74 RID: 3700 RVA: 0x00005657 File Offset: 0x00003857
		// (remove) Token: 0x06000E75 RID: 3701 RVA: 0x00005659 File Offset: 0x00003859
		public event Action OnPlayOnUsed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0000565B File Offset: 0x0000385B
		public void Awake()
		{
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0000565D File Offset: 0x0000385D
		public void Initialize()
		{
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0000565F File Offset: 0x0000385F
		public void Show(StuckType stuckType)
		{
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00005661 File Offset: 0x00003861
		private void PlayOn()
		{
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00005663 File Offset: 0x00003863
		private void ShowLoadingBarIfAdNotReady()
		{
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00005665 File Offset: 0x00003865
		private void ShowLoadingBarIfRewardedNotReady()
		{
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00005667 File Offset: 0x00003867
		private void ShowLoadingBarIfInterNotReady()
		{
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00005669 File Offset: 0x00003869
		public void OnDestroy()
		{
		}

		// Token: 0x040007CD RID: 1997
		[SerializeField]
		private LoadingbarView _loadingbarView;

		// Token: 0x040007CE RID: 1998
		[SerializeField]
		private Button _button;

		// Token: 0x040007CF RID: 1999
		[SerializeField]
		private PlayOnTagView _playOnTagView;

		// Token: 0x040007D0 RID: 2000
		[SerializeField]
		private string _source;

		// Token: 0x040007D1 RID: 2001
		[SerializeField]
		private PlayOnWithRewardedView _playOnWithRewardedView;

		// Token: 0x040007D2 RID: 2002
		private int _targetAdWatchCount;

		// Token: 0x040007D3 RID: 2003
		private AdService _adService;

		// Token: 0x040007D4 RID: 2004
		private PlayOnWithRewardedService _playOnWithRewardedService;
	}
}
