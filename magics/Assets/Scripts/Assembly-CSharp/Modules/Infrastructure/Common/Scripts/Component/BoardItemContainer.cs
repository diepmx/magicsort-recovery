using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002B7 RID: 695
	public class BoardItemContainer : MonoBehaviour, ISerializationCallbackReceiver
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00005016 File Offset: 0x00003216
		private JsonSerializerSettings SerializerSettings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00005019 File Offset: 0x00003219
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0000501B File Offset: 0x0000321B
		public void OnAfterDeserialize()
		{
		}

		// Token: 0x040005F0 RID: 1520
		public string SerializedContent;

		// Token: 0x040005F1 RID: 1521
		public List<UnityObjectKeyValue> UnityObjectKeyValues;
	}
}
