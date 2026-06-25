using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	[DebuggerTypeProxy(typeof(SpanDebugView<>))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x39250", Offset = "0x38650")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x39250", Offset = "0x38650")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x39250", Offset = "0x38650")]
	public readonly ref struct ReadOnlySpan<T>
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0xAAD860", Offset = "0xAACC60", VA = "0x10AAD860")]
		public ReadOnlySpan(T[] array)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0xAADAA0", Offset = "0xAACEA0", VA = "0x10AADAA0")]
		public unsafe ReadOnlySpan(void* pointer, int length)
		{
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002CA RID: 714 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x1700005E")]
		public int Length
		{
			[Token(Token = "0x60002CA")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700005F")]
		public T Item
		{
			[Token(Token = "0x60002CB")]
			[Address(RVA = "0xAADDA0", Offset = "0xAAD1A0", VA = "0x10AADDA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0xAAD640", Offset = "0xAACA40", VA = "0x10AAD640", Slot = "0")]
		[Obsolete]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0xAAD730", Offset = "0xAACB30", VA = "0x10AAD730", Slot = "2")]
		[Obsolete]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0xAAD4F0", Offset = "0xAAC8F0", VA = "0x10AAD4F0")]
		public T DangerousGetPinnableReference()
		{
			return null;
		}

		// Token: 0x040001B2 RID: 434
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B2")]
		private readonly Pinnable<T> _pinnable;

		// Token: 0x040001B3 RID: 435
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B3")]
		private readonly IntPtr _byteOffset;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B4")]
		private readonly int _length;
	}
}
