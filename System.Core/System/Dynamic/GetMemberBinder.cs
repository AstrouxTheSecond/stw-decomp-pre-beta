using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents the dynamic get member operation at the call site, providing the binding semantic and the details about the operation.</summary>
	// Token: 0x02000259 RID: 601
	[Token(Token = "0x2000259")]
	public abstract class GetMemberBinder : DynamicMetaObjectBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Dynamic.GetMemberBinder" />.</summary>
		/// <param name="name">The name of the member to obtain.</param>
		/// <param name="ignoreCase">Is true if the name should be matched ignoring case; false otherwise.</param>
		// Token: 0x06000B71 RID: 2929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B71")]
		[Address(RVA = "0x471950", Offset = "0x470D50", VA = "0x10471950")]
		protected GetMemberBinder(string name, bool ignoreCase)
		{
		}

		/// <summary>The result type of the operation.</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the result type of the operation.</returns>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025E")]
		public sealed override Type ReturnType
		{
			[Token(Token = "0x6000B72")]
			[Address(RVA = "0x471A20", Offset = "0x470E20", VA = "0x10471A20", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the member to obtain.</summary>
		/// <returns>The name of the member to obtain.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025F")]
		public string Name
		{
			[Token(Token = "0x6000B73")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value indicating if the string comparison should ignore the case of the member name.</summary>
		/// <returns>True if the case is ignored, otherwise false.</returns>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000061B0 File Offset: 0x000043B0
		[Token(Token = "0x17000260")]
		public bool IgnoreCase
		{
			[Token(Token = "0x6000B74")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Performs the binding of the dynamic get member operation if the target dynamic object cannot bind.</summary>
		/// <param name="target">The target of the dynamic get member operation.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B75 RID: 2933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B75")]
		[Address(RVA = "0x471920", Offset = "0x470D20", VA = "0x10471920")]
		public DynamicMetaObject FallbackGetMember(DynamicMetaObject target)
		{
			return null;
		}

		/// <summary>When overridden in the derived class, performs the binding of the dynamic get member operation if the target dynamic object cannot bind.</summary>
		/// <param name="target">The target of the dynamic get member operation.</param>
		/// <param name="errorSuggestion">The binding result to use if binding fails, or null.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B76 RID: 2934
		[Token(Token = "0x6000B76")]
		[Address(Slot = "9")]
		public abstract DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion);

		/// <summary>Performs the binding of the dynamic get member operation.</summary>
		/// <param name="target">The target of the dynamic get member operation.</param>
		/// <param name="args">An array of arguments of the dynamic get member operation.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B77 RID: 2935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B77")]
		[Address(RVA = "0x471830", Offset = "0x470C30", VA = "0x10471830", Slot = "7")]
		public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args)
		{
			return null;
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000061C8 File Offset: 0x000043C8
		[Token(Token = "0x17000261")]
		internal sealed override bool IsStandardBinder
		{
			[Token(Token = "0x6000B78")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000420 RID: 1056
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000420")]
		[CompilerGenerated]
		private readonly string <Name>k__BackingField;

		// Token: 0x04000421 RID: 1057
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000421")]
		[CompilerGenerated]
		private readonly bool <IgnoreCase>k__BackingField;
	}
}
