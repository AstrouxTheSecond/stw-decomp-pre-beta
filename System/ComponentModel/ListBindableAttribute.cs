using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies that a list can be used as a data source. A visual designer should use this attribute to determine whether to display a particular list in a data-binding picker. This class cannot be inherited.</summary>
	// Token: 0x020000F2 RID: 242
	[Token(Token = "0x20000F2")]
	public sealed class ListBindableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListBindableAttribute" /> class using a value to indicate whether the list is bindable.</summary>
		/// <param name="listBindable">
		///   <see langword="true" /> if the list is bindable; otherwise, <see langword="false" />.</param>
		// Token: 0x0600051D RID: 1309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600051D")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public ListBindableAttribute(bool listBindable)
		{
		}

		/// <summary>Gets whether the list is bindable.</summary>
		/// <returns>
		///   <see langword="true" /> if the list is bindable; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00004158 File Offset: 0x00002358
		[Token(Token = "0x170000C2")]
		public bool ListBindable
		{
			[Token(Token = "0x600051E")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns whether the object passed is equal to this <see cref="T:System.ComponentModel.ListBindableAttribute" />.</summary>
		/// <param name="obj">The object to test equality with.</param>
		/// <returns>
		///   <see langword="true" /> if the object passed is equal to this <see cref="T:System.ComponentModel.ListBindableAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600051F RID: 1311 RVA: 0x00004170 File Offset: 0x00002370
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x7A3D60", Offset = "0x7A3160", VA = "0x107A3D60", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.ListBindableAttribute" />.</returns>
		// Token: 0x06000520 RID: 1312 RVA: 0x00004188 File Offset: 0x00002388
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns whether <see cref="P:System.ComponentModel.ListBindableAttribute.ListBindable" /> is set to the default value.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="P:System.ComponentModel.ListBindableAttribute.ListBindable" /> is set to the default value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000521 RID: 1313 RVA: 0x000041A0 File Offset: 0x000023A0
		[Token(Token = "0x6000521")]
		[Address(RVA = "0x7A3DC0", Offset = "0x7A31C0", VA = "0x107A3DC0", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000522")]
		[Address(RVA = "0x7A3E30", Offset = "0x7A3230", VA = "0x107A3E30")]
		static ListBindableAttribute()
		{
		}

		/// <summary>Specifies that the list is bindable. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000381 RID: 897
		[Token(Token = "0x4000381")]
		public static readonly ListBindableAttribute Yes;

		/// <summary>Specifies that the list is not bindable. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000382 RID: 898
		[Token(Token = "0x4000382")]
		public static readonly ListBindableAttribute No;

		/// <summary>Represents the default value for <see cref="T:System.ComponentModel.ListBindableAttribute" />.</summary>
		// Token: 0x04000383 RID: 899
		[Token(Token = "0x4000383")]
		public static readonly ListBindableAttribute Default;

		// Token: 0x04000384 RID: 900
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000384")]
		private bool listBindable;

		// Token: 0x04000385 RID: 901
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000385")]
		private bool isDefault;
	}
}
