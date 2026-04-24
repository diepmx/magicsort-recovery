using System;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.DI.Tests
{
	// Token: 0x02000134 RID: 308
	public class TestMono1 : MonoBehaviour
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00003C4F File Offset: 0x00001E4F
		public ITestService1 TestService1
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00003C52 File Offset: 0x00001E52
		public ITestService2 TestService2
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400042B RID: 1067
		[Inject]
		private ITestService1 _testService1;

		// Token: 0x0400042C RID: 1068
		[Inject]
		private ITestService2 _testService2;
	}
}
