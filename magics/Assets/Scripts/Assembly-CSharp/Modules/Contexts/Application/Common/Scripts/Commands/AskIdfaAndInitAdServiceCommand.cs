using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Infrastructure.Utils.LegalUtils.Scripts;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C08 RID: 3080
	public class AskIdfaAndInitAdServiceCommand
	{
		// Token: 0x06006C81 RID: 27777 RVA: 0x00022CFB File Offset: 0x00020EFB
		public AskIdfaAndInitAdServiceCommand(IdfaService idfaService, AdService adService, bool hasUserConsent)
		{
		}

		// Token: 0x06006C82 RID: 27778 RVA: 0x00022D03 File Offset: 0x00020F03
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04003E0B RID: 15883
		private IdfaService _idfaService;

		// Token: 0x04003E0C RID: 15884
		private AdService _adService;

		// Token: 0x04003E0D RID: 15885
		private bool _hasUserConsent;
	}
}
