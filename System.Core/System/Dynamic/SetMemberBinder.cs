using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents the dynamic set member operation at the call site, providing the binding semantic and the details about the operation.</summary>
	// Token: 0x0200025B RID: 603
	[Token(Token = "0x200025B")]
	public abstract class SetMemberBinder : DynamicMetaObjectBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Dynamic.SetMemberBinder" />.</summary>
		/// <param name="name">The name of the member to obtain.</param>
		/// <param name="ignoreCase">Is true if the name should be matched ignoring case; false otherwise.</param>
		// Token: 0x06000B7A RID: 2938 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7A")]
		[Address(RVA = "0x471DA0", Offset = "0x4711A0", VA = "0x10471DA0")]
		protected SetMemberBinder(string name, bool ignoreCase)
		{
		}

		/// <summary>The result type of the operation.</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the result type of the operation.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000262")]
		public sealed override Type ReturnType
		{
			[Token(Token = "0x6000B7B")]
			[Address(RVA = "0x471E70", Offset = "0x471270", VA = "0x10471E70", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the member to obtain.</summary>
		/// <returns>The name of the member to obtain.</returns>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000263")]
		public string Name
		{
			[Token(Token = "0x6000B7C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value indicating if the string comparison should ignore the case of the member name.</summary>
		/// <returns>True if the case is ignored, otherwise false.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x000061E0 File Offset: 0x000043E0
		[Token(Token = "0x17000264")]
		public bool IgnoreCase
		{
			[Token(Token = "0x6000B7D")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Performs the binding of the dynamic set member operation.</summary>
		/// <param name="target">The target of the dynamic set member operation.</param>
		/// <param name="args">An array of arguments of the dynamic set member operation.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B7E RID: 2942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7E")]
		[Address(RVA = "0x471C00", Offset = "0x471000", VA = "0x10471C00", Slot = "7")]
		public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args)
		{
			return null;
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x000061F8 File Offset: 0x000043F8
		[Token(Token = "0x17000265")]
		internal sealed override bool IsStandardBinder
		{
			[Token(Token = "0x6000B7F")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Performs the binding of the dynamic set member operation if the target dynamic object cannot bind.</summary>
		/// <param name="target">The target of the dynamic set member operation.</param>
		/// <param name="value">The value to set to the member.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B80 RID: 2944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B80")]
		[Address(RVA = "0x471D70", Offset = "0x471170", VA = "0x10471D70")]
		public DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value)
		{
			return null;
		}

		/// <summary>Performs the binding of the dynamic set member operation if the target dynamic object cannot bind.</summary>
		/// <param name="target">The target of the dynamic set member operation.</param>
		/// <param name="value">The value to set to the member.</param>
		/// <param name="errorSuggestion">The binding result to use if binding fails, or null.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B81 RID: 2945
		[Token(Token = "0x6000B81")]
		[Address(Slot = "9")]
		public abstract DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion);

		// Token: 0x04000422 RID: 1058
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000422")]
		[CompilerGenerated]
		private readonly string <Name>k__BackingField;

		// Token: 0x04000423 RID: 1059
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000423")]
		[CompilerGenerated]
		private readonly bool <IgnoreCase>k__BackingField;
	}
}
