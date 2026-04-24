namespace Google.FlatBuffers
{
	public class Options
	{
		public const int DEFAULT_MAX_DEPTH = 64;

		public const int DEFAULT_MAX_TABLES = 1000000;

		private int max_depth;

		private int max_tables;

		private bool string_end_check;

		private bool alignment_check;

		public int maxDepth
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int maxTables
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool stringEndCheck
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool alignmentCheck
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Options()
		{
		}

		public Options(int maxDepth, int maxTables, bool stringEndCheck, bool alignmentCheck)
		{
		}
	}
}
