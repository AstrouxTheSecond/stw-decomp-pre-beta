using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the name of the property that an implementer of <see cref="T:System.ComponentModel.IExtenderProvider" /> offers to other components. This class cannot be inherited</summary>
	// Token: 0x020000FE RID: 254
	[Token(Token = "0x20000FE")]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ProvidePropertyAttribute : Attribute
	{
		/// <summary>Gets the name of a property that this class provides.</summary>
		/// <returns>The name of a property that this class provides.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E0")]
		public string PropertyName
		{
			[Token(Token = "0x6000590")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the data type this property can extend.</summary>
		/// <returns>The name of the data type this property can extend.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E1")]
		public string ReceiverTypeName
		{
			[Token(Token = "0x6000591")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x040003B4 RID: 948
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B4")]
		private readonly string propertyName;

		// Token: 0x040003B5 RID: 949
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003B5")]
		private readonly string receiverTypeName;
	}
}
