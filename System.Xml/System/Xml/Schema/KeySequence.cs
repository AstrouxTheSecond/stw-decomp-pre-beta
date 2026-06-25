using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000171 RID: 369
	[Token(Token = "0x2000171")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class KeySequence
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F75")]
		[Address(RVA = "0x1C9EF0", Offset = "0x1C92F0", VA = "0x101C9EF0")]
		internal KeySequence(int dim, int line, int col)
		{
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00007620 File Offset: 0x00005820
		[Token(Token = "0x17000422")]
		public int PosLine
		{
			[Token(Token = "0x6000F76")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00007638 File Offset: 0x00005838
		[Token(Token = "0x17000423")]
		public int PosCol
		{
			[Token(Token = "0x6000F77")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000424")]
		public object Item
		{
			[Token(Token = "0x6000F78")]
			[Address(RVA = "0x1C9F50", Offset = "0x1C9350", VA = "0x101C9F50")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000F79")]
			[Address(RVA = "0x1C9F80", Offset = "0x1C9380", VA = "0x101C9F80")]
			set
			{
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00007650 File Offset: 0x00005850
		[Token(Token = "0x6000F7A")]
		[Address(RVA = "0x1C9D40", Offset = "0x1C9140", VA = "0x101C9D40")]
		internal bool IsQualified()
		{
			return default(bool);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00007668 File Offset: 0x00005868
		[Token(Token = "0x6000F7B")]
		[Address(RVA = "0x1C99E0", Offset = "0x1C8DE0", VA = "0x101C99E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00007680 File Offset: 0x00005880
		[Token(Token = "0x6000F7C")]
		[Address(RVA = "0x1C9900", Offset = "0x1C8D00", VA = "0x101C9900", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F7D")]
		[Address(RVA = "0x1C9DC0", Offset = "0x1C91C0", VA = "0x101C9DC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040007F6 RID: 2038
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007F6")]
		private TypedObject[] ks;

		// Token: 0x040007F7 RID: 2039
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007F7")]
		private int dim;

		// Token: 0x040007F8 RID: 2040
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007F8")]
		private int hashcode;

		// Token: 0x040007F9 RID: 2041
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007F9")]
		private int posline;

		// Token: 0x040007FA RID: 2042
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007FA")]
		private int poscol;
	}
}
