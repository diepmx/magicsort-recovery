using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000912 RID: 2322
	public class MagicPassPopUpArguments : PopUpArguments
	{
		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x000193D4 File Offset: 0x000175D4
		// (set) Token: 0x06004D4A RID: 19786 RVA: 0x000193DC File Offset: 0x000175DC
		public MagicPassPopUpImpressionSource Source { get; set; }

		// Token: 0x06004D4B RID: 19787 RVA: 0x000193E5 File Offset: 0x000175E5
		public MagicPassPopUpArguments(MagicPassPopUpImpressionSource source)
		{
		}
	}
}
