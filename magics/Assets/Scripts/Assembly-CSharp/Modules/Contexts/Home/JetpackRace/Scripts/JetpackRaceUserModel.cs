using System;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009A8 RID: 2472
	[Serializable]
	public class JetpackRaceUserModel
	{
		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06005326 RID: 21286 RVA: 0x0001B230 File Offset: 0x00019430
		// (set) Token: 0x06005327 RID: 21287 RVA: 0x0001B238 File Offset: 0x00019438
		public string PublicID { get; set; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06005328 RID: 21288 RVA: 0x0001B241 File Offset: 0x00019441
		// (set) Token: 0x06005329 RID: 21289 RVA: 0x0001B249 File Offset: 0x00019449
		public string Nickname { get; set; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x0600532A RID: 21290 RVA: 0x0001B252 File Offset: 0x00019452
		// (set) Token: 0x0600532B RID: 21291 RVA: 0x0001B25A File Offset: 0x0001945A
		public int Score { get; set; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x0001B263 File Offset: 0x00019463
		// (set) Token: 0x0600532D RID: 21293 RVA: 0x0001B26B File Offset: 0x0001946B
		public int Rank { get; set; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x0600532E RID: 21294 RVA: 0x0001B274 File Offset: 0x00019474
		// (set) Token: 0x0600532F RID: 21295 RVA: 0x0001B27C File Offset: 0x0001947C
		public bool IsMe { get; set; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x0001B285 File Offset: 0x00019485
		// (set) Token: 0x06005331 RID: 21297 RVA: 0x0001B28D File Offset: 0x0001948D
		public bool IsBot { get; set; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06005332 RID: 21298 RVA: 0x0001B296 File Offset: 0x00019496
		// (set) Token: 0x06005333 RID: 21299 RVA: 0x0001B29E File Offset: 0x0001949E
		public string ImageUrl { get; set; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06005334 RID: 21300 RVA: 0x0001B2A7 File Offset: 0x000194A7
		// (set) Token: 0x06005335 RID: 21301 RVA: 0x0001B2AF File Offset: 0x000194AF
		public string ImageID { get; set; }
	}
}
