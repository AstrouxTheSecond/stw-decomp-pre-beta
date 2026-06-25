using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents the dynamic binding and a binding logic of an object participating in the dynamic binding.</summary>
	// Token: 0x02000254 RID: 596
	[Token(Token = "0x2000254")]
	public class DynamicMetaObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Dynamic.DynamicMetaObject" /> class.</summary>
		/// <param name="expression">The expression representing this <see cref="T:System.Dynamic.DynamicMetaObject" /> during the dynamic binding process.</param>
		/// <param name="restrictions">The set of binding restrictions under which the binding is valid.</param>
		// Token: 0x06000B47 RID: 2887 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0x453F40", Offset = "0x453340", VA = "0x10453F40")]
		public DynamicMetaObject(Expression expression, BindingRestrictions restrictions)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Dynamic.DynamicMetaObject" /> class.</summary>
		/// <param name="expression">The expression representing this <see cref="T:System.Dynamic.DynamicMetaObject" /> during the dynamic binding process.</param>
		/// <param name="restrictions">The set of binding restrictions under which the binding is valid.</param>
		/// <param name="value">The runtime value represented by the <see cref="T:System.Dynamic.DynamicMetaObject" />.</param>
		// Token: 0x06000B48 RID: 2888 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0x454000", Offset = "0x453400", VA = "0x10454000")]
		public DynamicMetaObject(Expression expression, BindingRestrictions restrictions, object value)
		{
		}

		/// <summary>The expression representing the <see cref="T:System.Dynamic.DynamicMetaObject" /> during the dynamic binding process.</summary>
		/// <returns>The expression representing the <see cref="T:System.Dynamic.DynamicMetaObject" /> during the dynamic binding process.</returns>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000254")]
		public Expression Expression
		{
			[Token(Token = "0x6000B49")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The set of binding restrictions under which the binding is valid.</summary>
		/// <returns>The set of binding restrictions.</returns>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000255")]
		public BindingRestrictions Restrictions
		{
			[Token(Token = "0x6000B4A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The runtime value represented by this <see cref="T:System.Dynamic.DynamicMetaObject" />.</summary>
		/// <returns>The runtime value represented by this <see cref="T:System.Dynamic.DynamicMetaObject" />.</returns>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000256")]
		public object Value
		{
			[Token(Token = "0x6000B4B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Dynamic.DynamicMetaObject" /> has the runtime value.</summary>
		/// <returns>True if the <see cref="T:System.Dynamic.DynamicMetaObject" /> has the runtime value, otherwise false.</returns>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000060C0 File Offset: 0x000042C0
		[Token(Token = "0x17000257")]
		public bool HasValue
		{
			[Token(Token = "0x6000B4C")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Performs the binding of the dynamic get member operation.</summary>
		/// <param name="binder">An instance of the <see cref="T:System.Dynamic.GetMemberBinder" /> that represents the details of the dynamic operation.</param>
		/// <returns>The new <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B4D RID: 2893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4D")]
		[Address(RVA = "0x453B80", Offset = "0x452F80", VA = "0x10453B80", Slot = "4")]
		public virtual DynamicMetaObject BindGetMember(GetMemberBinder binder)
		{
			return null;
		}

		/// <summary>Performs the binding of the dynamic set member operation.</summary>
		/// <param name="binder">An instance of the <see cref="T:System.Dynamic.SetMemberBinder" /> that represents the details of the dynamic operation.</param>
		/// <param name="value">The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the value for the set member operation.</param>
		/// <returns>The new <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B4E RID: 2894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4E")]
		[Address(RVA = "0x453C20", Offset = "0x453020", VA = "0x10453C20", Slot = "5")]
		public virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
		{
			return null;
		}

		/// <summary>Returns the enumeration of all dynamic member names.</summary>
		/// <returns>The list of dynamic member names.</returns>
		// Token: 0x06000B4F RID: 2895 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4F")]
		[Address(RVA = "0x453ED0", Offset = "0x4532D0", VA = "0x10453ED0", Slot = "6")]
		public virtual IEnumerable<string> GetDynamicMemberNames()
		{
			return null;
		}

		/// <summary>Creates a meta-object for the specified object.</summary>
		/// <param name="value">The object to get a meta-object for.</param>
		/// <param name="expression">The expression representing this <see cref="T:System.Dynamic.DynamicMetaObject" /> during the dynamic binding process.</param>
		/// <returns>If the given object implements <see cref="T:System.Dynamic.IDynamicMetaObjectProvider" /> and is not a remote object from outside the current AppDomain, returns the object's specific meta-object returned by <see cref="M:System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(System.Linq.Expressions.Expression)" />. Otherwise a plain new meta-object with no restrictions is created and returned.</returns>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B50")]
		[Address(RVA = "0x453CC0", Offset = "0x4530C0", VA = "0x10453CC0")]
		public static DynamicMetaObject Create(object value, Expression expression)
		{
			return null;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B51")]
		[Address(RVA = "0x453F00", Offset = "0x453300", VA = "0x10453F00")]
		static DynamicMetaObject()
		{
		}

		/// <summary>Represents an empty array of type <see cref="T:System.Dynamic.DynamicMetaObject" />. This field is read only.</summary>
		// Token: 0x04000409 RID: 1033
		[Token(Token = "0x4000409")]
		public static readonly DynamicMetaObject[] EmptyMetaObjects;

		// Token: 0x0400040A RID: 1034
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400040A")]
		[CompilerGenerated]
		private readonly Expression <Expression>k__BackingField;

		// Token: 0x0400040B RID: 1035
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400040B")]
		[CompilerGenerated]
		private readonly BindingRestrictions <Restrictions>k__BackingField;

		// Token: 0x0400040C RID: 1036
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400040C")]
		[CompilerGenerated]
		private readonly object <Value>k__BackingField;

		// Token: 0x0400040D RID: 1037
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400040D")]
		[CompilerGenerated]
		private readonly bool <HasValue>k__BackingField;
	}
}
