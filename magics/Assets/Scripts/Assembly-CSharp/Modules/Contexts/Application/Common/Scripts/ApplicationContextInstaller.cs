using System;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000BFB RID: 3067
	public class ApplicationContextInstaller : MonoBehaviour
	{
		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06006C30 RID: 27696 RVA: 0x00022C12 File Offset: 0x00020E12
		private Container Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006C31 RID: 27697 RVA: 0x00022C15 File Offset: 0x00020E15
		public void Start()
		{
		}

		// Token: 0x06006C32 RID: 27698 RVA: 0x00022C17 File Offset: 0x00020E17
		private void SetDefaultJsonConvertDefaultSetting()
		{
		}

		// Token: 0x04003DCD RID: 15821
		[SerializeField]
		private SceneContext _sceneContext;

		// Token: 0x04003DCE RID: 15822
		[SerializeField]
		public ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
