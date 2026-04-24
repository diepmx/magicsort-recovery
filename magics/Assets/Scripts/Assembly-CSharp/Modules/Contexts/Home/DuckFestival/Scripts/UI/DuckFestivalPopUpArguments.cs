using System;
using Modules.Contexts.Home.DuckFestival.Scripts.Commands;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A26 RID: 2598
	public class DuckFestivalPopUpArguments : PopUpArguments
	{
		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x060057EB RID: 22507 RVA: 0x0001CBCF File Offset: 0x0001ADCF
		// (set) Token: 0x060057EC RID: 22508 RVA: 0x0001CBD7 File Offset: 0x0001ADD7
		public bool ShouldForceShowIncreaseProgressAnimation { get; set; }

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x060057ED RID: 22509 RVA: 0x0001CBE0 File Offset: 0x0001ADE0
		// (set) Token: 0x060057EE RID: 22510 RVA: 0x0001CBE8 File Offset: 0x0001ADE8
		public bool IsClaimScreen { get; set; }

		// Token: 0x060057EF RID: 22511 RVA: 0x0001CBF1 File Offset: 0x0001ADF1
		public DuckFestivalPopUpArguments(DuckFestivalPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x04003248 RID: 12872
		public DuckFestivalPopUpImpressionSource ImpressionSource;
	}
}
