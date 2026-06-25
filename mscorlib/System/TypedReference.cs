using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Describes objects that contain both a managed pointer to a location and a runtime representation of the type that may be stored at that location.</summary>
	// Token: 0x02000147 RID: 327
	[Token(Token = "0x2000147")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	public struct TypedReference
	{
		/// <summary>Makes a <see langword="TypedReference" /> for a field identified by a specified object and list of field descriptions.</summary>
		/// <param name="target">An object that contains the field described by the first element of <paramref name="flds" />.</param>
		/// <param name="flds">A list of field descriptions where each element describes a field that contains the field described by the succeeding element. Each described field must be a value type. The field descriptions must be <see langword="RuntimeFieldInfo" /> objects supplied by the type system.</param>
		/// <returns>A <see cref="T:System.TypedReference" /> for the field described by the last element of <paramref name="flds" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="target" /> or <paramref name="flds" /> is <see langword="null" />.  
		/// -or-  
		/// An element of <paramref name="flds" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="flds" /> array has no elements.  
		///  -or-  
		///  An element of <paramref name="flds" /> is not a <see langword="RuntimeFieldInfo" /> object.  
		///  -or-  
		///  The <see cref="P:System.Reflection.FieldInfo.IsInitOnly" /> or <see cref="P:System.Reflection.FieldInfo.IsStatic" /> property of an element of <paramref name="flds" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.MissingMemberException">Parameter <paramref name="target" /> does not contain the field described by the first element of <paramref name="flds" />, or an element of <paramref name="flds" /> describes a field that is not contained in the field described by the succeeding element of <paramref name="flds" />.  
		///  -or-  
		///  The field described by an element of <paramref name="flds" /> is not a value type.</exception>
		// Token: 0x06000D02 RID: 3330 RVA: 0x0000B358 File Offset: 0x00009558
		[Token(Token = "0x6000D02")]
		[Address(RVA = "0xFF6780", Offset = "0xFF5B80", VA = "0x10FF6780")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static TypedReference MakeTypedReference(object target, FieldInfo[] flds)
		{
			return default(TypedReference);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0000B370 File Offset: 0x00009570
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0xFF6750", Offset = "0xFF5B50", VA = "0x10FF6750")]
		private static TypedReference MakeTypedReferenceInternal(object target, FieldInfo[] fields)
		{
			return default(TypedReference);
		}

		/// <summary>Returns the hash code of this object.</summary>
		/// <returns>The hash code of this object.</returns>
		// Token: 0x06000D04 RID: 3332 RVA: 0x0000B388 File Offset: 0x00009588
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0xFF66B0", Offset = "0xFF5AB0", VA = "0x10FF66B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Checks if this object is equal to the specified object.</summary>
		/// <param name="o">The object with which to compare the current object.</param>
		/// <returns>
		///   <see langword="true" /> if this object is equal to the specified object; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented.</exception>
		// Token: 0x06000D05 RID: 3333 RVA: 0x0000B3A0 File Offset: 0x000095A0
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0xFF6650", Offset = "0xFF5A50", VA = "0x10FF6650", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0000B3B8 File Offset: 0x000095B8
		[Token(Token = "0x17000137")]
		internal bool IsNull
		{
			[Token(Token = "0x6000D06")]
			[Address(RVA = "0xFF6BD0", Offset = "0xFF5FD0", VA = "0x10FF6BD0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Converts the specified value to a <see langword="TypedReference" />. This method is not supported.</summary>
		/// <param name="target">The target of the conversion.</param>
		/// <param name="value">The value to be converted.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06000D07 RID: 3335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D07")]
		[Address(RVA = "0xFF6B80", Offset = "0xFF5F80", VA = "0x10FF6B80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static void SetTypedReference(TypedReference target, object value)
		{
		}

		// Token: 0x04000544 RID: 1348
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000544")]
		private RuntimeTypeHandle type;

		// Token: 0x04000545 RID: 1349
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000545")]
		private IntPtr Value;

		// Token: 0x04000546 RID: 1350
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000546")]
		private IntPtr Type;
	}
}
