using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	internal class GroupEnumerator : IEnumerator
	{
		// Token: 0x0600034F RID: 847 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600034F")]
		[Address(RVA = "0x936030", Offset = "0x935430", VA = "0x10936030")]
		internal GroupEnumerator(GroupCollection rgc)
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x935FF0", Offset = "0x9353F0", VA = "0x10935FF0", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		public object Current
		{
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x936060", Offset = "0x935460", VA = "0x10936060", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		public Capture Capture
		{
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x936060", Offset = "0x935460", VA = "0x10936060")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000353")]
		[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x040002A5 RID: 677
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A5")]
		internal GroupCollection _rgc;

		// Token: 0x040002A6 RID: 678
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A6")]
		internal int _curindex;
	}
}
