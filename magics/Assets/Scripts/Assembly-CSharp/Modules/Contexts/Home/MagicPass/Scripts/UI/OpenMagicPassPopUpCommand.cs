using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000913 RID: 2323
	public class OpenMagicPassPopUpCommand : ICommand
	{
		// Token: 0x06004D4C RID: 19788 RVA: 0x000193ED File Offset: 0x000175ED
		public OpenMagicPassPopUpCommand(MagicPassPopUpImpressionSource source)
		{
		}

		// Token: 0x06004D4D RID: 19789 RVA: 0x000193F5 File Offset: 0x000175F5
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004D4E RID: 19790 RVA: 0x000193F8 File Offset: 0x000175F8
		public void Dispose()
		{
		}

		// Token: 0x04002C8F RID: 11407
		private readonly MagicPassPopUpImpressionSource _source;
	}
}
