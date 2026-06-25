using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an initializer for a single element of an <see cref="T:System.Collections.IEnumerable" /> collection.</summary>
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000076")]
	public sealed class ElementInit : IArgumentProvider
	{
		/// <summary>Gets the instance method that is used to add an element to an <see cref="T:System.Collections.IEnumerable" /> collection.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> that represents an instance method that adds an element to a collection.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000075")]
		public MethodInfo AddMethod
		{
			[Token(Token = "0x60002F2")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of arguments that are passed to a method that adds an element to an <see cref="T:System.Collections.IEnumerable" /> collection.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Linq.Expressions.Expression" /> objects that represent the arguments for a method that adds an element to a collection.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000076")]
		public ReadOnlyCollection<Expression> Arguments
		{
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x4540C0", Offset = "0x4534C0", VA = "0x104540C0", Slot = "4")]
		public Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x17000077")]
		public int ArgumentCount
		{
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x454110", Offset = "0x453510", VA = "0x10454110", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E3")]
		[CompilerGenerated]
		private readonly MethodInfo <AddMethod>k__BackingField;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E4")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<Expression> <Arguments>k__BackingField;
	}
}
