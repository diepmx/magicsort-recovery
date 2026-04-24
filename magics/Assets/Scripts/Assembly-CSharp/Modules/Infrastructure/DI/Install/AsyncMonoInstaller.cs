using System;
using System.Threading.Tasks;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.DI.Install
{
	// Token: 0x0200013D RID: 317
	public abstract class AsyncMonoInstaller : MonoBehaviour, IAsyncInstaller
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00003CBA File Offset: 0x00001EBA
		public SceneContext SceneContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00003CBD File Offset: 0x00001EBD
		public Container Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007BF RID: 1983
		public abstract Task InstallAsync();

		// Token: 0x060007C0 RID: 1984
		public abstract Task OnInstallComplete();

		// Token: 0x060007C1 RID: 1985
		public abstract void OnGameObjectResolutionEnd();

		// Token: 0x060007C2 RID: 1986 RVA: 0x00003CC0 File Offset: 0x00001EC0
		public void Awake()
		{
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00003CC2 File Offset: 0x00001EC2
		private void ResolveAllGameObjectsInScene()
		{
		}

		// Token: 0x04000432 RID: 1074
		private SceneContext _sceneContext;
	}
}
