using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C38 RID: 3128
	[Serializable]
	public class EventCallback
	{
		// Token: 0x06006E0E RID: 28174 RVA: 0x00023573 File Offset: 0x00021773
		public void Execute(UnityEngine.Object Sender = null)
		{
		}

		// Token: 0x06006E0F RID: 28175 RVA: 0x00023575 File Offset: 0x00021775
		public bool HasCallback()
		{
			return false;
		}

		// Token: 0x04003EDA RID: 16090
		public MonoBehaviour Target;

		// Token: 0x04003EDB RID: 16091
		public string MethodName;
	}
}
