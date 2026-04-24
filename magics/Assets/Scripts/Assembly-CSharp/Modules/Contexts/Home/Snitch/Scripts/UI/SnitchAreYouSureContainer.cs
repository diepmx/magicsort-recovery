using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x0200065D RID: 1629
	public class SnitchAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x060030D5 RID: 12501 RVA: 0x00010135 File Offset: 0x0000E335
		public override void Initialize()
		{
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x00010137 File Offset: 0x0000E337
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x0001013A File Offset: 0x0000E33A
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x0001013D File Offset: 0x0000E33D
		public override void Hide()
		{
		}

		// Token: 0x04001BAE RID: 7086
		private SnitchService _snitchService;
	}
}
