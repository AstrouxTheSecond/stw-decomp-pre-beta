using System;
using System.Text;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000047")]
	public class NetworkWriter
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x1700004E")]
		public int Capacity
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x48C850", Offset = "0x48BC50", VA = "0x1048C850")]
		public void Reset()
		{
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x628F60", Offset = "0x628360", VA = "0x10628F60")]
		internal void EnsureCapacity(int value)
		{
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600027A")]
		[Address(RVA = "0x629040", Offset = "0x628440", VA = "0x10629040")]
		public byte[] ToArray()
		{
			return null;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x628FE0", Offset = "0x6283E0", VA = "0x10628FE0")]
		public ArraySegment<byte> ToArraySegment()
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x6292B0", Offset = "0x6286B0", VA = "0x106292B0")]
		public static implicit operator ArraySegment<byte>(NetworkWriter w)
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x2EB9B0", Offset = "0x2EADB0", VA = "0x102EB9B0")]
		internal void WriteBlittable<T>(T value) where T : struct
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x2EB000", Offset = "0x2EA400", VA = "0x102EB000")]
		internal void WriteBlittableNullable<T>(T? value) where T : struct
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x629190", Offset = "0x628590", VA = "0x10629190")]
		public void WriteByte(byte value)
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x629200", Offset = "0x628600", VA = "0x10629200")]
		public void WriteBytes(byte[] array, int offset, int count)
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x6000281")]
		[Address(RVA = "0x629240", Offset = "0x628640", VA = "0x10629240")]
		public unsafe bool WriteBytes(byte* ptr, int offset, int size)
		{
			return default(bool);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000282")]
		[Address(RVA = "0x2EBD40", Offset = "0x2EB140", VA = "0x102EBD40")]
		public void Write<T>(T value)
		{
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000283")]
		[Address(RVA = "0x6290A0", Offset = "0x6284A0", VA = "0x106290A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000284")]
		[Address(RVA = "0x628EF0", Offset = "0x6282F0", VA = "0x10628EF0")]
		public NetworkWriter()
		{
		}

		// Token: 0x04000113 RID: 275
		[Token(Token = "0x40000EF")]
		public const int MaxStringLength = 32768;

		// Token: 0x04000114 RID: 276
		[Token(Token = "0x40000F0")]
		public const int DefaultCapacity = 1500;

		// Token: 0x04000115 RID: 277
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F1")]
		internal byte[] buffer;

		// Token: 0x04000116 RID: 278
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000F2")]
		public int Position;

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F3")]
		internal readonly UTF8Encoding encoding;
	}
}
