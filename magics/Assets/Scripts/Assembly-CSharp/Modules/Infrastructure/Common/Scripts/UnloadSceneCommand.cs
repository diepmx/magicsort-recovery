using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001C2 RID: 450
	public class UnloadSceneCommand : ICommand
	{
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x000046A1 File Offset: 0x000028A1
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x000046A9 File Offset: 0x000028A9
		public string SceneName { get; set; }

		// Token: 0x06000AF3 RID: 2803 RVA: 0x000046B2 File Offset: 0x000028B2
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x000046B5 File Offset: 0x000028B5
		public void Dispose()
		{
		}
	}
}
