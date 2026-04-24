using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000CFE RID: 3326
	public struct EditorJSON : IFlatbufferObject
	{
		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x0600779D RID: 30621 RVA: 0x000249CB File Offset: 0x00022BCB
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600779E RID: 30622 RVA: 0x000249CE File Offset: 0x00022BCE
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600779F RID: 30623 RVA: 0x0002EA4C File Offset: 0x0002CC4C
		public static EditorJSON GetRootAsEditorJSON(ByteBuffer _bb)
		{
			return default(EditorJSON);
		}

		// Token: 0x060077A0 RID: 30624 RVA: 0x0002EA64 File Offset: 0x0002CC64
		public static EditorJSON GetRootAsEditorJSON(ByteBuffer _bb, EditorJSON obj)
		{
			return default(EditorJSON);
		}

		// Token: 0x060077A1 RID: 30625 RVA: 0x000249D0 File Offset: 0x00022BD0
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060077A2 RID: 30626 RVA: 0x0002EA7C File Offset: 0x0002CC7C
		public EditorJSON __assign(int _i, ByteBuffer _bb)
		{
			return default(EditorJSON);
		}

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x060077A3 RID: 30627 RVA: 0x000249D2 File Offset: 0x00022BD2
		public int UCCC
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x060077A4 RID: 30628 RVA: 0x000249D5 File Offset: 0x00022BD5
		public int CC
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x060077A5 RID: 30629 RVA: 0x000249D8 File Offset: 0x00022BD8
		public string LId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060077A6 RID: 30630 RVA: 0x0002EA94 File Offset: 0x0002CC94
		public ArraySegment<byte>? GetLIdBytes()
		{
			return null;
		}

		// Token: 0x060077A7 RID: 30631 RVA: 0x000249DB File Offset: 0x00022BDB
		public byte[] GetLIdArray()
		{
			return null;
		}

		// Token: 0x060077A8 RID: 30632 RVA: 0x0002EAAC File Offset: 0x0002CCAC
		public EditorBottle? B(int j)
		{
			return null;
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x060077A9 RID: 30633 RVA: 0x000249DE File Offset: 0x00022BDE
		public int BLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077AA RID: 30634 RVA: 0x0002EAC4 File Offset: 0x0002CCC4
		public static Offset<EditorJSON> CreateEditorJSON(FlatBufferBuilder builder, int UCCC = 0, int CC = 0, StringOffset LIdOffset = default(StringOffset), VectorOffset BOffset = default(VectorOffset))
		{
			return default(Offset<EditorJSON>);
		}

		// Token: 0x060077AB RID: 30635 RVA: 0x000249E1 File Offset: 0x00022BE1
		public static void StartEditorJSON(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060077AC RID: 30636 RVA: 0x000249E3 File Offset: 0x00022BE3
		public static void AddUCCC(FlatBufferBuilder builder, int uCCC)
		{
		}

		// Token: 0x060077AD RID: 30637 RVA: 0x000249E5 File Offset: 0x00022BE5
		public static void AddCC(FlatBufferBuilder builder, int cC)
		{
		}

		// Token: 0x060077AE RID: 30638 RVA: 0x000249E7 File Offset: 0x00022BE7
		public static void AddLId(FlatBufferBuilder builder, StringOffset lIdOffset)
		{
		}

		// Token: 0x060077AF RID: 30639 RVA: 0x000249E9 File Offset: 0x00022BE9
		public static void AddB(FlatBufferBuilder builder, VectorOffset bOffset)
		{
		}

		// Token: 0x060077B0 RID: 30640 RVA: 0x0002EADC File Offset: 0x0002CCDC
		public static VectorOffset CreateBVector(FlatBufferBuilder builder, Offset<EditorBottle>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077B1 RID: 30641 RVA: 0x0002EAF4 File Offset: 0x0002CCF4
		public static VectorOffset CreateBVectorBlock(FlatBufferBuilder builder, Offset<EditorBottle>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077B2 RID: 30642 RVA: 0x0002EB0C File Offset: 0x0002CD0C
		public static VectorOffset CreateBVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<EditorBottle>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077B3 RID: 30643 RVA: 0x0002EB24 File Offset: 0x0002CD24
		public static VectorOffset CreateBVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077B4 RID: 30644 RVA: 0x000249EB File Offset: 0x00022BEB
		public static void StartBVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060077B5 RID: 30645 RVA: 0x0002EB3C File Offset: 0x0002CD3C
		public static Offset<EditorJSON> EndEditorJSON(FlatBufferBuilder builder)
		{
			return default(Offset<EditorJSON>);
		}

		// Token: 0x04004066 RID: 16486
		private Table __p;
	}
}
