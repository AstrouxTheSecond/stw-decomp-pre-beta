using System;
using Cpp2IlInjected;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Indicates the base serializer to use for a root designer object. This class cannot be inherited.</summary>
	// Token: 0x0200012E RID: 302
	[Token(Token = "0x200012E")]
	[Obsolete]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x10B00", Offset = "0xFF00")]
	public sealed class RootDesignerSerializerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.RootDesignerSerializerAttribute" /> class using the specified attributes.</summary>
		/// <param name="serializerTypeName">The fully qualified name of the data type of the serializer.</param>
		/// <param name="baseSerializerTypeName">The name of the base type of the serializer. A class can include multiple serializers as they all have different base types.</param>
		/// <param name="reloadable">
		///   <see langword="true" /> if this serializer supports dynamic reloading of the document; otherwise, <see langword="false" />.</param>
		// Token: 0x06000693 RID: 1683 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x7B3870", Offset = "0x7B2C70", VA = "0x107B3870")]
		public RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable)
		{
		}

		/// <summary>Gets a unique ID for this attribute type.</summary>
		/// <returns>An object containing a unique ID for this attribute type.</returns>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FD")]
		public override object TypeId
		{
			[Token(Token = "0x6000694")]
			[Address(RVA = "0x7B38A0", Offset = "0x7B2CA0", VA = "0x107B38A0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400041F RID: 1055
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400041F")]
		private bool reloadable;

		// Token: 0x04000420 RID: 1056
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000420")]
		private string serializerTypeName;

		// Token: 0x04000421 RID: 1057
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000421")]
		private string serializerBaseTypeName;

		// Token: 0x04000422 RID: 1058
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000422")]
		private string typeId;
	}
}
