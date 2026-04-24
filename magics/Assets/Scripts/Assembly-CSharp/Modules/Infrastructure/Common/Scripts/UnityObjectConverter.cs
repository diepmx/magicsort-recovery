using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BF RID: 447
	public class UnityObjectConverter : JsonConverter
	{
		// Token: 0x06000AE8 RID: 2792 RVA: 0x00004679 File Offset: 0x00002879
		public UnityObjectConverter(List<UnityObjectKeyValue> unityObjectKeyValues)
		{
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00004681 File Offset: 0x00002881
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00004683 File Offset: 0x00002883
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00004686 File Offset: 0x00002886
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x040005B2 RID: 1458
		private List<UnityObjectKeyValue> _unityObjectKeyValues;
	}
}
