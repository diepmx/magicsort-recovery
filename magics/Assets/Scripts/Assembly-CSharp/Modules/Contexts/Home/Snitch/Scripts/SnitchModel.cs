using System;

namespace Modules.Contexts.Home.Snitch.Scripts
{
	// Token: 0x02000658 RID: 1624
	public class SnitchModel
	{
		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x0000FFD2 File Offset: 0x0000E1D2
		// (set) Token: 0x06003083 RID: 12419 RVA: 0x0000FFDA File Offset: 0x0000E1DA
		public int Progress { get; set; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0000FFE3 File Offset: 0x0000E1E3
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x0000FFEB File Offset: 0x0000E1EB
		public int LastSeenLobbyButtonProgress { get; set; }

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		public bool IsInfoPopUpIntroduced { get; set; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x00010005 File Offset: 0x0000E205
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x0001000D File Offset: 0x0000E20D
		public bool IsLevelTutorialIntroduced { get; set; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x00010016 File Offset: 0x0000E216
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x0001001E File Offset: 0x0000E21E
		public bool EventShownInLifeTime { get; set; }
	}
}
