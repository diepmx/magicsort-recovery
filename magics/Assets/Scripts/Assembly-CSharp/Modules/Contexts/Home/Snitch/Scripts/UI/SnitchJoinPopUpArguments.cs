using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000663 RID: 1635
	public class SnitchJoinPopUpArguments : PopUpArguments
	{
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x0001018D File Offset: 0x0000E38D
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x00010195 File Offset: 0x0000E395
		public SnitchJoinPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x060030EE RID: 12526 RVA: 0x0001019E File Offset: 0x0000E39E
		public SnitchJoinPopUpArguments(SnitchJoinPopUpImpressionSource impressionSource)
		{
		}
	}
}
