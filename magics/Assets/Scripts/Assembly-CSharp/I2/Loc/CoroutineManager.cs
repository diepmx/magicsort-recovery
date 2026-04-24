using System;
using System.Collections;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C66 RID: 3174
	public class CoroutineManager : MonoBehaviour
	{
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06006FD0 RID: 28624 RVA: 0x00023AEB File Offset: 0x00021CEB
		private static CoroutineManager pInstance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006FD1 RID: 28625 RVA: 0x00023AEE File Offset: 0x00021CEE
		private void Awake()
		{
		}

		// Token: 0x06006FD2 RID: 28626 RVA: 0x00023AF0 File Offset: 0x00021CF0
		public static Coroutine Start(IEnumerator coroutine)
		{
			return null;
		}

		// Token: 0x04003F9C RID: 16284
		private static CoroutineManager mInstance;
	}
}
