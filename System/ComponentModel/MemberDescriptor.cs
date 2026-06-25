using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents a class member, such as a property or event. This is an abstract base class.</summary>
	// Token: 0x020000F7 RID: 247
	[Token(Token = "0x20000F7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class MemberDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.MemberDescriptor" /> class with the specified name of the member and an array of attributes.</summary>
		/// <param name="name">The name of the member.</param>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that contains the member attributes.</param>
		/// <exception cref="T:System.ArgumentException">The name is an empty string ("") or <see langword="null" />.</exception>
		// Token: 0x06000536 RID: 1334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000536")]
		[Address(RVA = "0x7A57E0", Offset = "0x7A4BE0", VA = "0x107A57E0")]
		protected MemberDescriptor(string name, Attribute[] attributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.MemberDescriptor" /> class with the name in the specified <see cref="T:System.ComponentModel.MemberDescriptor" /> and the attributes in both the old <see cref="T:System.ComponentModel.MemberDescriptor" /> and the <see cref="T:System.Attribute" /> array.</summary>
		/// <param name="oldMemberDescriptor">A <see cref="T:System.ComponentModel.MemberDescriptor" /> that has the name of the member and its attributes.</param>
		/// <param name="newAttributes">An array of <see cref="T:System.Attribute" /> objects with the attributes you want to add to the member.</param>
		// Token: 0x06000537 RID: 1335 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x7A5940", Offset = "0x7A4D40", VA = "0x107A5940")]
		protected MemberDescriptor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes)
		{
		}

		/// <summary>Gets or sets an array of attributes.</summary>
		/// <returns>An array of type <see cref="T:System.Attribute" /> that contains the attributes of this member.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C7")]
		protected virtual Attribute[] AttributeArray
		{
			[Token(Token = "0x6000538")]
			[Address(RVA = "0x7A5C90", Offset = "0x7A5090", VA = "0x107A5C90", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000539")]
			[Address(RVA = "0x7A5ED0", Offset = "0x7A52D0", VA = "0x107A5ED0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Gets the collection of attributes for this member.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> that provides the attributes for this member, or an empty collection if there are no attributes in the <see cref="P:System.ComponentModel.MemberDescriptor.AttributeArray" />.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		public virtual AttributeCollection Attributes
		{
			[Token(Token = "0x600053A")]
			[Address(RVA = "0x7A5CB0", Offset = "0x7A50B0", VA = "0x107A5CB0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the member.</summary>
		/// <returns>The name of the member.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C9")]
		public virtual string Name
		{
			[Token(Token = "0x600053B")]
			[Address(RVA = "0x7A5E90", Offset = "0x7A5290", VA = "0x107A5E90", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the hash code for the name of the member, as specified in <see cref="M:System.String.GetHashCode" />.</summary>
		/// <returns>The hash code for the name of the member.</returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00004200 File Offset: 0x00002400
		[Token(Token = "0x170000CA")]
		protected virtual int NameHashCode
		{
			[Token(Token = "0x600053C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the name that can be displayed in a window, such as a Properties window.</summary>
		/// <returns>The name to display for the member.</returns>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CB")]
		public virtual string DisplayName
		{
			[Token(Token = "0x600053D")]
			[Address(RVA = "0x7A5D90", Offset = "0x7A5190", VA = "0x107A5D90", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x7A4D30", Offset = "0x7A4130", VA = "0x107A4D30")]
		private void CheckAttributesValid()
		{
		}

		/// <summary>Creates a collection of attributes using the array of attributes passed to the constructor.</summary>
		/// <returns>A new <see cref="T:System.ComponentModel.AttributeCollection" /> that contains the <see cref="P:System.ComponentModel.MemberDescriptor.AttributeArray" /> attributes.</returns>
		// Token: 0x0600053F RID: 1343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x7A4DE0", Offset = "0x7A41E0", VA = "0x107A4DE0", Slot = "10")]
		protected virtual AttributeCollection CreateAttributeCollection()
		{
			return null;
		}

		/// <summary>Compares this instance to the given object to see if they are equivalent.</summary>
		/// <param name="obj">The object to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000540 RID: 1344 RVA: 0x00004218 File Offset: 0x00002418
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x7A4E40", Offset = "0x7A4240", VA = "0x107A4E40", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, adds the attributes of the inheriting class to the specified list of attributes in the parent class.</summary>
		/// <param name="attributeList">An <see cref="T:System.Collections.IList" /> that lists the attributes in the parent class. Initially, this is empty.</param>
		// Token: 0x06000541 RID: 1345 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x7A5070", Offset = "0x7A4470", VA = "0x107A5070", Slot = "11")]
		protected virtual void FillAttributes(IList attributeList)
		{
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x7A5150", Offset = "0x7A4550", VA = "0x107A5150")]
		private void FilterAttributesIfNeeded()
		{
		}

		/// <summary>Finds the given method through reflection, searching only for public methods.</summary>
		/// <param name="componentClass">The component that contains the method.</param>
		/// <param name="name">The name of the method to find.</param>
		/// <param name="args">An array of parameters for the method, used to choose between overloaded methods.</param>
		/// <param name="returnType">The type to return for the method.</param>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> that represents the method, or <see langword="null" /> if the method is not found.</returns>
		// Token: 0x06000543 RID: 1347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x7A55C0", Offset = "0x7A49C0", VA = "0x107A55C0")]
		protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType)
		{
			return null;
		}

		/// <summary>Finds the given method through reflection, with an option to search only public methods.</summary>
		/// <param name="componentClass">The component that contains the method.</param>
		/// <param name="name">The name of the method to find.</param>
		/// <param name="args">An array of parameters for the method, used to choose between overloaded methods.</param>
		/// <param name="returnType">The type to return for the method.</param>
		/// <param name="publicOnly">Whether to restrict search to public methods.</param>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> that represents the method, or <see langword="null" /> if the method is not found.</returns>
		// Token: 0x06000544 RID: 1348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x7A55E0", Offset = "0x7A49E0", VA = "0x107A55E0")]
		protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly)
		{
			return null;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.MemberDescriptor" />.</returns>
		// Token: 0x06000545 RID: 1349 RVA: 0x00004230 File Offset: 0x00002430
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Retrieves the object that should be used during invocation of members.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the invocation target.</param>
		/// <param name="instance">The potential invocation target.</param>
		/// <returns>The object to be used during member invocations.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> or <paramref name="instance" /> is <see langword="null" />.</exception>
		// Token: 0x06000546 RID: 1350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x7A5680", Offset = "0x7A4A80", VA = "0x107A5680", Slot = "12")]
		protected virtual object GetInvocationTarget(Type type, object instance)
		{
			return null;
		}

		/// <summary>Gets a component site for the given component.</summary>
		/// <param name="component">The component for which you want to find a site.</param>
		/// <returns>The site of the component, or <see langword="null" /> if a site does not exist.</returns>
		// Token: 0x06000547 RID: 1351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x7A5750", Offset = "0x7A4B50", VA = "0x107A5750")]
		protected static ISite GetSite(object component)
		{
			return null;
		}

		// Token: 0x04000396 RID: 918
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000396")]
		private string name;

		// Token: 0x04000397 RID: 919
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000397")]
		private string displayName;

		// Token: 0x04000398 RID: 920
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000398")]
		private int nameHash;

		// Token: 0x04000399 RID: 921
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000399")]
		private AttributeCollection attributeCollection;

		// Token: 0x0400039A RID: 922
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400039A")]
		private Attribute[] attributes;

		// Token: 0x0400039B RID: 923
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400039B")]
		private Attribute[] originalAttributes;

		// Token: 0x0400039C RID: 924
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400039C")]
		private bool attributesFiltered;

		// Token: 0x0400039D RID: 925
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x400039D")]
		private bool attributesFilled;

		// Token: 0x0400039E RID: 926
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400039E")]
		private int metadataVersion;

		// Token: 0x0400039F RID: 927
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400039F")]
		private string category;

		// Token: 0x040003A0 RID: 928
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40003A0")]
		private string description;

		// Token: 0x040003A1 RID: 929
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40003A1")]
		private object lockCookie;
	}
}
