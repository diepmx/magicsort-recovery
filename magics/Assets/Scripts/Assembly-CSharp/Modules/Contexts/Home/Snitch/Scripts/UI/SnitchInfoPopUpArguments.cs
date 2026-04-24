using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000660 RID: 1632
	public class SnitchInfoPopUpArguments : PopUpArguments
	{
		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x060030DE RID: 12510 RVA: 0x00010155 File Offset: 0x0000E355
		// (set) Token: 0x060030DF RID: 12511 RVA: 0x0001015D File Offset: 0x0000E35D
		public SnitchInfoPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x060030E0 RID: 12512 RVA: 0x00010166 File Offset: 0x0000E366
		public SnitchInfoPopUpArguments(SnitchInfoPopUpImpressionSource impressionSource)
		{
		}
	}
}
