using System;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x02000960 RID: 2400
	public interface IJourneyItemViewModel
	{
		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06005007 RID: 20487
		// (set) Token: 0x06005008 RID: 20488
		int Level { get; set; }

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06005009 RID: 20489
		// (set) Token: 0x0600500A RID: 20490
		bool IsClaimed { get; set; }
	}
}
