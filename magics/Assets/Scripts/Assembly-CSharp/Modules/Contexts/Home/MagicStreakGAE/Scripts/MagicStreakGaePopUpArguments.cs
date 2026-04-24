using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D0 RID: 2256
	public class MagicStreakGaePopUpArguments : PopUpArguments
	{
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06004A36 RID: 18998 RVA: 0x0001851F File Offset: 0x0001671F
		// (set) Token: 0x06004A37 RID: 18999 RVA: 0x00018527 File Offset: 0x00016727
		public MagicStreakGaeViewCache MagicStreakGaeViewCache { get; private set; }

		// Token: 0x06004A38 RID: 19000 RVA: 0x00018530 File Offset: 0x00016730
		public MagicStreakGaePopUpArguments(MagicStreakGaeViewCache magicStreakGaeViewCache)
		{
		}
	}
}
