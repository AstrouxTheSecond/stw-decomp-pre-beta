using System;
using System.Text;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200003E")]
	public class NetworkReader
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x17000040")]
		public int Remaining
		{
			[Token(Token = "0x60001BE")]
			[Address(RVA = "0x61E490", Offset = "0x61D890", VA = "0x1061E490")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x17000041")]
		public int Capacity
		{
			[Token(Token = "0x60001BF")]
			[Address(RVA = "0x61E460", Offset = "0x61D860", VA = "0x1061E460")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x17000042")]
		[Obsolete]
		public int Length
		{
			[Token(Token = "0x60001C0")]
			[Address(RVA = "0x61E460", Offset = "0x61D860", VA = "0x1061E460")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x61DF20", Offset = "0x61D320", VA = "0x1061DF20")]
		public NetworkReader(ArraySegment<byte> segment)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x61E3C0", Offset = "0x61D7C0", VA = "0x1061E3C0")]
		public NetworkReader(byte[] bytes)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x61E2F0", Offset = "0x61D6F0", VA = "0x1061E2F0")]
		public void SetBuffer(ArraySegment<byte> segment)
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x61E270", Offset = "0x61D670", VA = "0x1061E270")]
		public void SetBuffer(byte[] bytes)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x271B40", Offset = "0x270F40", VA = "0x10271B40")]
		internal T ReadBlittable<T>() where T : struct
		{
			return null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x5A5740", Offset = "0x5A4B40", VA = "0x105A5740")]
		internal T? ReadBlittableNullable<T>() where T : struct
		{
			return null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x61DF90", Offset = "0x61D390", VA = "0x1061DF90")]
		public byte ReadByte()
		{
			return 0;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x61E0F0", Offset = "0x61D4F0", VA = "0x1061E0F0")]
		public byte[] ReadBytes(byte[] bytes, int count)
		{
			return null;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x61DFE0", Offset = "0x61D3E0", VA = "0x1061DFE0")]
		public ArraySegment<byte> ReadBytesSegment(int count)
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x273350", Offset = "0x272750", VA = "0x10273350")]
		public T Read<T>()
		{
			return null;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x61E310", Offset = "0x61D710", VA = "0x1061E310", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000ED RID: 237
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000CE")]
		internal ArraySegment<byte> buffer;

		// Token: 0x040000EE RID: 238
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000CF")]
		public int Position;

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000D0")]
		internal readonly UTF8Encoding encoding;
	}
}
