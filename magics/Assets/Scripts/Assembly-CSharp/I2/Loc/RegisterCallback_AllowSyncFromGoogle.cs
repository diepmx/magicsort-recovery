using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C6D RID: 3181
	public class RegisterCallback_AllowSyncFromGoogle : MonoBehaviour
	{
		// Token: 0x06006FF5 RID: 28661 RVA: 0x00023B8A File Offset: 0x00021D8A
		public void Awake()
		{
		}

		// Token: 0x06006FF6 RID: 28662 RVA: 0x00023B8C File Offset: 0x00021D8C
		public void OnEnable()
		{
		}

		// Token: 0x06006FF7 RID: 28663 RVA: 0x00023B8E File Offset: 0x00021D8E
		public void OnDisable()
		{
		}

		// Token: 0x06006FF8 RID: 28664 RVA: 0x00023B90 File Offset: 0x00021D90
		public virtual bool AllowSyncFromGoogle(LanguageSourceData Source)
		{
			return false;
		}
	}
}
