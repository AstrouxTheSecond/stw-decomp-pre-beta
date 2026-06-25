using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents an attribute of a toolbox item.</summary>
	// Token: 0x02000122 RID: 290
	[Token(Token = "0x2000122")]
	public class ToolboxItemAttribute : Attribute
	{
		/// <summary>Gets a value indicating whether the current value of the attribute is the default value for the attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the current value of the attribute is the default; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000675 RID: 1653 RVA: 0x000046E0 File Offset: 0x000028E0
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x84FB60", Offset = "0x84EF60", VA = "0x1084FB60", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemAttribute" /> class and specifies whether to use default initialization values.</summary>
		/// <param name="defaultType">
		///   <see langword="true" /> to create a toolbox item attribute for a default type; <see langword="false" /> to associate no default toolbox item support for this attribute.</param>
		// Token: 0x06000676 RID: 1654 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x84FD40", Offset = "0x84F140", VA = "0x1084FD40")]
		public ToolboxItemAttribute(bool defaultType)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemAttribute" /> class using the specified name of the type.</summary>
		/// <param name="toolboxItemTypeName">The names of the type of the toolbox item and of the assembly that contains the type.</param>
		// Token: 0x06000677 RID: 1655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x84FCC0", Offset = "0x84F0C0", VA = "0x1084FCC0")]
		public ToolboxItemAttribute(string toolboxItemTypeName)
		{
		}

		/// <summary>Gets or sets the name of the type of the current <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
		/// <returns>The fully qualified type name of the current toolbox item.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FC")]
		public string ToolboxItemTypeName
		{
			[Token(Token = "0x6000678")]
			[Address(RVA = "0x84FD90", Offset = "0x84F190", VA = "0x1084FD90")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000679 RID: 1657 RVA: 0x000046F8 File Offset: 0x000028F8
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x84FA50", Offset = "0x84EE50", VA = "0x1084FA50", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600067A RID: 1658 RVA: 0x00004710 File Offset: 0x00002910
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x84FB30", Offset = "0x84EF30", VA = "0x1084FB30", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600067B")]
		[Address(RVA = "0x84FBD0", Offset = "0x84EFD0", VA = "0x1084FBD0")]
		static ToolboxItemAttribute()
		{
		}

		// Token: 0x04000417 RID: 1047
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000417")]
		private string toolboxItemTypeName;

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemAttribute" /> class and sets the type to the default, <see cref="T:System.Drawing.Design.ToolboxItem" />. This field is read-only.</summary>
		// Token: 0x04000418 RID: 1048
		[Token(Token = "0x4000418")]
		public static readonly ToolboxItemAttribute Default;

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemAttribute" /> class and sets the type to <see langword="null" />. This field is read-only.</summary>
		// Token: 0x04000419 RID: 1049
		[Token(Token = "0x4000419")]
		public static readonly ToolboxItemAttribute None;
	}
}
