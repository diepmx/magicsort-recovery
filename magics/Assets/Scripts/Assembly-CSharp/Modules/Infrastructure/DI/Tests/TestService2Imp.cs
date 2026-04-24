using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x02000136 RID: 310
	public class TestService2Imp : ITestService2
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00003C67 File Offset: 0x00001E67
		public ITestService1 TestService1
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00003C6A File Offset: 0x00001E6A
		public void DoStaff()
		{
		}

		// Token: 0x0400042D RID: 1069
		[Inject]
		private ITestService1 _testService1;
	}
}
