using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Cell
{
	// Token: 0x020003B7 RID: 951
	public class CellModelConverter : JsonConverter
	{
		// Token: 0x06001520 RID: 5408 RVA: 0x000076F5 File Offset: 0x000058F5
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x000076F8 File Offset: 0x000058F8
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x000076FA File Offset: 0x000058FA
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
