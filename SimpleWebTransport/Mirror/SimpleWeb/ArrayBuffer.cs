using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000B")]
	public sealed class ArrayBuffer : IDisposable
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002118 File Offset: 0x00000318
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000002")]
		public int count
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
		public void SetReleasesRequired(int required)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xFE9B20", Offset = "0xFE8F20", VA = "0x10FE9B20")]
		public ArrayBuffer(IBufferOwner owner, int size)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xFE99D0", Offset = "0xFE8DD0", VA = "0x10FE99D0")]
		public void Release()
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000037")]
		[Address(RVA = "0xFE99C0", Offset = "0xFE8DC0", VA = "0x10FE99C0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000038")]
		[Address(RVA = "0xFE9930", Offset = "0xFE8D30", VA = "0x10FE9930")]
		public void CopyTo(byte[] target, int offset)
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xFE98F0", Offset = "0xFE8CF0", VA = "0x10FE98F0")]
		public void CopyFrom(ArraySegment<byte> segment)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xFE9860", Offset = "0xFE8C60", VA = "0x10FE9860")]
		public void CopyFrom(byte[] source, int offset, int length)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600003B")]
		[Address(RVA = "0xFE97C0", Offset = "0xFE8BC0", VA = "0x10FE97C0")]
		public void CopyFrom(IntPtr bufferPtr, int length)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600003C")]
		[Address(RVA = "0xFE9AA0", Offset = "0xFE8EA0", VA = "0x10FE9AA0")]
		public ArraySegment<byte> ToSegment()
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xFE9B00", Offset = "0xFE8F00", VA = "0x10FE9B00")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		internal void Validate(int arraySize)
		{
		}

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000016")]
		private readonly IBufferOwner owner;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000017")]
		public readonly byte[] array;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000018")]
		[CompilerGenerated]
		private int <count>k__BackingField;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000019")]
		private int releasesRequired;
	}
}
