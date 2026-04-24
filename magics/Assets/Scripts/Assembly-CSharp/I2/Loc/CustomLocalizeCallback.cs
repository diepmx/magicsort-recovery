using System;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc
{
	// Token: 0x02000C67 RID: 3175
	[AddComponentMenu("I2/Localization/I2 Localize Callback")]
	public class CustomLocalizeCallback : MonoBehaviour
	{
		// Token: 0x06006FD4 RID: 28628 RVA: 0x00023AFB File Offset: 0x00021CFB
		public void OnEnable()
		{
		}

		// Token: 0x06006FD5 RID: 28629 RVA: 0x00023AFD File Offset: 0x00021CFD
		public void OnDisable()
		{
		}

		// Token: 0x06006FD6 RID: 28630 RVA: 0x00023AFF File Offset: 0x00021CFF
		public void OnLocalize()
		{
		}

		// Token: 0x04003F9D RID: 16285
		public UnityEvent _OnLocalize;
	}
}
