using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x02000137 RID: 311
	public class TestService3Imp : ITestService3
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00003C74 File Offset: 0x00001E74
		public ITestService4 TestService4
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00003C77 File Offset: 0x00001E77
		public void DoStaff()
		{
		}

		// Token: 0x0400042E RID: 1070
		[Inject]
		private ITestService4 _testService4;
	}
}
