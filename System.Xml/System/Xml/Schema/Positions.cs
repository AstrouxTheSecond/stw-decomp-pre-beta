using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000175 RID: 373
	[Token(Token = "0x2000175")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class Positions
	{
		// Token: 0x06000F8E RID: 3982 RVA: 0x00007710 File Offset: 0x00005910
		[Token(Token = "0x6000F8E")]
		[Address(RVA = "0x1D0780", Offset = "0x1CFB80", VA = "0x101D0780")]
		public int Add(int symbol, object particle)
		{
			return 0;
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x00007728 File Offset: 0x00005928
		[Token(Token = "0x1700042A")]
		public Position Item
		{
			[Token(Token = "0x6000F8F")]
			[Address(RVA = "0x1D0880", Offset = "0x1CFC80", VA = "0x101D0880")]
			get
			{
				return default(Position);
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00007740 File Offset: 0x00005940
		[Token(Token = "0x1700042B")]
		public int Count
		{
			[Token(Token = "0x6000F90")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F91")]
		[Address(RVA = "0x1D07F0", Offset = "0x1CFBF0", VA = "0x101D07F0")]
		public Positions()
		{
		}

		// Token: 0x04000805 RID: 2053
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000805")]
		private ArrayList positions;
	}
}
