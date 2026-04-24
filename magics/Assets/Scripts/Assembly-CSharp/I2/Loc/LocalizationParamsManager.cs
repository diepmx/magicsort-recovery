using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C6B RID: 3179
	public class LocalizationParamsManager : MonoBehaviour, ILocalizationParamsManager
	{
		// Token: 0x06006FEA RID: 28650 RVA: 0x00023B4A File Offset: 0x00021D4A
		public string GetParameterValue(string ParamName)
		{
			return null;
		}

		// Token: 0x06006FEB RID: 28651 RVA: 0x00023B4D File Offset: 0x00021D4D
		public void SetParameterValue(string ParamName, string ParamValue, bool localize = true)
		{
		}

		// Token: 0x06006FEC RID: 28652 RVA: 0x00023B4F File Offset: 0x00021D4F
		public void OnLocalize()
		{
		}

		// Token: 0x06006FED RID: 28653 RVA: 0x00023B51 File Offset: 0x00021D51
		public virtual void OnEnable()
		{
		}

		// Token: 0x06006FEE RID: 28654 RVA: 0x00023B53 File Offset: 0x00021D53
		public void DoAutoRegister()
		{
		}

		// Token: 0x06006FEF RID: 28655 RVA: 0x00023B55 File Offset: 0x00021D55
		public void OnDisable()
		{
		}

		// Token: 0x04003FA1 RID: 16289
		[SerializeField]
		public List<LocalizationParamsManager.ParamValue> _Params;

		// Token: 0x04003FA2 RID: 16290
		public bool _IsGlobalManager;

		// Token: 0x02001278 RID: 4728
		[Serializable]
		public struct ParamValue
		{
			// Token: 0x04005577 RID: 21879
			public string Name;

			// Token: 0x04005578 RID: 21880
			public string Value;
		}
	}
}
