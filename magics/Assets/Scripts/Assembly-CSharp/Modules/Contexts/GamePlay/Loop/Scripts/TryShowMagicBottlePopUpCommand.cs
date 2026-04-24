using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Home.MagicBottle.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035C RID: 860
	public class TryShowMagicBottlePopUpCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x00006AF0 File Offset: 0x00004CF0
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x00006AF3 File Offset: 0x00004CF3
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x00006AFB File Offset: 0x00004CFB
		public bool IsShowed { get; set; }

		// Token: 0x06001280 RID: 4736 RVA: 0x00006B04 File Offset: 0x00004D04
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00006B06 File Offset: 0x00004D06
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00006B09 File Offset: 0x00004D09
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00006B0C File Offset: 0x00004D0C
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00006B0F File Offset: 0x00004D0F
		public void Dispose()
		{
		}

		// Token: 0x04000A19 RID: 2585
		private MagicBottleService _magicBottleService;

		// Token: 0x04000A1A RID: 2586
		private IPopUpService _popUpService;
	}
}
