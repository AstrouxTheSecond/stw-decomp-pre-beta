using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Security.Util
{
	// Token: 0x0200038B RID: 907
	[Token(Token = "0x200038B")]
	internal sealed class Tokenizer
	{
		// Token: 0x06001E97 RID: 7831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E97")]
		[Address(RVA = "0xABD4C0", Offset = "0xABC8C0", VA = "0x10ABD4C0")]
		internal void BasicInitialization()
		{
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E98")]
		[Address(RVA = "0xABDED0", Offset = "0xABD2D0", VA = "0x10ABDED0")]
		public void Recycle()
		{
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E99")]
		[Address(RVA = "0xABDF30", Offset = "0xABD330", VA = "0x10ABDF30")]
		internal Tokenizer(string input)
		{
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E9A")]
		[Address(RVA = "0xABD550", Offset = "0xABC950", VA = "0x10ABD550")]
		internal void ChangeFormat(Encoding encoding)
		{
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E9B")]
		[Address(RVA = "0xABD760", Offset = "0xABCB60", VA = "0x10ABD760")]
		internal void GetTokens(TokenizerStream stream, int maxNum, bool endAfterKet)
		{
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E9C")]
		[Address(RVA = "0xABD730", Offset = "0xABCB30", VA = "0x10ABD730")]
		private string GetStringToken()
		{
			return null;
		}

		// Token: 0x0400113A RID: 4410
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400113A")]
		public int LineNo;

		// Token: 0x0400113B RID: 4411
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400113B")]
		private int _inProcessingTag;

		// Token: 0x0400113C RID: 4412
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400113C")]
		private byte[] _inBytes;

		// Token: 0x0400113D RID: 4413
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400113D")]
		private char[] _inChars;

		// Token: 0x0400113E RID: 4414
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400113E")]
		private string _inString;

		// Token: 0x0400113F RID: 4415
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400113F")]
		private int _inIndex;

		// Token: 0x04001140 RID: 4416
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001140")]
		private int _inSize;

		// Token: 0x04001141 RID: 4417
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001141")]
		private int _inSavedCharacter;

		// Token: 0x04001142 RID: 4418
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001142")]
		private Tokenizer.TokenSource _inTokenSource;

		// Token: 0x04001143 RID: 4419
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001143")]
		private Tokenizer.ITokenReader _inTokenReader;

		// Token: 0x04001144 RID: 4420
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001144")]
		private Tokenizer.StringMaker _maker;

		// Token: 0x04001145 RID: 4421
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001145")]
		private string[] _searchStrings;

		// Token: 0x04001146 RID: 4422
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001146")]
		private string[] _replaceStrings;

		// Token: 0x04001147 RID: 4423
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001147")]
		private int _inNestedIndex;

		// Token: 0x04001148 RID: 4424
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001148")]
		private int _inNestedSize;

		// Token: 0x04001149 RID: 4425
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001149")]
		private string _inNestedString;

		// Token: 0x0200038C RID: 908
		[Token(Token = "0x200038C")]
		private enum TokenSource
		{
			// Token: 0x0400114B RID: 4427
			[Token(Token = "0x400114B")]
			UnicodeByteArray,
			// Token: 0x0400114C RID: 4428
			[Token(Token = "0x400114C")]
			UTF8ByteArray,
			// Token: 0x0400114D RID: 4429
			[Token(Token = "0x400114D")]
			ASCIIByteArray,
			// Token: 0x0400114E RID: 4430
			[Token(Token = "0x400114E")]
			CharArray,
			// Token: 0x0400114F RID: 4431
			[Token(Token = "0x400114F")]
			String,
			// Token: 0x04001150 RID: 4432
			[Token(Token = "0x4001150")]
			NestedStrings,
			// Token: 0x04001151 RID: 4433
			[Token(Token = "0x4001151")]
			Other
		}

		// Token: 0x0200038D RID: 909
		[Token(Token = "0x200038D")]
		[Serializable]
		internal sealed class StringMaker
		{
			// Token: 0x06001E9D RID: 7837 RVA: 0x00013578 File Offset: 0x00011778
			[Token(Token = "0x6001E9D")]
			[Address(RVA = "0xABBCA0", Offset = "0xABB0A0", VA = "0x10ABBCA0")]
			private static uint HashString(string str)
			{
				return 0U;
			}

			// Token: 0x06001E9E RID: 7838 RVA: 0x00013590 File Offset: 0x00011790
			[Token(Token = "0x6001E9E")]
			[Address(RVA = "0xABBC50", Offset = "0xABB050", VA = "0x10ABBC50")]
			private static uint HashCharArray(char[] a, int l)
			{
				return 0U;
			}

			// Token: 0x06001E9F RID: 7839 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E9F")]
			[Address(RVA = "0xABBFD0", Offset = "0xABB3D0", VA = "0x10ABBFD0")]
			public StringMaker()
			{
			}

			// Token: 0x06001EA0 RID: 7840 RVA: 0x000135A8 File Offset: 0x000117A8
			[Token(Token = "0x6001EA0")]
			[Address(RVA = "0xABBBE0", Offset = "0xABAFE0", VA = "0x10ABBBE0")]
			private bool CompareStringAndChars(string str, char[] a, int l)
			{
				return default(bool);
			}

			// Token: 0x06001EA1 RID: 7841 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001EA1")]
			[Address(RVA = "0xABBD00", Offset = "0xABB100", VA = "0x10ABBD00")]
			public string MakeString()
			{
				return null;
			}

			// Token: 0x04001152 RID: 4434
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001152")]
			private string[] aStrings;

			// Token: 0x04001153 RID: 4435
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001153")]
			private uint cStringsMax;

			// Token: 0x04001154 RID: 4436
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001154")]
			private uint cStringsUsed;

			// Token: 0x04001155 RID: 4437
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001155")]
			public StringBuilder _outStringBuilder;

			// Token: 0x04001156 RID: 4438
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001156")]
			public char[] _outChars;

			// Token: 0x04001157 RID: 4439
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4001157")]
			public int _outIndex;
		}

		// Token: 0x0200038E RID: 910
		[Token(Token = "0x200038E")]
		internal interface ITokenReader
		{
			// Token: 0x06001EA2 RID: 7842
			[Token(Token = "0x6001EA2")]
			[Address(Slot = "0")]
			int Read();
		}

		// Token: 0x0200038F RID: 911
		[Token(Token = "0x200038F")]
		internal class StreamTokenReader : Tokenizer.ITokenReader
		{
			// Token: 0x06001EA3 RID: 7843 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EA3")]
			[Address(RVA = "0xABBBB0", Offset = "0xABAFB0", VA = "0x10ABBBB0")]
			internal StreamTokenReader(StreamReader input)
			{
			}

			// Token: 0x06001EA4 RID: 7844 RVA: 0x000135C0 File Offset: 0x000117C0
			[Token(Token = "0x6001EA4")]
			[Address(RVA = "0xABBB70", Offset = "0xABAF70", VA = "0x10ABBB70", Slot = "5")]
			public virtual int Read()
			{
				return 0;
			}

			// Token: 0x1700042A RID: 1066
			// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000135D8 File Offset: 0x000117D8
			[Token(Token = "0x1700042A")]
			internal int NumCharEncountered
			{
				[Token(Token = "0x6001EA5")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return 0;
				}
			}

			// Token: 0x04001158 RID: 4440
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001158")]
			internal StreamReader _in;

			// Token: 0x04001159 RID: 4441
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001159")]
			internal int _numCharRead;
		}
	}
}
