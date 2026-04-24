using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C09 RID: 3081
	public class BootstrapApplicationContextCommand : ICommand
	{
		// Token: 0x06006C83 RID: 27779 RVA: 0x00022D06 File Offset: 0x00020F06
		public BootstrapApplicationContextCommand(ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C84 RID: 27780 RVA: 0x00022D0E File Offset: 0x00020F0E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C85 RID: 27781 RVA: 0x00022D11 File Offset: 0x00020F11
		private void SendAndroidNetworkInfoEvent()
		{
		}

		// Token: 0x06006C86 RID: 27782 RVA: 0x00022D13 File Offset: 0x00020F13
		private void SendAndroidBatteryInfoEvent()
		{
		}

		// Token: 0x06006C87 RID: 27783 RVA: 0x00022D15 File Offset: 0x00020F15
		public void Dispose()
		{
		}

		// Token: 0x04003E0E RID: 15886
		private ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
