using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001C1 RID: 449
	public class UnityVector3Converter : JsonConverter
	{
		// Token: 0x06000AED RID: 2797 RVA: 0x00004691 File Offset: 0x00002891
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00004694 File Offset: 0x00002894
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00004696 File Offset: 0x00002896
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
