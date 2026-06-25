using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines the member of a type that is the default member used by <see cref="M:System.Type.InvokeMember(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Object,System.Object[],System.Reflection.ParameterModifier[],System.Globalization.CultureInfo,System.String[])" />.</summary>
	// Token: 0x0200020F RID: 527
	[Token(Token = "0x200020F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6FB0", Offset = "0x63B0")]
	[Serializable]
	public sealed class DefaultMemberAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.DefaultMemberAttribute" /> class.</summary>
		/// <param name="memberName">A <see langword="String" /> containing the name of the member to invoke. This may be a constructor, method, property, or field. A suitable invocation attribute must be specified when the member is invoked. The default member of a class can be specified by passing an empty <see langword="String" /> as the name of the member.  
		///  The default member of a type is marked with the <see langword="DefaultMemberAttribute" /> custom attribute or marked in COM in the usual way.</param>
		// Token: 0x060012C8 RID: 4808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012C8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultMemberAttribute(string memberName)
		{
		}

		/// <summary>Gets the name from the attribute.</summary>
		/// <returns>A string representing the member name.</returns>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001DC")]
		public string MemberName
		{
			[Token(Token = "0x60012C9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000A1E RID: 2590
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A1E")]
		private string m_memberName;
	}
}
