using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000451 RID: 1105
	[Token(Token = "0x2000451")]
	internal sealed class PrimitiveArray
	{
		// Token: 0x0600233C RID: 9020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600233C")]
		[Address(RVA = "0x66DF30", Offset = "0x66D330", VA = "0x1066DF30")]
		internal PrimitiveArray(InternalPrimitiveTypeE code, Array array)
		{
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600233D")]
		[Address(RVA = "0x66D7C0", Offset = "0x66CBC0", VA = "0x1066D7C0")]
		internal void Init(InternalPrimitiveTypeE code, Array array)
		{
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600233E")]
		[Address(RVA = "0x66DA60", Offset = "0x66CE60", VA = "0x1066DA60")]
		internal void SetValue(string value, int index)
		{
		}

		// Token: 0x040014EB RID: 5355
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014EB")]
		private InternalPrimitiveTypeE code;

		// Token: 0x040014EC RID: 5356
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014EC")]
		private bool[] booleanA;

		// Token: 0x040014ED RID: 5357
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014ED")]
		private char[] charA;

		// Token: 0x040014EE RID: 5358
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014EE")]
		private double[] doubleA;

		// Token: 0x040014EF RID: 5359
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40014EF")]
		private short[] int16A;

		// Token: 0x040014F0 RID: 5360
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40014F0")]
		private int[] int32A;

		// Token: 0x040014F1 RID: 5361
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40014F1")]
		private long[] int64A;

		// Token: 0x040014F2 RID: 5362
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40014F2")]
		private sbyte[] sbyteA;

		// Token: 0x040014F3 RID: 5363
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40014F3")]
		private float[] singleA;

		// Token: 0x040014F4 RID: 5364
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40014F4")]
		private ushort[] uint16A;

		// Token: 0x040014F5 RID: 5365
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40014F5")]
		private uint[] uint32A;

		// Token: 0x040014F6 RID: 5366
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40014F6")]
		private ulong[] uint64A;
	}
}
