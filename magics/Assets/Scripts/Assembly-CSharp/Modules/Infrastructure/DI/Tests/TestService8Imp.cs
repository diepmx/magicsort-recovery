using System;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x0200013C RID: 316
	public class TestService8Imp : ITestService8
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00003CAF File Offset: 0x00001EAF
		public ITestService7 TestService7
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00003CB2 File Offset: 0x00001EB2
		public TestService8Imp(ITestService7 testService7)
		{
		}

		// Token: 0x04000431 RID: 1073
		private ITestService7 _testService7;
	}
}
