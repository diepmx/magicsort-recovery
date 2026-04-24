using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B9 RID: 441
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		// Token: 0x06000AD1 RID: 2769 RVA: 0x00004629 File Offset: 0x00002829
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0000462B File Offset: 0x0000282B
		public void OnAfterDeserialize()
		{
		}

		// Token: 0x040005AC RID: 1452
		[SerializeField]
		private List<TKey> keys;

		// Token: 0x040005AD RID: 1453
		[SerializeField]
		private List<TValue> values;
	}
}
