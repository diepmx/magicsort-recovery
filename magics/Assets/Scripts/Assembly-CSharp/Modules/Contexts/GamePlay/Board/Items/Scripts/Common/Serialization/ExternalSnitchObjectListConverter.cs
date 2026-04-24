using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Common.Serialization
{
	// Token: 0x0200047B RID: 1147
	public class ExternalSnitchObjectListConverter : JsonConverter
	{
		// Token: 0x06001F00 RID: 7936 RVA: 0x0000A8AD File Offset: 0x00008AAD
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0000A8B2 File Offset: 0x00008AB2
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
