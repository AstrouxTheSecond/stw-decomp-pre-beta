using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FE RID: 1022
	[Token(Token = "0x20003FE")]
	internal class ObjectHolderList
	{
		// Token: 0x06002149 RID: 8521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002149")]
		[Address(RVA = "0x34A430", Offset = "0x349830", VA = "0x1034A430")]
		internal ObjectHolderList()
		{
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600214A")]
		[Address(RVA = "0x34A3E0", Offset = "0x3497E0", VA = "0x1034A3E0")]
		internal ObjectHolderList(int startingSize)
		{
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600214B")]
		[Address(RVA = "0x34A240", Offset = "0x349640", VA = "0x1034A240", Slot = "4")]
		internal virtual void Add(ObjectHolder value)
		{
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600214C")]
		[Address(RVA = "0x34A380", Offset = "0x349780", VA = "0x1034A380")]
		internal ObjectHolderListEnumerator GetFixupEnumerator()
		{
			return null;
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600214D")]
		[Address(RVA = "0x34A310", Offset = "0x349710", VA = "0x1034A310")]
		private void EnlargeArray()
		{
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x00014418 File Offset: 0x00012618
		[Token(Token = "0x17000486")]
		internal int Version
		{
			[Token(Token = "0x600214E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x00014430 File Offset: 0x00012630
		[Token(Token = "0x17000487")]
		internal int Count
		{
			[Token(Token = "0x600214F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040012B0 RID: 4784
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012B0")]
		internal ObjectHolder[] m_values;

		// Token: 0x040012B1 RID: 4785
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012B1")]
		internal int m_count;
	}
}
