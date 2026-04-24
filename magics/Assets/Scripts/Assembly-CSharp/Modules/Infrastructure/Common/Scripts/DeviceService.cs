using System;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B1 RID: 433
	public class DeviceService : IService, IInitializable, IDisposable
	{
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00004556 File Offset: 0x00002756
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0000455E File Offset: 0x0000275E
		public bool IsTallDevice { get; private set; }

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00004567 File Offset: 0x00002767
		public void Initialize()
		{
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00004569 File Offset: 0x00002769
		public void Dispose()
		{
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0000456B File Offset: 0x0000276B
		private bool IsTallDeviceModel(string deviceModel)
		{
			return false;
		}

		// Token: 0x04000599 RID: 1433
		private readonly string[] _tallDeviceModels;
	}
}
