using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application
{
	// Token: 0x02000B40 RID: 2880
	public class UpdateService : IService, IInitializable, IDisposable
	{
		// Token: 0x06006381 RID: 25473 RVA: 0x0002062D File Offset: 0x0001E82D
		public UpdateService(RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06006382 RID: 25474 RVA: 0x00020635 File Offset: 0x0001E835
		public void Initialize()
		{
		}

		// Token: 0x06006383 RID: 25475 RVA: 0x00020637 File Offset: 0x0001E837
		public void Dispose()
		{
		}

		// Token: 0x06006384 RID: 25476 RVA: 0x00020639 File Offset: 0x0001E839
		public bool CanShowSoftUpdate()
		{
			return false;
		}

		// Token: 0x06006385 RID: 25477 RVA: 0x0002063C File Offset: 0x0001E83C
		public bool IsSoftUpdateRequired()
		{
			return false;
		}

		// Token: 0x06006386 RID: 25478 RVA: 0x0002063F File Offset: 0x0001E83F
		public void SoftUpdateShowned()
		{
		}

		// Token: 0x06006387 RID: 25479 RVA: 0x00020641 File Offset: 0x0001E841
		public bool IsForceUpdateRequired()
		{
			return false;
		}

		// Token: 0x06006388 RID: 25480 RVA: 0x00020644 File Offset: 0x0001E844
		public string GetAppStoreUrl()
		{
			return null;
		}

		// Token: 0x06006389 RID: 25481 RVA: 0x00020647 File Offset: 0x0001E847
		public string GetPlayStoreUrl()
		{
			return null;
		}

		// Token: 0x04003957 RID: 14679
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003958 RID: 14680
		private int _softUpdateShownCount;
	}
}
