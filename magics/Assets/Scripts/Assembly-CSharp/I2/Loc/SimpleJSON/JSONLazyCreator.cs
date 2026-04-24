using System;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x02000C80 RID: 3200
	internal class JSONLazyCreator : JSONNode
	{
		// Token: 0x0600707F RID: 28799 RVA: 0x00023D65 File Offset: 0x00021F65
		public JSONLazyCreator(JSONNode aNode)
		{
		}

		// Token: 0x06007080 RID: 28800 RVA: 0x00023D6D File Offset: 0x00021F6D
		public JSONLazyCreator(JSONNode aNode, string aKey)
		{
		}

		// Token: 0x06007081 RID: 28801 RVA: 0x00023D75 File Offset: 0x00021F75
		private void Set(JSONNode aVal)
		{
		}

		// Token: 0x170014BA RID: 5306
		public override JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014BB RID: 5307
		public override JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06007086 RID: 28806 RVA: 0x00023D81 File Offset: 0x00021F81
		public override void Add(JSONNode aItem)
		{
		}

		// Token: 0x06007087 RID: 28807 RVA: 0x00023D83 File Offset: 0x00021F83
		public override void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x06007088 RID: 28808 RVA: 0x00023D85 File Offset: 0x00021F85
		public static bool operator ==(JSONLazyCreator a, object b)
		{
			return false;
		}

		// Token: 0x06007089 RID: 28809 RVA: 0x00023D88 File Offset: 0x00021F88
		public static bool operator !=(JSONLazyCreator a, object b)
		{
			return false;
		}

		// Token: 0x0600708A RID: 28810 RVA: 0x00023D8B File Offset: 0x00021F8B
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x0600708B RID: 28811 RVA: 0x00023D8E File Offset: 0x00021F8E
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600708C RID: 28812 RVA: 0x00023D91 File Offset: 0x00021F91
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600708D RID: 28813 RVA: 0x00023D94 File Offset: 0x00021F94
		public override string ToString(string aPrefix)
		{
			return null;
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x0600708E RID: 28814 RVA: 0x00023D97 File Offset: 0x00021F97
		// (set) Token: 0x0600708F RID: 28815 RVA: 0x00023D9A File Offset: 0x00021F9A
		public override int AsInt
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06007090 RID: 28816 RVA: 0x00023D9C File Offset: 0x00021F9C
		// (set) Token: 0x06007091 RID: 28817 RVA: 0x00023DA3 File Offset: 0x00021FA3
		public override float AsFloat
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06007092 RID: 28818 RVA: 0x00023DA5 File Offset: 0x00021FA5
		// (set) Token: 0x06007093 RID: 28819 RVA: 0x00023DB0 File Offset: 0x00021FB0
		public override double AsDouble
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06007094 RID: 28820 RVA: 0x00023DB2 File Offset: 0x00021FB2
		// (set) Token: 0x06007095 RID: 28821 RVA: 0x00023DB5 File Offset: 0x00021FB5
		public override bool AsBool
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x06007096 RID: 28822 RVA: 0x00023DB7 File Offset: 0x00021FB7
		public override JSONArray AsArray
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06007097 RID: 28823 RVA: 0x00023DBA File Offset: 0x00021FBA
		public override JSONClass AsObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04004015 RID: 16405
		private JSONNode m_Node;

		// Token: 0x04004016 RID: 16406
		private string m_Key;
	}
}
