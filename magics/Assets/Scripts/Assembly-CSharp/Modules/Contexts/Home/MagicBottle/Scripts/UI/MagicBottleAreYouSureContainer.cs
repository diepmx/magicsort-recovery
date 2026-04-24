using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000942 RID: 2370
	public class MagicBottleAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x06004F20 RID: 20256 RVA: 0x00019CBC File Offset: 0x00017EBC
		public override void Initialize()
		{
		}

		// Token: 0x06004F21 RID: 20257 RVA: 0x00019CBE File Offset: 0x00017EBE
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06004F22 RID: 20258 RVA: 0x00019CC1 File Offset: 0x00017EC1
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x00019CC4 File Offset: 0x00017EC4
		public override void Hide()
		{
		}

		// Token: 0x04002D7B RID: 11643
		private MagicBottleService _magicBottleService;
	}
}
