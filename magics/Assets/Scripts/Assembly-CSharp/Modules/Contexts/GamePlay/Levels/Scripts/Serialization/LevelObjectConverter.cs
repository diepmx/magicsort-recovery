using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x0200039A RID: 922
	public class LevelObjectConverter : JsonConverter
	{
		// Token: 0x06001413 RID: 5139 RVA: 0x00007189 File Offset: 0x00005389
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0000718C File Offset: 0x0000538C
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0000718F File Offset: 0x0000538F
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}
	}
}
