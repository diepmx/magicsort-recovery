using System;
using JetBrains.Annotations;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x02000767 RID: 1895
	[Serializable]
	public class WelcomeBackDataModel
	{
		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x00013AB6 File Offset: 0x00011CB6
		// (set) Token: 0x06003BC1 RID: 15297 RVA: 0x00013ABE File Offset: 0x00011CBE
		[CanBeNull]
		public WelcomeBackPackage WelcomeBack { get; set; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x00013AC7 File Offset: 0x00011CC7
		// (set) Token: 0x06003BC3 RID: 15299 RVA: 0x00013ACF File Offset: 0x00011CCF
		public WelcomeBackSyncableDataModel WelcomeBackSyncableDataModel { get; set; }
	}
}
