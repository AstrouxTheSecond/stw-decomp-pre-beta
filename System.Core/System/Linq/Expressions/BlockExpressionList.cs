using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000069")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class BlockExpressionList : IList<Expression>, ICollection<Expression>, IEnumerable<Expression>, IEnumerable
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal BlockExpressionList(BlockExpression provider, Expression arg0)
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x451550", Offset = "0x450950", VA = "0x10451550", Slot = "6")]
		public int IndexOf(Expression item)
		{
			return 0;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x4515D0", Offset = "0x4509D0", VA = "0x104515D0", Slot = "7")]
		[ExcludeFromCodeCoverage]
		public void Insert(int index, Expression item)
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x451610", Offset = "0x450A10", VA = "0x10451610", Slot = "8")]
		[ExcludeFromCodeCoverage]
		public void RemoveAt(int index)
		{
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060002BB RID: 699 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700005C")]
		public Expression Item
		{
			[Token(Token = "0x60002BA")]
			[Address(RVA = "0x4516D0", Offset = "0x450AD0", VA = "0x104516D0", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002BB")]
			[Address(RVA = "0x451710", Offset = "0x450B10", VA = "0x10451710", Slot = "5")]
			[ExcludeFromCodeCoverage]
			set
			{
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x451230", Offset = "0x450630", VA = "0x10451230", Slot = "11")]
		[ExcludeFromCodeCoverage]
		public void Add(Expression item)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x451270", Offset = "0x450670", VA = "0x10451270", Slot = "12")]
		[ExcludeFromCodeCoverage]
		public void Clear()
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x4512B0", Offset = "0x4506B0", VA = "0x104512B0", Slot = "13")]
		public bool Contains(Expression item)
		{
			return default(bool);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x451340", Offset = "0x450740", VA = "0x10451340", Slot = "14")]
		public void CopyTo(Expression[] array, int index)
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x1700005D")]
		public int Count
		{
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0x212290", Offset = "0x211690", VA = "0x10212290", Slot = "9")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x1700005E")]
		[ExcludeFromCodeCoverage]
		public bool IsReadOnly
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x451690", Offset = "0x450A90", VA = "0x10451690", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x451650", Offset = "0x450A50", VA = "0x10451650", Slot = "15")]
		[ExcludeFromCodeCoverage]
		public bool Remove(Expression item)
		{
			return default(bool);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x451500", Offset = "0x450900", VA = "0x10451500", Slot = "16")]
		public IEnumerator<Expression> GetEnumerator()
		{
			return null;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x451500", Offset = "0x450900", VA = "0x10451500", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000CC")]
		private readonly BlockExpression _block;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000CD")]
		private readonly Expression _arg0;

		// Token: 0x0200006A RID: 106
		[Token(Token = "0x200006A")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__18 : IEnumerator<Expression>, IDisposable, IEnumerator
		{
			// Token: 0x060002C5 RID: 709 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetEnumerator>d__18(int <>1__state)
			{
			}

			// Token: 0x060002C6 RID: 710 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060002C7 RID: 711 RVA: 0x00002A00 File Offset: 0x00000C00
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x4752B0", Offset = "0x4746B0", VA = "0x104752B0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700005F")]
			Expression IEnumerator<Expression>.Current
			{
				[Token(Token = "0x60002C8")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60002C9")]
			[Address(RVA = "0x475370", Offset = "0x474770", VA = "0x10475370", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060002CA RID: 714 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000060")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60002CA")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040000CE RID: 206
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000CE")]
			private int <>1__state;

			// Token: 0x040000CF RID: 207
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000CF")]
			private Expression <>2__current;

			// Token: 0x040000D0 RID: 208
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000D0")]
			public BlockExpressionList <>4__this;

			// Token: 0x040000D1 RID: 209
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000D1")]
			private int <i>5__1;
		}
	}
}
