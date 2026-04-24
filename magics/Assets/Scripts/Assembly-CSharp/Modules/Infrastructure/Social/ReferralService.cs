using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000EA RID: 234
	public class ReferralService : IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0000379A File Offset: 0x0000199A
		public bool HasReferralRewards
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0000379D File Offset: 0x0000199D
		public ReferralService(IPlayerService playerService, RemoteConfigs remoteConfigs, ReferralRemoteService remoteService, ReferralDataService dataService)
		{
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000037A5 File Offset: 0x000019A5
		public void Initialize()
		{
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000037A7 File Offset: 0x000019A7
		public void InitializeData()
		{
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000037A9 File Offset: 0x000019A9
		public void Dispose()
		{
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000037AB File Offset: 0x000019AB
		private void CheckMilestoneStatus()
		{
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000037AD File Offset: 0x000019AD
		private void LevelWin()
		{
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000037AF File Offset: 0x000019AF
		public void OpenShareDialogue(string source)
		{
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000037B1 File Offset: 0x000019B1
		private string BuildPayload()
		{
			return null;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000037B4 File Offset: 0x000019B4
		private void SendShareOpenedEvent(string source)
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000037B6 File Offset: 0x000019B6
		private ReferralConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000037B9 File Offset: 0x000019B9
		private Task InitializeInviteData()
		{
			return null;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000037BC File Offset: 0x000019BC
		private void CacheReferrerIdFromAttribution()
		{
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000037BE File Offset: 0x000019BE
		private string GetReferrerPublicId()
		{
			return null;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000037C1 File Offset: 0x000019C1
		public List<RewardModel> GetEarnedRewards()
		{
			return null;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000037C4 File Offset: 0x000019C4
		public List<RewardModel> GetReferralRewards()
		{
			return null;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000037C7 File Offset: 0x000019C7
		public void RewardsClaimed()
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000037C9 File Offset: 0x000019C9
		public bool CanShowInvite()
		{
			return false;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000037CC File Offset: 0x000019CC
		public void MarkInviteShowed()
		{
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000037CE File Offset: 0x000019CE
		public int GetMilestone()
		{
			return 0;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000037D1 File Offset: 0x000019D1
		private static string GetStoreUrl(ReferralConfigModel config)
		{
			return null;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000037D4 File Offset: 0x000019D4
		private static void AndroidShare(string payload)
		{
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000037D6 File Offset: 0x000019D6
		private static void HandleShareCompleted(bool success)
		{
		}

		// Token: 0x04000353 RID: 851
		private string _url;

		// Token: 0x04000354 RID: 852
		private List<ReferralRewardItem> _referralRewards;

		// Token: 0x04000355 RID: 853
		private readonly IPlayerService _playerService;

		// Token: 0x04000356 RID: 854
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04000357 RID: 855
		private readonly ReferralRemoteService _remoteService;

		// Token: 0x04000358 RID: 856
		private readonly ReferralDataService _dataService;

		// Token: 0x04000359 RID: 857
		private bool _showedInviteInSession;

		// Token: 0x0400035A RID: 858
		private const string DefaultShareText = "ShareMessageTemplate";
	}
}
