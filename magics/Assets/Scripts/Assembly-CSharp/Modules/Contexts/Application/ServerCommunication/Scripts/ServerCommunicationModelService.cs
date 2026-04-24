using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B73 RID: 2931
	public class ServerCommunicationModelService
	{
		// Token: 0x06006454 RID: 25684 RVA: 0x000209E0 File Offset: 0x0001EBE0
		public ServerCommunicationModelService(RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06006455 RID: 25685 RVA: 0x000209E8 File Offset: 0x0001EBE8
		public int GetCommunicationIntervalInSeconds()
		{
			return 0;
		}

		// Token: 0x04003A6F RID: 14959
		private RemoteConfigs _remoteConfigs;
	}
}
