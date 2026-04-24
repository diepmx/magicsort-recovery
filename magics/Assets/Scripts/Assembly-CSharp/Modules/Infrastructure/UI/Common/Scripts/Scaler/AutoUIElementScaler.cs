using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scaler
{
	// Token: 0x02000180 RID: 384
	public class AutoUIElementScaler : MonoBehaviour
	{
		// Token: 0x06000980 RID: 2432 RVA: 0x000041AC File Offset: 0x000023AC
		public void Awake()
		{
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x000041AE File Offset: 0x000023AE
		public void Start()
		{
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000041B0 File Offset: 0x000023B0
		public void ScaleAllElementScalers()
		{
		}

		// Token: 0x04000504 RID: 1284
		[SerializeField]
		private List<UIElementScaler> _uiElementScalers;

		// Token: 0x04000505 RID: 1285
		[SerializeField]
		private bool _initializeOnAwake;

		// Token: 0x04000506 RID: 1286
		[SerializeField]
		private bool _initailizeOnStart;
	}
}
