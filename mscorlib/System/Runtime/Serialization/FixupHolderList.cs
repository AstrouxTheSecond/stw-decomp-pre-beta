using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FC RID: 1020
	[Token(Token = "0x20003FC")]
	[Serializable]
	internal class FixupHolderList
	{
		// Token: 0x0600213C RID: 8508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600213C")]
		[Address(RVA = "0x662EB0", Offset = "0x6622B0", VA = "0x10662EB0")]
		internal FixupHolderList()
		{
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600213D")]
		[Address(RVA = "0x662E60", Offset = "0x662260", VA = "0x10662E60")]
		internal FixupHolderList(int startingSize)
		{
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600213E")]
		[Address(RVA = "0x662D20", Offset = "0x662120", VA = "0x10662D20", Slot = "4")]
		internal virtual void Add(FixupHolder fixup)
		{
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600213F")]
		[Address(RVA = "0x662DF0", Offset = "0x6621F0", VA = "0x10662DF0")]
		private void EnlargeArray()
		{
		}

		// Token: 0x040012AA RID: 4778
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012AA")]
		internal FixupHolder[] m_values;

		// Token: 0x040012AB RID: 4779
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012AB")]
		internal int m_count;
	}
}
