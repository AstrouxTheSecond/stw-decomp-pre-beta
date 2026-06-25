using System;
using Cpp2IlInjected;

namespace System.Security.Permissions
{
	/// <summary>Allows security actions for <see cref="T:System.Security.Permissions.SecurityPermission" /> to be applied to code using declarative security. This class cannot be inherited.</summary>
	// Token: 0x02000388 RID: 904
	[Token(Token = "0x2000388")]
	[Obsolete]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x22330", Offset = "0x21730")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x22330", Offset = "0x21730")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
	[Serializable]
	public sealed class SecurityPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Gets or sets a value indicating whether permission to bypass code verification is declared.</summary>
		/// <returns>
		///   <see langword="true" /> if permission to bypass code verification is declared; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000429 RID: 1065
		// (set) Token: 0x06001E90 RID: 7824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000429")]
		public bool SkipVerification
		{
			[Token(Token = "0x6001E90")]
			[Address(RVA = "0xABA840", Offset = "0xAB9C40", VA = "0x10ABA840")]
			set
			{
			}
		}

		// Token: 0x04001126 RID: 4390
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001126")]
		private SecurityPermissionFlag m_Flags;
	}
}
