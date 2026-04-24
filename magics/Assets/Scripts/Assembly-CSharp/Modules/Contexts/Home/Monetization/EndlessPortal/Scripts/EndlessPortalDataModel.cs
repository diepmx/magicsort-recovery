using System;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F4 RID: 2036
	[Serializable]
	public class EndlessPortalDataModel
	{
		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060040C9 RID: 16585 RVA: 0x00015485 File Offset: 0x00013685
		// (set) Token: 0x060040CA RID: 16586 RVA: 0x0001548D File Offset: 0x0001368D
		public EndlessPortalSyncableDataModel EndlessPortalSyncableDataModel { get; set; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060040CB RID: 16587 RVA: 0x00015496 File Offset: 0x00013696
		// (set) Token: 0x060040CC RID: 16588 RVA: 0x0001549E File Offset: 0x0001369E
		public bool ForceShownAtEventStart { get; set; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060040CD RID: 16589 RVA: 0x000154A7 File Offset: 0x000136A7
		// (set) Token: 0x060040CE RID: 16590 RVA: 0x000154AF File Offset: 0x000136AF
		public EndlessPortalResponse EndlessPortalResponse { get; set; }
	}
}
