using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common
{
	// Token: 0x02000417 RID: 1047
	public class ItemModelConverter : JsonConverter
	{
		// Token: 0x06001988 RID: 6536 RVA: 0x00008BE5 File Offset: 0x00006DE5
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x00008BE8 File Offset: 0x00006DE8
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00008BEA File Offset: 0x00006DEA
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
