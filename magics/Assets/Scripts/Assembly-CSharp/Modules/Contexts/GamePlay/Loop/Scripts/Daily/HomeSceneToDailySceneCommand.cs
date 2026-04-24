using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000388 RID: 904
	public class HomeSceneToDailySceneCommand : ICommand
	{
		// Token: 0x0600136A RID: 4970 RVA: 0x00006E3D File Offset: 0x0000503D
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00006E40 File Offset: 0x00005040
		public void Dispose()
		{
		}

		// Token: 0x04000A58 RID: 2648
		private const string _sceneName = "DailyScene";
	}
}
