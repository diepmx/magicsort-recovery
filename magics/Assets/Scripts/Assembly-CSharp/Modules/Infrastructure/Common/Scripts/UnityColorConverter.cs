using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BE RID: 446
	public class UnityColorConverter : JsonConverter
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x00004669 File Offset: 0x00002869
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0000466C File Offset: 0x0000286C
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0000466E File Offset: 0x0000286E
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
