using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044C RID: 1100
	[Token(Token = "0x200044C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal sealed class IntSizedArray : ICloneable
	{
		// Token: 0x06002329 RID: 9001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002329")]
		[Address(RVA = "0x6654A0", Offset = "0x6648A0", VA = "0x106654A0")]
		public IntSizedArray()
		{
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600232A")]
		[Address(RVA = "0x6653D0", Offset = "0x6647D0", VA = "0x106653D0")]
		private IntSizedArray(IntSizedArray sizedArray)
		{
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600232B")]
		[Address(RVA = "0x665100", Offset = "0x664500", VA = "0x10665100", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x00014A30 File Offset: 0x00012C30
		// (set) Token: 0x0600232D RID: 9005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B6")]
		internal int Item
		{
			[Token(Token = "0x600232C")]
			[Address(RVA = "0x35CEF0", Offset = "0x35C2F0", VA = "0x1035CEF0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600232D")]
			[Address(RVA = "0x665500", Offset = "0x664900", VA = "0x10665500")]
			set
			{
			}
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600232E")]
		[Address(RVA = "0x6651F0", Offset = "0x6645F0", VA = "0x106651F0")]
		internal void IncreaseCapacity(int index)
		{
		}

		// Token: 0x040014CE RID: 5326
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014CE")]
		internal int[] objects;

		// Token: 0x040014CF RID: 5327
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014CF")]
		internal int[] negObjects;
	}
}
