using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using UnityEngine.SceneManagement;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B5 RID: 437
	public class LoadSceneCommand : ICommand
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0000459F File Offset: 0x0000279F
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x000045A7 File Offset: 0x000027A7
		public bool IsAdditive { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x000045B0 File Offset: 0x000027B0
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x000045B8 File Offset: 0x000027B8
		public bool IsAsync { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000045C1 File Offset: 0x000027C1
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x000045C9 File Offset: 0x000027C9
		public string SceneName { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x000045D2 File Offset: 0x000027D2
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x000045DA File Offset: 0x000027DA
		public bool StartActive { get; set; }

		// Token: 0x06000ABB RID: 2747 RVA: 0x000045E3 File Offset: 0x000027E3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x000045E6 File Offset: 0x000027E6
		private void SceneLoaded(Scene scene, LoadSceneMode arg1)
		{
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x000045E8 File Offset: 0x000027E8
		public void Dispose()
		{
		}

		// Token: 0x0400059E RID: 1438
		private bool _isLoaded;
	}
}
