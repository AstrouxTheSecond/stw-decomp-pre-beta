using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000427 RID: 1063
	[Token(Token = "0x2000427")]
	internal sealed class BinaryArray
	{
		// Token: 0x06002206 RID: 8710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002206")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryArray()
		{
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002207")]
		[Address(RVA = "0x65E0A0", Offset = "0x65D4A0", VA = "0x1065E0A0")]
		internal BinaryArray(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002208")]
		[Address(RVA = "0x65DE10", Offset = "0x65D210", VA = "0x1065DE10")]
		internal void Set(int objectId, int rank, int[] lengthA, int[] lowerBoundA, BinaryTypeEnum binaryTypeEnum, object typeInformation, BinaryArrayTypeEnum binaryArrayTypeEnum, int assemId)
		{
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002209")]
		[Address(RVA = "0x65DE80", Offset = "0x65D280", VA = "0x1065DE80", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220A")]
		[Address(RVA = "0x65DB00", Offset = "0x65CF00", VA = "0x1065DB00", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x04001330 RID: 4912
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001330")]
		internal int objectId;

		// Token: 0x04001331 RID: 4913
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001331")]
		internal int rank;

		// Token: 0x04001332 RID: 4914
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001332")]
		internal int[] lengthA;

		// Token: 0x04001333 RID: 4915
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001333")]
		internal int[] lowerBoundA;

		// Token: 0x04001334 RID: 4916
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001334")]
		internal BinaryTypeEnum binaryTypeEnum;

		// Token: 0x04001335 RID: 4917
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001335")]
		internal object typeInformation;

		// Token: 0x04001336 RID: 4918
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001336")]
		internal int assemId;

		// Token: 0x04001337 RID: 4919
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001337")]
		private BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001338 RID: 4920
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001338")]
		internal BinaryArrayTypeEnum binaryArrayTypeEnum;
	}
}
