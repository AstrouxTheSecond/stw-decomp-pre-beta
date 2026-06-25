using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Provides the base class from which the classes that represent bindings that are used to initialize members of a newly created object derive.</summary>
	// Token: 0x02000097 RID: 151
	[Token(Token = "0x2000097")]
	public abstract class MemberBinding
	{
		/// <summary>Gets the type of binding that is represented.</summary>
		/// <returns>One of the <see cref="T:System.Linq.Expressions.MemberBindingType" /> values.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x170000B2")]
		public MemberBindingType BindingType
		{
			[Token(Token = "0x600044E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return MemberBindingType.Assignment;
			}
		}

		/// <summary>Gets the field or property to be initialized.</summary>
		/// <returns>The <see cref="T:System.Reflection.MemberInfo" /> that represents the field or property to be initialized.</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		public MemberInfo Member
		{
			[Token(Token = "0x600044F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x04000173 RID: 371
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000173")]
		[CompilerGenerated]
		private readonly MemberBindingType <BindingType>k__BackingField;

		// Token: 0x04000174 RID: 372
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000174")]
		[CompilerGenerated]
		private readonly MemberInfo <Member>k__BackingField;
	}
}
