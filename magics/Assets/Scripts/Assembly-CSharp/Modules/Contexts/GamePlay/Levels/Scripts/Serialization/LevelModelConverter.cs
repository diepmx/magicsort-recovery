using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000399 RID: 921
	public class LevelModelConverter : JsonConverter
	{
		// Token: 0x0600140F RID: 5135 RVA: 0x00007179 File Offset: 0x00005379
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0000717C File Offset: 0x0000537C
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0000717E File Offset: 0x0000537E
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
