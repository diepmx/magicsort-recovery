using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x02000139 RID: 313
	public class TestService5Imp : ITestService5
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00003C90 File Offset: 0x00001E90
		public ITestService6 TestService6
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00003C93 File Offset: 0x00001E93
		public void DoStaff()
		{
		}

		// Token: 0x04000430 RID: 1072
		[Inject(Id = "testService6v1")]
		private ITestService6 _testService6;
	}
}
