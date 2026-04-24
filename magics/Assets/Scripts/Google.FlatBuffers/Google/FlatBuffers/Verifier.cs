namespace Google.FlatBuffers
{
	public class Verifier
	{
		private ByteBuffer verifier_buffer;

		private Options verifier_options;

		private int depth_cnt;

		private int num_tables_cnt;

		public const int SIZE_BYTE = 1;

		public const int SIZE_INT = 4;

		public const int SIZE_U_OFFSET = 4;

		public const int SIZE_S_OFFSET = 4;

		public const int SIZE_V_OFFSET = 2;

		public const int SIZE_PREFIX_LENGTH = 4;

		public const int FLATBUFFERS_MAX_BUFFER_SIZE = int.MaxValue;

		public const int FILE_IDENTIFIER_LENGTH = 4;

		public ByteBuffer Buf
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Options options
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int depth
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int numTables
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Verifier()
		{
		}

		public Verifier(ByteBuffer buf, Options options = null)
		{
		}

		public Verifier SetMaxDepth(int value)
		{
			return null;
		}

		public Verifier SetMaxTables(int value)
		{
			return null;
		}

		public Verifier SetAlignmentCheck(bool value)
		{
			return null;
		}

		public Verifier SetStringCheck(bool value)
		{
			return null;
		}

		private bool BufferHasIdentifier(ByteBuffer buf, uint startPos, string identifier)
		{
			return false;
		}

		private uint ReadUOffsetT(ByteBuffer buf, uint pos)
		{
			return 0u;
		}

		private int ReadSOffsetT(ByteBuffer buf, int pos)
		{
			return 0;
		}

		private short ReadVOffsetT(ByteBuffer buf, int pos)
		{
			return 0;
		}

		private short GetVRelOffset(int pos, short vtableOffset)
		{
			return 0;
		}

		private uint GetVOffset(uint tablePos, short vtableOffset)
		{
			return 0u;
		}

		private bool CheckComplexity()
		{
			return false;
		}

		private bool CheckAlignment(uint element, ulong align)
		{
			return false;
		}

		private bool CheckElement(uint pos, ulong elementSize)
		{
			return false;
		}

		private bool CheckScalar(uint pos, ulong elementSize)
		{
			return false;
		}

		private bool CheckOffset(uint offset)
		{
			return false;
		}

		private checkElementStruct CheckVectorOrString(uint pos, ulong elementSize)
		{
			return default(checkElementStruct);
		}

		private bool CheckString(uint pos)
		{
			return false;
		}

		private bool CheckVector(uint pos, ulong elementSize)
		{
			return false;
		}

		private bool CheckTable(uint tablePos, VerifyTableAction verifyAction)
		{
			return false;
		}

		private bool CheckStringFunc(Verifier verifier, uint pos)
		{
			return false;
		}

		private bool CheckVectorOfObjects(uint pos, VerifyTableAction verifyAction)
		{
			return false;
		}

		private bool CheckIndirectOffset(uint pos)
		{
			return false;
		}

		private bool CheckBufferFromStart(string identifier, uint startPos, VerifyTableAction verifyAction)
		{
			return false;
		}

		private uint GetIndirectOffset(uint pos)
		{
			return 0u;
		}

		public bool VerifyTableStart(uint tablePos)
		{
			return false;
		}

		public bool VerifyTableEnd(uint tablePos)
		{
			return false;
		}

		public bool VerifyField(uint tablePos, short offsetId, ulong elementSize, ulong align, bool required)
		{
			return false;
		}

		public bool VerifyString(uint tablePos, short vOffset, bool required)
		{
			return false;
		}

		public bool VerifyVectorOfData(uint tablePos, short vOffset, ulong elementSize, bool required)
		{
			return false;
		}

		public bool VerifyVectorOfStrings(uint tablePos, short offsetId, bool required)
		{
			return false;
		}

		public bool VerifyVectorOfTables(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
		{
			return false;
		}

		public bool VerifyTable(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
		{
			return false;
		}

		public bool VerifyNestedBuffer(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
		{
			return false;
		}

		public bool VerifyUnionData(uint pos, ulong elementSize, ulong align)
		{
			return false;
		}

		public bool VerifyUnionString(uint pos)
		{
			return false;
		}

		public bool VerifyUnion(uint tablePos, short typeIdVOffset, short valueVOffset, VerifyUnionAction verifyAction, bool required)
		{
			return false;
		}

		public bool VerifyVectorOfUnion(uint tablePos, short typeOffsetId, short offsetId, VerifyUnionAction verifyAction, bool required)
		{
			return false;
		}

		public bool VerifyBuffer(string identifier, bool sizePrefixed, VerifyTableAction verifyAction)
		{
			return false;
		}
	}
}
