using System;
using Modules.Infrastructure.Common.Scripts.Component;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Common.Serialization
{
	// Token: 0x02000479 RID: 1145
	public class BottleCollectionConverter : JsonConverter
	{
		// Token: 0x06001EF7 RID: 7927 RVA: 0x0000A88B File Offset: 0x00008A8B
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0000A88E File Offset: 0x00008A8E
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x0000A891 File Offset: 0x00008A91
		private void AddItemToJObject(AItem item, JObject itemJson, JsonSerializer serializer)
		{
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0000A893 File Offset: 0x00008A93
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}
	}
}
