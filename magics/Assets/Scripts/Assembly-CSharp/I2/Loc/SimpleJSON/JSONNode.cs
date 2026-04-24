using System;
using System.Collections.Generic;
using System.IO;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x02000C7C RID: 3196
	public class JSONNode
	{
		// Token: 0x06007027 RID: 28711 RVA: 0x00023C41 File Offset: 0x00021E41
		public virtual void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x170014A5 RID: 5285
		public virtual JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014A6 RID: 5286
		public virtual JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x0600702C RID: 28716 RVA: 0x00023C4D File Offset: 0x00021E4D
		// (set) Token: 0x0600702D RID: 28717 RVA: 0x00023C50 File Offset: 0x00021E50
		public virtual string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x0600702E RID: 28718 RVA: 0x00023C52 File Offset: 0x00021E52
		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600702F RID: 28719 RVA: 0x00023C55 File Offset: 0x00021E55
		public virtual void Add(JSONNode aItem)
		{
		}

		// Token: 0x06007030 RID: 28720 RVA: 0x00023C57 File Offset: 0x00021E57
		public virtual JSONNode Remove(string aKey)
		{
			return null;
		}

		// Token: 0x06007031 RID: 28721 RVA: 0x00023C5A File Offset: 0x00021E5A
		public virtual JSONNode Remove(int aIndex)
		{
			return null;
		}

		// Token: 0x06007032 RID: 28722 RVA: 0x00023C5D File Offset: 0x00021E5D
		public virtual JSONNode Remove(JSONNode aNode)
		{
			return null;
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06007033 RID: 28723 RVA: 0x00023C60 File Offset: 0x00021E60
		public virtual IEnumerable<JSONNode> Childs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06007034 RID: 28724 RVA: 0x00023C63 File Offset: 0x00021E63
		public IEnumerable<JSONNode> DeepChilds
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007035 RID: 28725 RVA: 0x00023C66 File Offset: 0x00021E66
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06007036 RID: 28726 RVA: 0x00023C69 File Offset: 0x00021E69
		public virtual string ToString(string aPrefix)
		{
			return null;
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06007037 RID: 28727 RVA: 0x00023C6C File Offset: 0x00021E6C
		// (set) Token: 0x06007038 RID: 28728 RVA: 0x00023C6F File Offset: 0x00021E6F
		public virtual int AsInt
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06007039 RID: 28729 RVA: 0x00023C71 File Offset: 0x00021E71
		// (set) Token: 0x0600703A RID: 28730 RVA: 0x00023C78 File Offset: 0x00021E78
		public virtual float AsFloat
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x0600703B RID: 28731 RVA: 0x00023C7A File Offset: 0x00021E7A
		// (set) Token: 0x0600703C RID: 28732 RVA: 0x00023C85 File Offset: 0x00021E85
		public virtual double AsDouble
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x0600703D RID: 28733 RVA: 0x00023C87 File Offset: 0x00021E87
		// (set) Token: 0x0600703E RID: 28734 RVA: 0x00023C8A File Offset: 0x00021E8A
		public virtual bool AsBool
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x0600703F RID: 28735 RVA: 0x00023C8C File Offset: 0x00021E8C
		public virtual JSONArray AsArray
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06007040 RID: 28736 RVA: 0x00023C8F File Offset: 0x00021E8F
		public virtual JSONClass AsObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007041 RID: 28737 RVA: 0x00023C92 File Offset: 0x00021E92
		public static implicit operator JSONNode(string s)
		{
			return null;
		}

		// Token: 0x06007042 RID: 28738 RVA: 0x00023C95 File Offset: 0x00021E95
		public static implicit operator string(JSONNode d)
		{
			return null;
		}

		// Token: 0x06007043 RID: 28739 RVA: 0x00023C98 File Offset: 0x00021E98
		public static bool operator ==(JSONNode a, object b)
		{
			return false;
		}

		// Token: 0x06007044 RID: 28740 RVA: 0x00023C9B File Offset: 0x00021E9B
		public static bool operator !=(JSONNode a, object b)
		{
			return false;
		}

		// Token: 0x06007045 RID: 28741 RVA: 0x00023C9E File Offset: 0x00021E9E
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x06007046 RID: 28742 RVA: 0x00023CA1 File Offset: 0x00021EA1
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06007047 RID: 28743 RVA: 0x00023CA4 File Offset: 0x00021EA4
		internal static string Escape(string aText)
		{
			return null;
		}

		// Token: 0x06007048 RID: 28744 RVA: 0x00023CA7 File Offset: 0x00021EA7
		public static JSONNode Parse(string aJSON)
		{
			return null;
		}

		// Token: 0x06007049 RID: 28745 RVA: 0x00023CAA File Offset: 0x00021EAA
		public virtual void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x0600704A RID: 28746 RVA: 0x00023CAC File Offset: 0x00021EAC
		public void SaveToStream(Stream aData)
		{
		}

		// Token: 0x0600704B RID: 28747 RVA: 0x00023CAE File Offset: 0x00021EAE
		public void SaveToCompressedStream(Stream aData)
		{
		}

		// Token: 0x0600704C RID: 28748 RVA: 0x00023CB0 File Offset: 0x00021EB0
		public void SaveToCompressedFile(string aFileName)
		{
		}

		// Token: 0x0600704D RID: 28749 RVA: 0x00023CB2 File Offset: 0x00021EB2
		public string SaveToCompressedBase64()
		{
			return null;
		}

		// Token: 0x0600704E RID: 28750 RVA: 0x00023CB5 File Offset: 0x00021EB5
		public void SaveToFile(string aFileName)
		{
		}

		// Token: 0x0600704F RID: 28751 RVA: 0x00023CB7 File Offset: 0x00021EB7
		public string SaveToBase64()
		{
			return null;
		}

		// Token: 0x06007050 RID: 28752 RVA: 0x00023CBA File Offset: 0x00021EBA
		public static JSONNode Deserialize(BinaryReader aReader)
		{
			return null;
		}

		// Token: 0x06007051 RID: 28753 RVA: 0x00023CBD File Offset: 0x00021EBD
		public static JSONNode LoadFromCompressedFile(string aFileName)
		{
			return null;
		}

		// Token: 0x06007052 RID: 28754 RVA: 0x00023CC0 File Offset: 0x00021EC0
		public static JSONNode LoadFromCompressedStream(Stream aData)
		{
			return null;
		}

		// Token: 0x06007053 RID: 28755 RVA: 0x00023CC3 File Offset: 0x00021EC3
		public static JSONNode LoadFromCompressedBase64(string aBase64)
		{
			return null;
		}

		// Token: 0x06007054 RID: 28756 RVA: 0x00023CC6 File Offset: 0x00021EC6
		public static JSONNode LoadFromStream(Stream aData)
		{
			return null;
		}

		// Token: 0x06007055 RID: 28757 RVA: 0x00023CC9 File Offset: 0x00021EC9
		public static JSONNode LoadFromFile(string aFileName)
		{
			return null;
		}

		// Token: 0x06007056 RID: 28758 RVA: 0x00023CCC File Offset: 0x00021ECC
		public static JSONNode LoadFromBase64(string aBase64)
		{
			return null;
		}
	}
}
