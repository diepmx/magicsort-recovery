using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x02000138 RID: 312
	public class TestService4Imp : ITestService4
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00003C81 File Offset: 0x00001E81
		public ITestService3 TestService3
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00003C84 File Offset: 0x00001E84
		public void DoStaff()
		{
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00003C86 File Offset: 0x00001E86
		public void DoStuff()
		{
		}

		// Token: 0x0400042F RID: 1071
		[Inject]
		private ITestService3 _testService3;
	}
}
