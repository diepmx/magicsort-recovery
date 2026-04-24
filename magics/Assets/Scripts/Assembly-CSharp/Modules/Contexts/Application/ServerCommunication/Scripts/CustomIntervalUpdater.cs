using System;
using Modules.Contexts.Application.ServerCommunication.Scripts.Login;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B66 RID: 2918
	public class CustomIntervalUpdater : IService, IInitializable, IDisposable
	{
		// Token: 0x0600641D RID: 25629 RVA: 0x000208F5 File Offset: 0x0001EAF5
		public CustomIntervalUpdater(LoginService loginService, CustomUpdater customUpdater, ServerCommunicationModelService serverCommunicationModelService)
		{
		}

		// Token: 0x0600641E RID: 25630 RVA: 0x000208FD File Offset: 0x0001EAFD
		public void CommunicateWithBackend()
		{
		}

		// Token: 0x0600641F RID: 25631 RVA: 0x000208FF File Offset: 0x0001EAFF
		public void Initialize()
		{
		}

		// Token: 0x06006420 RID: 25632 RVA: 0x00020901 File Offset: 0x0001EB01
		public void Dispose()
		{
		}

		// Token: 0x04003A52 RID: 14930
		private LoginService _loginService;

		// Token: 0x04003A53 RID: 14931
		private CustomUpdater _customUpdater;

		// Token: 0x04003A54 RID: 14932
		private ServerCommunicationModelService _serverCommunicationModelService;

		// Token: 0x04003A55 RID: 14933
		private bool _isInitialized;
	}
}
