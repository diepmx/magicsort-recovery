using System;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.DI.Install
{
	// Token: 0x02000140 RID: 320
	[RequireComponent(typeof(SceneContext))]
	[DefaultExecutionOrder(-30000)]
	public abstract class MonoInstaller : MonoBehaviour, IInstaller
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00003CCC File Offset: 0x00001ECC
		public SceneContext SceneContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00003CCF File Offset: 0x00001ECF
		public Container Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007C9 RID: 1993
		public abstract void Install();

		// Token: 0x060007CA RID: 1994
		public abstract void OnInstallComplete();

		// Token: 0x060007CB RID: 1995 RVA: 0x00003CD2 File Offset: 0x00001ED2
		public void Awake()
		{
		}

		// Token: 0x060007CC RID: 1996
		public abstract void Dispose();

		// Token: 0x04000433 RID: 1075
		private SceneContext _sceneContext;
	}
}
