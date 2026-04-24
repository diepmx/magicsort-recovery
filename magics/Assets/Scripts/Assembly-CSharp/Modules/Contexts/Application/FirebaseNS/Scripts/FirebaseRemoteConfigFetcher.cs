using System;
using System.Threading.Tasks;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.FirebaseNS.Scripts
{
	// Token: 0x02000BDE RID: 3038
	public class FirebaseRemoteConfigFetcher : IAsyncInitializable
	{
		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x060068D0 RID: 26832 RVA: 0x00021EDB File Offset: 0x000200DB
		public bool IsRemoteConfigFetchedAndActivated
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060068D1 RID: 26833 RVA: 0x00021EDE File Offset: 0x000200DE
		public FirebaseRemoteConfigFetcher(FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x060068D2 RID: 26834 RVA: 0x00021EE6 File Offset: 0x000200E6
		public Task InitializeAsync()
		{
			return null;
		}

		// Token: 0x060068D3 RID: 26835 RVA: 0x00021EE9 File Offset: 0x000200E9
		private Task InitializeDefaults()
		{
			return null;
		}

		// Token: 0x060068D4 RID: 26836 RVA: 0x00021EEC File Offset: 0x000200EC
		private Task FetchRemoteConfig()
		{
			return null;
		}

		// Token: 0x060068D5 RID: 26837 RVA: 0x00021EEF File Offset: 0x000200EF
		private Task ActivateRetrievedRemoteConfigValues()
		{
			return null;
		}

		// Token: 0x04003D11 RID: 15633
		private FirebaseInitializer _firebaseInitializer;

		// Token: 0x04003D12 RID: 15634
		private bool _isRemoteConfigFetchedAndActivated;

		// Token: 0x04003D13 RID: 15635
		private bool _isRemoteConfigFetchedAndActivatedCancelled;

		// Token: 0x04003D14 RID: 15636
		private bool _isRemoteConfigFetched;

		// Token: 0x04003D15 RID: 15637
		private bool _isRemoteConfigCancelled;

		// Token: 0x04003D16 RID: 15638
		private bool _cancelFetch;

		// Token: 0x04003D17 RID: 15639
		private const float _timeOut = 2.5f;

		// Token: 0x04003D18 RID: 15640
		private bool _initDefaultConfigs;

		// Token: 0x04003D19 RID: 15641
		private bool _isInitDefaultConfigsCancelled;
	}
}
