using System;

namespace Modules.Infrastructure.DI.Injection
{
	// Token: 0x0200014A RID: 330
	[AttributeUsage(AttributeTargets.All)]
	public class InjectAttribute : Attribute
	{
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00003D59 File Offset: 0x00001F59
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00003D61 File Offset: 0x00001F61
		public string Id { get; set; }
	}
}
