using System;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.Serialization
{
	// Token: 0x02000076 RID: 118
	public class EditorBottleCollectionConverter : JsonConverter
	{
		// Token: 0x06000228 RID: 552 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002990 File Offset: 0x00000B90
		public override bool CanConvert(Type objectType)
		{
			return false;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002993 File Offset: 0x00000B93
		private JObject GetCellJson(EditorCell cell, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002996 File Offset: 0x00000B96
		private void AddItemToJObject(EditorAItem item, JObject itemJson, JsonSerializer serializer)
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00002998 File Offset: 0x00000B98
		private JObject GetJsonForBlockers(EditorAItem item, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000299B File Offset: 0x00000B9B
		private void TryAddBlockers(JObject jObject, EditorBottleItem bottleItem, JsonSerializer serializer)
		{
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000299D File Offset: 0x00000B9D
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}
	}
}
