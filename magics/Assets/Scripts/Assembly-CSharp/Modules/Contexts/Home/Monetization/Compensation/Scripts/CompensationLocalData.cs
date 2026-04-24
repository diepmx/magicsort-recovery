using System;
using JetBrains.Annotations;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000812 RID: 2066
	[Serializable]
	public class CompensationLocalData
	{
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06004269 RID: 17001 RVA: 0x00015E34 File Offset: 0x00014034
		// (set) Token: 0x0600426A RID: 17002 RVA: 0x00015E3C File Offset: 0x0001403C
		[CanBeNull]
		public CompensationPackage Compensation { get; set; }
	}
}
