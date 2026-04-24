using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C11 RID: 3089
	public class TryShowTermsAndConditions : ICommand
	{
		// Token: 0x06006C9D RID: 27805 RVA: 0x00022D72 File Offset: 0x00020F72
		public TryShowTermsAndConditions(Container container, ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C9E RID: 27806 RVA: 0x00022D7A File Offset: 0x00020F7A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C9F RID: 27807 RVA: 0x00022D7D File Offset: 0x00020F7D
		public void Dispose()
		{
		}

		// Token: 0x04003E1B RID: 15899
		private Container _container;

		// Token: 0x04003E1C RID: 15900
		private ApplicationContextMonoReferences _applicationContextMonoReferences;

		// Token: 0x04003E1D RID: 15901
		private string _acceptedTermsAndConditionsKey;
	}
}
