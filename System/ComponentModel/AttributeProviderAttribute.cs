using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Enables attribute redirection. This class cannot be inherited.</summary>
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	public class AttributeProviderAttribute : Attribute
	{
		/// <summary>Gets the assembly qualified type name passed into the constructor.</summary>
		/// <returns>The assembly qualified name of the type specified in the constructor.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000093")]
		public string TypeName
		{
			[Token(Token = "0x6000454")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the property for which attributes will be retrieved.</summary>
		/// <returns>The name of the property for which attributes will be retrieved.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000094")]
		public string PropertyName
		{
			[Token(Token = "0x6000455")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000337 RID: 823
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000337")]
		private string _typeName;

		// Token: 0x04000338 RID: 824
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000338")]
		private string _propertyName;
	}
}
