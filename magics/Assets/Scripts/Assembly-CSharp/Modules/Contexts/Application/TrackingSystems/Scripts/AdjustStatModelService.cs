using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B59 RID: 2905
	public class AdjustStatModelService
	{
		// Token: 0x060063E4 RID: 25572 RVA: 0x00020812 File Offset: 0x0001EA12
		public AdjustStatModelService(RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x060063E5 RID: 25573 RVA: 0x0002081A File Offset: 0x0001EA1A
		public string GetEventTokenByLevel(int level)
		{
			return null;
		}

		// Token: 0x060063E6 RID: 25574 RVA: 0x0002081D File Offset: 0x0001EA1D
		public string GetEventTokenByIAPId(string productId)
		{
			return null;
		}

		// Token: 0x040039C0 RID: 14784
		private RemoteConfigs _remoteConfigs;
	}
}
