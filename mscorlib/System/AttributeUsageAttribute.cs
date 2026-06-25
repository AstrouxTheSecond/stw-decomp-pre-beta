using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the usage of another attribute class. This class cannot be inherited.</summary>
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x3C840", Offset = "0x3BC40")]
	[AttributeUsage(AttributeTargets.Class)]
	[Serializable]
	public sealed class AttributeUsageAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AttributeUsageAttribute" /> class with the specified list of <see cref="T:System.AttributeTargets" />, the <see cref="P:System.AttributeUsageAttribute.AllowMultiple" /> value, and the <see cref="P:System.AttributeUsageAttribute.Inherited" /> value.</summary>
		/// <param name="validOn">The set of values combined using a bitwise OR operation to indicate which program elements are valid.</param>
		// Token: 0x060004D9 RID: 1241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x991470", Offset = "0x990870", VA = "0x10991470")]
		public AttributeUsageAttribute(AttributeTargets validOn)
		{
		}

		/// <summary>Gets or sets a Boolean value indicating whether more than one instance of the indicated attribute can be specified for a single program element.</summary>
		/// <returns>
		///   <see langword="true" /> if more than one instance is allowed to be specified; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00004020 File Offset: 0x00002220
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008D")]
		public bool AllowMultiple
		{
			[Token(Token = "0x60004DA")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004DB")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that determines whether the indicated attribute is inherited by derived classes and overriding members.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute can be inherited by derived classes and overriding members; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00004038 File Offset: 0x00002238
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008E")]
		public bool Inherited
		{
			[Token(Token = "0x60004DC")]
			[Address(RVA = "0x640380", Offset = "0x63F780", VA = "0x10640380")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004DD")]
			[Address(RVA = "0x6406F0", Offset = "0x63FAF0", VA = "0x106406F0")]
			set
			{
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x991410", Offset = "0x990810", VA = "0x10991410")]
		static AttributeUsageAttribute()
		{
		}

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000202")]
		internal AttributeTargets m_attributeTarget;

		// Token: 0x04000203 RID: 515
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000203")]
		internal bool m_allowMultiple;

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000204")]
		internal bool m_inherited;

		// Token: 0x04000205 RID: 517
		[Token(Token = "0x4000205")]
		internal static AttributeUsageAttribute Default;
	}
}
