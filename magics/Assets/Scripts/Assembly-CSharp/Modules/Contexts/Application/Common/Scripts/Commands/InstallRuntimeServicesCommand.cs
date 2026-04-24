using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C0D RID: 3085
	public class InstallRuntimeServicesCommand : ICommand
	{
		// Token: 0x06006C91 RID: 27793 RVA: 0x00022D3E File Offset: 0x00020F3E
		public InstallRuntimeServicesCommand(Container container, ApplicationContextMonoReferences applicationContextMonoReferences, HttpProxy httpProxyLogin, IPlayerService playerService)
		{
		}

		// Token: 0x06006C92 RID: 27794 RVA: 0x00022D46 File Offset: 0x00020F46
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C93 RID: 27795 RVA: 0x00022D49 File Offset: 0x00020F49
		public void Dispose()
		{
		}

		// Token: 0x04003E13 RID: 15891
		private Container _container;

		// Token: 0x04003E14 RID: 15892
		private ApplicationContextMonoReferences _applicationContextMonoReferences;

		// Token: 0x04003E15 RID: 15893
		private HttpProxy _httpProxyLogin;

		// Token: 0x04003E16 RID: 15894
		private IPlayerService _playerService;
	}
}
