using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C6E RID: 3182
	public class RegisterGlobalParameters : MonoBehaviour, ILocalizationParamsManager
	{
		// Token: 0x06006FFA RID: 28666 RVA: 0x00023B9B File Offset: 0x00021D9B
		public virtual void OnEnable()
		{
		}

		// Token: 0x06006FFB RID: 28667 RVA: 0x00023B9D File Offset: 0x00021D9D
		public virtual void OnDisable()
		{
		}

		// Token: 0x06006FFC RID: 28668 RVA: 0x00023B9F File Offset: 0x00021D9F
		public virtual string GetParameterValue(string ParamName)
		{
			return null;
		}
	}
}
