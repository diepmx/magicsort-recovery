using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Common.Serialization
{
	// Token: 0x0200047A RID: 1146
	public class BottleItemModelListConverter : JsonConverter
	{
		// Token: 0x06001EFC RID: 7932 RVA: 0x0000A89D File Offset: 0x00008A9D
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0000A8A0 File Offset: 0x00008AA0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x0000A8A2 File Offset: 0x00008AA2
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
