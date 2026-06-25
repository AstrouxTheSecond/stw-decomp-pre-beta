using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides an abstraction of a property on a class.</summary>
	// Token: 0x020000FB RID: 251
	[Token(Token = "0x20000FB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class PropertyDescriptor : MemberDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> class with the specified name and attributes.</summary>
		/// <param name="name">The name of the property.</param>
		/// <param name="attrs">An array of type <see cref="T:System.Attribute" /> that contains the property attributes.</param>
		// Token: 0x0600054D RID: 1357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x7AC600", Offset = "0x7ABA00", VA = "0x107AC600")]
		protected PropertyDescriptor(string name, Attribute[] attrs)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> class with the name in the specified <see cref="T:System.ComponentModel.MemberDescriptor" /> and the attributes in both the <see cref="T:System.ComponentModel.MemberDescriptor" /> and the <see cref="T:System.Attribute" /> array.</summary>
		/// <param name="descr">A <see cref="T:System.ComponentModel.MemberDescriptor" /> containing the name of the member and its attributes.</param>
		/// <param name="attrs">An <see cref="T:System.Attribute" /> array containing the attributes you want to associate with the property.</param>
		// Token: 0x0600054E RID: 1358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x7AC5F0", Offset = "0x7AB9F0", VA = "0x107AC5F0")]
		protected PropertyDescriptor(MemberDescriptor descr, Attribute[] attrs)
		{
		}

		/// <summary>When overridden in a derived class, gets the type of the component this property is bound to.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of component this property is bound to. When the <see cref="M:System.ComponentModel.PropertyDescriptor.GetValue(System.Object)" /> or <see cref="M:System.ComponentModel.PropertyDescriptor.SetValue(System.Object,System.Object)" /> methods are invoked, the object specified might be an instance of this type.</returns>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600054F RID: 1359
		[Token(Token = "0x170000CC")]
		public abstract Type ComponentType { [Token(Token = "0x600054F")] [Address(Slot = "13")] get; }

		/// <summary>Gets the type converter for this property.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> that is used to convert the <see cref="T:System.Type" /> of this property.</returns>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CD")]
		public virtual TypeConverter Converter
		{
			[Token(Token = "0x6000550")]
			[Address(RVA = "0x7AC610", Offset = "0x7ABA10", VA = "0x107AC610", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether this property is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000551 RID: 1361
		[Token(Token = "0x170000CE")]
		public abstract bool IsReadOnly { [Token(Token = "0x6000551")] [Address(Slot = "15")] get; }

		/// <summary>When overridden in a derived class, gets the type of the property.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of the property.</returns>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000552 RID: 1362
		[Token(Token = "0x170000CF")]
		public abstract Type PropertyType { [Token(Token = "0x6000552")] [Address(Slot = "16")] get; }

		/// <summary>Compares this to another object to see if they are equivalent.</summary>
		/// <param name="obj">The object to compare to this <see cref="T:System.ComponentModel.PropertyDescriptor" />.</param>
		/// <returns>
		///   <see langword="true" /> if the values are equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000553 RID: 1363 RVA: 0x00004248 File Offset: 0x00002448
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x7ABF20", Offset = "0x7AB320", VA = "0x107ABF20", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Creates an instance of the specified type.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type to create.</param>
		/// <returns>A new instance of the type.</returns>
		// Token: 0x06000554 RID: 1364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x7ABD50", Offset = "0x7AB150", VA = "0x107ABD50")]
		protected object CreateInstance(Type type)
		{
			return null;
		}

		/// <summary>Adds the attributes of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to the specified list of attributes in the parent class.</summary>
		/// <param name="attributeList">An <see cref="T:System.Collections.IList" /> that lists the attributes in the parent class. Initially, this is empty.</param>
		// Token: 0x06000555 RID: 1365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x7AC0E0", Offset = "0x7AB4E0", VA = "0x107AC0E0", Slot = "11")]
		protected override void FillAttributes(IList attributeList)
		{
		}

		/// <summary>Returns the hash code for this object.</summary>
		/// <returns>The hash code for this object.</returns>
		// Token: 0x06000556 RID: 1366 RVA: 0x00004260 File Offset: 0x00002460
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x7AC1E0", Offset = "0x7AB5E0", VA = "0x107AC1E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This method returns the object that should be used during invocation of members.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the invocation target.</param>
		/// <param name="instance">The potential invocation target.</param>
		/// <returns>The <see cref="T:System.Object" /> that should be used during invocation of members.</returns>
		// Token: 0x06000557 RID: 1367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x7AC240", Offset = "0x7AB640", VA = "0x107AC240", Slot = "12")]
		protected override object GetInvocationTarget(Type type, object instance)
		{
			return null;
		}

		/// <summary>Returns a type using its name.</summary>
		/// <param name="typeName">The assembly-qualified name of the type to retrieve.</param>
		/// <returns>A <see cref="T:System.Type" /> that matches the given type name, or <see langword="null" /> if a match cannot be found.</returns>
		// Token: 0x06000558 RID: 1368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x7AC360", Offset = "0x7AB760", VA = "0x107AC360")]
		protected Type GetTypeFromName(string typeName)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets the current value of the property on a component.</summary>
		/// <param name="component">The component with the property for which to retrieve the value.</param>
		/// <returns>The value of a property for a given component.</returns>
		// Token: 0x06000559 RID: 1369
		[Token(Token = "0x6000559")]
		[Address(Slot = "17")]
		public abstract object GetValue(object component);

		/// <summary>Raises the <c>ValueChanged</c> event that you implemented.</summary>
		/// <param name="component">The object that raises the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600055A RID: 1370 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x7AC570", Offset = "0x7AB970", VA = "0x107AC570", Slot = "18")]
		protected virtual void OnValueChanged(object component, EventArgs e)
		{
		}

		/// <summary>When overridden in a derived class, sets the value of the component to a different value.</summary>
		/// <param name="component">The component with the property value that is to be set.</param>
		/// <param name="value">The new value.</param>
		// Token: 0x0600055B RID: 1371
		[Token(Token = "0x600055B")]
		[Address(Slot = "19")]
		public abstract void SetValue(object component, object value);

		/// <summary>When overridden in a derived class, determines a value indicating whether the value of this property needs to be persisted.</summary>
		/// <param name="component">The component with the property to be examined for persistence.</param>
		/// <returns>
		///   <see langword="true" /> if the property should be persisted; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055C RID: 1372
		[Token(Token = "0x600055C")]
		[Address(Slot = "20")]
		public abstract bool ShouldSerializeValue(object component);

		// Token: 0x040003A3 RID: 931
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40003A3")]
		private TypeConverter converter;

		// Token: 0x040003A4 RID: 932
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40003A4")]
		private Hashtable valueChangedHandlers;

		// Token: 0x040003A5 RID: 933
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40003A5")]
		private object[] editors;

		// Token: 0x040003A6 RID: 934
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40003A6")]
		private Type[] editorTypes;

		// Token: 0x040003A7 RID: 935
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40003A7")]
		private int editorCount;
	}
}
