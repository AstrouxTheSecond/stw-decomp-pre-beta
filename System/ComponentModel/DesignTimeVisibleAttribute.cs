using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>
	///   <see cref="T:System.ComponentModel.DesignTimeVisibleAttribute" /> marks a component's visibility. If <see cref="F:System.ComponentModel.DesignTimeVisibleAttribute.Yes" /> is present, a visual designer can show this component on a designer.</summary>
	// Token: 0x020000D3 RID: 211
	[Token(Token = "0x20000D3")]
	public sealed class DesignTimeVisibleAttribute : Attribute
	{
		/// <summary>Creates a new <see cref="T:System.ComponentModel.DesignTimeVisibleAttribute" /> with the <see cref="P:System.ComponentModel.DesignTimeVisibleAttribute.Visible" /> property set to the given value in <paramref name="visible" />.</summary>
		/// <param name="visible">The value that the <see cref="P:System.ComponentModel.DesignTimeVisibleAttribute.Visible" /> property will be set against.</param>
		// Token: 0x0600049D RID: 1181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public DesignTimeVisibleAttribute(bool visible)
		{
		}

		/// <summary>Gets or sets whether the component should be shown at design time.</summary>
		/// <returns>
		///   <see langword="true" /> if this component should be shown at design time, or <see langword="false" /> if it shouldn't.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Token(Token = "0x170000A2")]
		public bool Visible
		{
			[Token(Token = "0x600049E")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An Object to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600049F RID: 1183 RVA: 0x00003E10 File Offset: 0x00002010
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x79EC00", Offset = "0x79E000", VA = "0x1079EC00", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004A0 RID: 1184 RVA: 0x00003E28 File Offset: 0x00002028
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x79EC60", Offset = "0x79E060", VA = "0x1079EC60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a value indicating if this instance is equal to the <see cref="F:System.ComponentModel.DesignTimeVisibleAttribute.Default" /> value.</summary>
		/// <returns>
		///   <see langword="true" />, if this instance is equal to the <see cref="F:System.ComponentModel.DesignTimeVisibleAttribute.Default" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004A1 RID: 1185 RVA: 0x00003E40 File Offset: 0x00002040
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x79ECF0", Offset = "0x79E0F0", VA = "0x1079ECF0", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x79ED60", Offset = "0x79E160", VA = "0x1079ED60")]
		static DesignTimeVisibleAttribute()
		{
		}

		// Token: 0x04000350 RID: 848
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000350")]
		private bool visible;

		/// <summary>Marks a component as visible in a visual designer.</summary>
		// Token: 0x04000351 RID: 849
		[Token(Token = "0x4000351")]
		public static readonly DesignTimeVisibleAttribute Yes;

		/// <summary>Marks a component as not visible in a visual designer.</summary>
		// Token: 0x04000352 RID: 850
		[Token(Token = "0x4000352")]
		public static readonly DesignTimeVisibleAttribute No;

		/// <summary>The default visibility which is <see langword="Yes" />.</summary>
		// Token: 0x04000353 RID: 851
		[Token(Token = "0x4000353")]
		public static readonly DesignTimeVisibleAttribute Default;
	}
}
