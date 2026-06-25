using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000076")]
	[Obsolete]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3A7B0", Offset = "0x39BB0")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x3A7B0", Offset = "0x39BB0")]
	[DebuggerTypeProxy(typeof(SpanDebugView<>))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x3A7B0", Offset = "0x39BB0")]
	public readonly ref struct Span<T>
	{
		// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CF")]
		[Address(RVA = "0xB44370", Offset = "0xB43770", VA = "0x10B44370")]
		public Span(T[] array)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x17000060")]
		public int Length
		{
			[Token(Token = "0x60002D0")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000061")]
		public T Item
		{
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0xB44670", Offset = "0xB43A70", VA = "0x10B44670")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0xB43E40", Offset = "0xB43240", VA = "0x10B43E40", Slot = "0")]
		[Obsolete]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0xB43EE0", Offset = "0xB432E0", VA = "0x10B43EE0", Slot = "2")]
		[Obsolete]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0xB44780", Offset = "0xB43B80", VA = "0x10B44780")]
		public static implicit operator Span<T>(T[] array)
		{
			return default(Span<T>);
		}

		// Token: 0x040001B5 RID: 437
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B5")]
		private readonly Pinnable<T> _pinnable;

		// Token: 0x040001B6 RID: 438
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B6")]
		private readonly IntPtr _byteOffset;

		// Token: 0x040001B7 RID: 439
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B7")]
		private readonly int _length;
	}
}
