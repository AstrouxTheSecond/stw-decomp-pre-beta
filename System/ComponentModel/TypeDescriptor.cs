using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides information about the characteristics for a component, such as its attributes, properties, and events. This class cannot be inherited.</summary>
	// Token: 0x02000110 RID: 272
	[Token(Token = "0x2000110")]
	public sealed class TypeDescriptor
	{
		/// <summary>Gets the type of the Component Object Model (COM) object represented by the target component.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the COM object represented by this component, or <see langword="null" /> for non-COM objects.</returns>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F2")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static Type ComObjectType
		{
			[Token(Token = "0x600060B")]
			[Address(RVA = "0x856280", Offset = "0x855680", VA = "0x10856280")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a type that represents a type description provider for all interface types.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents a custom type description provider for all interface types.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F3")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static Type InterfaceType
		{
			[Token(Token = "0x600060C")]
			[Address(RVA = "0x8562D0", Offset = "0x8556D0", VA = "0x108562D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000045A8 File Offset: 0x000027A8
		[Token(Token = "0x170000F4")]
		internal static int MetadataVersion
		{
			[Token(Token = "0x600060D")]
			[Address(RVA = "0x856320", Offset = "0x855720", VA = "0x10856320")]
			get
			{
				return 0;
			}
		}

		/// <summary>Adds a type description provider for a component class.</summary>
		/// <param name="provider">The <see cref="T:System.ComponentModel.TypeDescriptionProvider" /> to add.</param>
		/// <param name="type">The <see cref="T:System.Type" /> of the target component.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the parameters are <see langword="null" />.</exception>
		// Token: 0x0600060E RID: 1550 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x851030", Offset = "0x850430", VA = "0x10851030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static void AddProvider(TypeDescriptionProvider provider, Type type)
		{
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x851280", Offset = "0x850680", VA = "0x10851280")]
		private static void CheckDefaultProvider(Type type)
		{
		}

		/// <summary>Creates an object that can substitute for another data type.</summary>
		/// <param name="provider">The service provider that provides a <see cref="T:System.ComponentModel.TypeDescriptionProvider" /> service. This parameter can be <see langword="null" />.</param>
		/// <param name="objectType">The <see cref="T:System.Type" /> of object to create.</param>
		/// <param name="argTypes">An optional array of parameter types to be passed to the object's constructor. This parameter can be <see langword="null" /> or an array of zero length.</param>
		/// <param name="args">An optional array of parameter values to pass to the object's constructor. If not <see langword="null" />, the number of elements must be the same as <paramref name="argTypes" />.</param>
		/// <returns>An instance of the substitute data type if an associated <see cref="T:System.ComponentModel.TypeDescriptionProvider" /> is found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="objectType" /> is <see langword="null" />, or <paramref name="args" /> is <see langword="null" /> when <paramref name="argTypes" /> is not <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="argTypes" /> and <paramref name="args" /> have different number of elements.</exception>
		// Token: 0x06000610 RID: 1552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x851890", Offset = "0x850C90", VA = "0x10851890")]
		public static object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return null;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x851A70", Offset = "0x850E70", VA = "0x10851A70")]
		private static ArrayList FilterMembers(IList members, Attribute[] attributes)
		{
			return null;
		}

		/// <summary>Returns an instance of the type associated with the specified primary object.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the target component.</param>
		/// <param name="primary">The primary object of the association.</param>
		/// <returns>An instance of the secondary type that has been associated with the primary object if an association exists; otherwise, <paramref name="primary" /> if no specified association exists.</returns>
		/// <exception cref="T:System.ArgumentNullException">One or both of the parameters are <see langword="null" />.</exception>
		// Token: 0x06000612 RID: 1554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x851C20", Offset = "0x851020", VA = "0x10851C20")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static object GetAssociation(Type type, object primary)
		{
			return null;
		}

		/// <summary>Returns a collection of attributes for the specified type of component.</summary>
		/// <param name="componentType">The <see cref="T:System.Type" /> of the target component.</param>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> with the attributes for the type of the component. If the component is <see langword="null" />, this method returns an empty collection.</returns>
		// Token: 0x06000613 RID: 1555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x852010", Offset = "0x851410", VA = "0x10852010")]
		public static AttributeCollection GetAttributes(Type componentType)
		{
			return null;
		}

		/// <summary>Returns the collection of attributes for the specified component.</summary>
		/// <param name="component">The component for which you want to get attributes.</param>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> containing the attributes for the component. If <paramref name="component" /> is <see langword="null" />, this method returns an empty collection.</returns>
		// Token: 0x06000614 RID: 1556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x851FC0", Offset = "0x8513C0", VA = "0x10851FC0")]
		public static AttributeCollection GetAttributes(object component)
		{
			return null;
		}

		/// <summary>Returns a collection of attributes for the specified component and a Boolean indicating that a custom type descriptor has been created.</summary>
		/// <param name="component">The component for which you want to get attributes.</param>
		/// <param name="noCustomTypeDesc">
		///   <see langword="true" /> to use a baseline set of attributes from the custom type descriptor if <paramref name="component" /> is of type <see cref="T:System.ComponentModel.ICustomTypeDescriptor" />; otherwise, <see langword="false" />.</param>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> with the attributes for the component. If the component is <see langword="null" />, this method returns an empty collection.</returns>
		// Token: 0x06000615 RID: 1557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x8520D0", Offset = "0x8514D0", VA = "0x108520D0")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static AttributeCollection GetAttributes(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x852350", Offset = "0x851750", VA = "0x10852350")]
		internal static IDictionary GetCache(object instance)
		{
			return null;
		}

		/// <summary>Returns a type converter for the specified type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the target component.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> for the specified type.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06000617 RID: 1559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x852410", Offset = "0x851810", VA = "0x10852410")]
		public static TypeConverter GetConverter(Type type)
		{
			return null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x852480", Offset = "0x851880", VA = "0x10852480")]
		internal static ICustomTypeDescriptor GetDescriptor(Type type, string typeName)
		{
			return null;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x852590", Offset = "0x851990", VA = "0x10852590")]
		internal static ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061A")]
		[Address(RVA = "0x852740", Offset = "0x851B40", VA = "0x10852740")]
		internal static ICustomTypeDescriptor GetExtendedDescriptor(object component)
		{
			return null;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x852830", Offset = "0x851C30", VA = "0x10852830")]
		private static string GetExtenderCollisionSuffix(MemberDescriptor member)
		{
			return null;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x852A10", Offset = "0x851E10", VA = "0x10852A10")]
		private static Type GetNodeForBaseType(Type searchType)
		{
			return null;
		}

		/// <summary>Returns the collection of properties for a specified component.</summary>
		/// <param name="component">A component to get the properties for.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> with the properties for the specified component.</returns>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="component" /> is a cross-process remoted object.</exception>
		// Token: 0x0600061D RID: 1565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x852EB0", Offset = "0x8522B0", VA = "0x10852EB0")]
		public static PropertyDescriptorCollection GetProperties(object component)
		{
			return null;
		}

		/// <summary>Returns the collection of properties for a specified component using the default type descriptor.</summary>
		/// <param name="component">A component to get the properties for.</param>
		/// <param name="noCustomTypeDesc">
		///   <see langword="true" /> to not consider custom type description information; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> with the properties for a specified component.</returns>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="component" /> is a cross-process remoted object.</exception>
		// Token: 0x0600061E RID: 1566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x852E50", Offset = "0x852250", VA = "0x10852E50")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x852AF0", Offset = "0x851EF0", VA = "0x10852AF0")]
		private static PropertyDescriptorCollection GetPropertiesImpl(object component, Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes)
		{
			return null;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x852F50", Offset = "0x852350", VA = "0x10852F50")]
		internal static TypeDescriptionProvider GetProviderRecursive(Type type)
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> that can be used to perform reflection, given a class type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the target component.</param>
		/// <returns>A <see cref="T:System.Type" /> of the specified class.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06000621 RID: 1569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x852FA0", Offset = "0x8523A0", VA = "0x10852FA0")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public static Type GetReflectionType(Type type)
		{
			return null;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000622")]
		[Address(RVA = "0x853610", Offset = "0x852A10", VA = "0x10853610")]
		private static TypeDescriptor.TypeDescriptionNode NodeFor(Type type)
		{
			return null;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000623")]
		[Address(RVA = "0x8530C0", Offset = "0x8524C0", VA = "0x108530C0")]
		private static TypeDescriptor.TypeDescriptionNode NodeFor(Type type, bool createDelegator)
		{
			return null;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x8535C0", Offset = "0x8529C0", VA = "0x108535C0")]
		private static TypeDescriptor.TypeDescriptionNode NodeFor(object instance)
		{
			return null;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x853660", Offset = "0x852A60", VA = "0x10853660")]
		private static TypeDescriptor.TypeDescriptionNode NodeFor(object instance, bool createDelegator)
		{
			return null;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x853800", Offset = "0x852C00", VA = "0x10853800")]
		private static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Attribute[] filter, object instance, IDictionary cache)
		{
			return null;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000627")]
		[Address(RVA = "0x853B60", Offset = "0x852F60", VA = "0x10853B60")]
		private static ICollection PipelineFilter(int pipelineType, ICollection members, object instance, IDictionary cache)
		{
			return null;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000628")]
		[Address(RVA = "0x854C50", Offset = "0x854050", VA = "0x10854C50")]
		private static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache)
		{
			return null;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000629")]
		[Address(RVA = "0x854F70", Offset = "0x854370", VA = "0x10854F70")]
		private static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, object instance, IDictionary cache)
		{
			return null;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062A")]
		[Address(RVA = "0x855770", Offset = "0x854B70", VA = "0x10855770")]
		private static void RaiseRefresh(Type type)
		{
		}

		/// <summary>Clears the properties and events for the specified type of component from the cache.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the target component.</param>
		// Token: 0x0600062B RID: 1579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062B")]
		[Address(RVA = "0x855830", Offset = "0x854C30", VA = "0x10855830")]
		public static void Refresh(Type type)
		{
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000045C0 File Offset: 0x000027C0
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x855CD0", Offset = "0x8550D0", VA = "0x10855CD0")]
		private static bool ShouldHideMember(MemberDescriptor member, Attribute attribute)
		{
			return default(bool);
		}

		/// <summary>Sorts descriptors using the name of the descriptor.</summary>
		/// <param name="infos">An <see cref="T:System.Collections.IList" /> that contains the descriptors to sort.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="infos" /> is <see langword="null" />.</exception>
		// Token: 0x0600062D RID: 1581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062D")]
		[Address(RVA = "0x855D70", Offset = "0x855170", VA = "0x10855D70")]
		public static void SortDescriptorArray(IList infos)
		{
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600062E")]
		[Address(RVA = "0x855E40", Offset = "0x855240", VA = "0x10855E40")]
		static TypeDescriptor()
		{
		}

		// Token: 0x040003F1 RID: 1009
		[Token(Token = "0x40003F1")]
		private static WeakHashtable _providerTable;

		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		private static Hashtable _providerTypeTable;

		// Token: 0x040003F3 RID: 1011
		[Token(Token = "0x40003F3")]
		private static Hashtable _defaultProviders;

		// Token: 0x040003F4 RID: 1012
		[Token(Token = "0x40003F4")]
		private static WeakHashtable _associationTable;

		// Token: 0x040003F5 RID: 1013
		[Token(Token = "0x40003F5")]
		private static int _metadataVersion;

		// Token: 0x040003F6 RID: 1014
		[Token(Token = "0x40003F6")]
		private static int _collisionIndex;

		// Token: 0x040003F7 RID: 1015
		[Token(Token = "0x40003F7")]
		private static BooleanSwitch TraceDescriptor;

		// Token: 0x040003F8 RID: 1016
		[Token(Token = "0x40003F8")]
		private static readonly Guid[] _pipelineInitializeKeys;

		// Token: 0x040003F9 RID: 1017
		[Token(Token = "0x40003F9")]
		private static readonly Guid[] _pipelineMergeKeys;

		// Token: 0x040003FA RID: 1018
		[Token(Token = "0x40003FA")]
		private static readonly Guid[] _pipelineFilterKeys;

		// Token: 0x040003FB RID: 1019
		[Token(Token = "0x40003FB")]
		private static readonly Guid[] _pipelineAttributeFilterKeys;

		// Token: 0x040003FC RID: 1020
		[Token(Token = "0x40003FC")]
		private static object _internalSyncObject;

		// Token: 0x040003FD RID: 1021
		[Token(Token = "0x40003FD")]
		[CompilerGenerated]
		private static RefreshEventHandler Refreshed;

		// Token: 0x02000111 RID: 273
		[Token(Token = "0x2000111")]
		private sealed class AttributeFilterCacheItem
		{
			// Token: 0x0600062F RID: 1583 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600062F")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal AttributeFilterCacheItem(Attribute[] filter, ICollection filteredMembers)
			{
			}

			// Token: 0x06000630 RID: 1584 RVA: 0x000045D8 File Offset: 0x000027D8
			[Token(Token = "0x6000630")]
			[Address(RVA = "0x841B00", Offset = "0x840F00", VA = "0x10841B00")]
			internal bool IsValid(Attribute[] filter)
			{
				return default(bool);
			}

			// Token: 0x040003FE RID: 1022
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003FE")]
			private Attribute[] _filter;

			// Token: 0x040003FF RID: 1023
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003FF")]
			internal ICollection FilteredMembers;
		}

		// Token: 0x02000112 RID: 274
		[Token(Token = "0x2000112")]
		private sealed class FilterCacheItem
		{
			// Token: 0x06000631 RID: 1585 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000631")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal FilterCacheItem(ITypeDescriptorFilterService filterService, ICollection filteredMembers)
			{
			}

			// Token: 0x06000632 RID: 1586 RVA: 0x000045F0 File Offset: 0x000027F0
			[Token(Token = "0x6000632")]
			[Address(RVA = "0x8497D0", Offset = "0x848BD0", VA = "0x108497D0")]
			internal bool IsValid(ITypeDescriptorFilterService filterService)
			{
				return default(bool);
			}

			// Token: 0x04000400 RID: 1024
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000400")]
			private ITypeDescriptorFilterService _filterService;

			// Token: 0x04000401 RID: 1025
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000401")]
			internal ICollection FilteredMembers;
		}

		// Token: 0x02000113 RID: 275
		[Token(Token = "0x2000113")]
		private interface IUnimplemented
		{
		}

		// Token: 0x02000114 RID: 276
		[Token(Token = "0x2000114")]
		private sealed class MemberDescriptorComparer : IComparer
		{
			// Token: 0x06000633 RID: 1587 RVA: 0x00004608 File Offset: 0x00002808
			[Token(Token = "0x6000633")]
			[Address(RVA = "0x84CC70", Offset = "0x84C070", VA = "0x1084CC70", Slot = "4")]
			public int Compare(object left, object right)
			{
				return 0;
			}

			// Token: 0x06000634 RID: 1588 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000634")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public MemberDescriptorComparer()
			{
			}

			// Token: 0x06000635 RID: 1589 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000635")]
			[Address(RVA = "0x84CD70", Offset = "0x84C170", VA = "0x1084CD70")]
			static MemberDescriptorComparer()
			{
			}

			// Token: 0x04000402 RID: 1026
			[Token(Token = "0x4000402")]
			public static readonly TypeDescriptor.MemberDescriptorComparer Instance;
		}

		// Token: 0x02000115 RID: 277
		[Token(Token = "0x2000115")]
		private sealed class MergedTypeDescriptor : ICustomTypeDescriptor
		{
			// Token: 0x06000636 RID: 1590 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000636")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal MergedTypeDescriptor(ICustomTypeDescriptor primary, ICustomTypeDescriptor secondary)
			{
			}

			// Token: 0x06000637 RID: 1591 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000637")]
			[Address(RVA = "0x84CDC0", Offset = "0x84C1C0", VA = "0x1084CDC0", Slot = "4")]
			AttributeCollection ICustomTypeDescriptor.GetAttributes()
			{
				return null;
			}

			// Token: 0x06000638 RID: 1592 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000638")]
			[Address(RVA = "0x84CE30", Offset = "0x84C230", VA = "0x1084CE30", Slot = "5")]
			TypeConverter ICustomTypeDescriptor.GetConverter()
			{
				return null;
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000639")]
			[Address(RVA = "0x84CEA0", Offset = "0x84C2A0", VA = "0x1084CEA0", Slot = "6")]
			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
			{
				return null;
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063A")]
			[Address(RVA = "0x84CF10", Offset = "0x84C310", VA = "0x1084CF10", Slot = "7")]
			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
			{
				return null;
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063B")]
			[Address(RVA = "0x84CF80", Offset = "0x84C380", VA = "0x1084CF80", Slot = "8")]
			object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
			{
				return null;
			}

			// Token: 0x04000403 RID: 1027
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000403")]
			private ICustomTypeDescriptor _primary;

			// Token: 0x04000404 RID: 1028
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000404")]
			private ICustomTypeDescriptor _secondary;
		}

		// Token: 0x02000116 RID: 278
		[Token(Token = "0x2000116")]
		private sealed class TypeDescriptionNode : TypeDescriptionProvider
		{
			// Token: 0x0600063C RID: 1596 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600063C")]
			[Address(RVA = "0x7A45A0", Offset = "0x7A39A0", VA = "0x107A45A0")]
			internal TypeDescriptionNode(TypeDescriptionProvider provider)
			{
			}

			// Token: 0x0600063D RID: 1597 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063D")]
			[Address(RVA = "0x850760", Offset = "0x84FB60", VA = "0x10850760", Slot = "4")]
			public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
			{
				return null;
			}

			// Token: 0x0600063E RID: 1598 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063E")]
			[Address(RVA = "0x850880", Offset = "0x84FC80", VA = "0x10850880", Slot = "5")]
			public override IDictionary GetCache(object instance)
			{
				return null;
			}

			// Token: 0x0600063F RID: 1599 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063F")]
			[Address(RVA = "0x850900", Offset = "0x84FD00", VA = "0x10850900", Slot = "6")]
			public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
			{
				return null;
			}

			// Token: 0x06000640 RID: 1600 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000640")]
			[Address(RVA = "0x850980", Offset = "0x84FD80", VA = "0x10850980", Slot = "7")]
			protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
			{
				return null;
			}

			// Token: 0x06000641 RID: 1601 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000641")]
			[Address(RVA = "0x850A00", Offset = "0x84FE00", VA = "0x10850A00", Slot = "8")]
			public override Type GetReflectionType(Type objectType, object instance)
			{
				return null;
			}

			// Token: 0x06000642 RID: 1602 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000642")]
			[Address(RVA = "0x850AB0", Offset = "0x84FEB0", VA = "0x10850AB0", Slot = "9")]
			public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
			{
				return null;
			}

			// Token: 0x04000405 RID: 1029
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000405")]
			internal TypeDescriptor.TypeDescriptionNode Next;

			// Token: 0x04000406 RID: 1030
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000406")]
			internal TypeDescriptionProvider Provider;

			// Token: 0x02000117 RID: 279
			[Token(Token = "0x2000117")]
			private struct DefaultExtendedTypeDescriptor : ICustomTypeDescriptor
			{
				// Token: 0x06000643 RID: 1603 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000643")]
				[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
				internal DefaultExtendedTypeDescriptor(TypeDescriptor.TypeDescriptionNode node, object instance)
				{
				}

				// Token: 0x06000644 RID: 1604 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6000644")]
				[Address(RVA = "0x845660", Offset = "0x844A60", VA = "0x10845660", Slot = "4")]
				AttributeCollection ICustomTypeDescriptor.GetAttributes()
				{
					return null;
				}

				// Token: 0x06000645 RID: 1605 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6000645")]
				[Address(RVA = "0x845880", Offset = "0x844C80", VA = "0x10845880", Slot = "5")]
				TypeConverter ICustomTypeDescriptor.GetConverter()
				{
					return null;
				}

				// Token: 0x06000646 RID: 1606 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6000646")]
				[Address(RVA = "0x845C60", Offset = "0x845060", VA = "0x10845C60", Slot = "6")]
				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
				{
					return null;
				}

				// Token: 0x06000647 RID: 1607 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6000647")]
				[Address(RVA = "0x845A70", Offset = "0x844E70", VA = "0x10845A70", Slot = "7")]
				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
				{
					return null;
				}

				// Token: 0x06000648 RID: 1608 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6000648")]
				[Address(RVA = "0x845E50", Offset = "0x845250", VA = "0x10845E50", Slot = "8")]
				object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
				{
					return null;
				}

				// Token: 0x04000407 RID: 1031
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000407")]
				private TypeDescriptor.TypeDescriptionNode _node;

				// Token: 0x04000408 RID: 1032
				[FieldOffset(Offset = "0x4")]
				[Token(Token = "0x4000408")]
				private object _instance;
			}

			// Token: 0x02000118 RID: 280
			[Token(Token = "0x2000118")]
			private struct DefaultTypeDescriptor : ICustomTypeDescriptor
			{
				// Token: 0x06000649 RID: 1609 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000649")]
				[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
				internal DefaultTypeDescriptor(TypeDescriptor.TypeDescriptionNode node, Type objectType, object instance)
				{
				}

				// Token: 0x0600064A RID: 1610 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600064A")]
				[Address(RVA = "0x846230", Offset = "0x845630", VA = "0x10846230", Slot = "4")]
				AttributeCollection ICustomTypeDescriptor.GetAttributes()
				{
					return null;
				}

				// Token: 0x0600064B RID: 1611 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600064B")]
				[Address(RVA = "0x846420", Offset = "0x845820", VA = "0x10846420", Slot = "5")]
				TypeConverter ICustomTypeDescriptor.GetConverter()
				{
					return null;
				}

				// Token: 0x0600064C RID: 1612 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600064C")]
				[Address(RVA = "0x846800", Offset = "0x845C00", VA = "0x10846800", Slot = "6")]
				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
				{
					return null;
				}

				// Token: 0x0600064D RID: 1613 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600064D")]
				[Address(RVA = "0x846610", Offset = "0x845A10", VA = "0x10846610", Slot = "7")]
				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
				{
					return null;
				}

				// Token: 0x0600064E RID: 1614 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600064E")]
				[Address(RVA = "0x8469F0", Offset = "0x845DF0", VA = "0x108469F0", Slot = "8")]
				object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
				{
					return null;
				}

				// Token: 0x04000409 RID: 1033
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000409")]
				private TypeDescriptor.TypeDescriptionNode _node;

				// Token: 0x0400040A RID: 1034
				[FieldOffset(Offset = "0x4")]
				[Token(Token = "0x400040A")]
				private Type _objectType;

				// Token: 0x0400040B RID: 1035
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x400040B")]
				private object _instance;
			}
		}

		// Token: 0x02000119 RID: 281
		[Token(Token = "0x2000119")]
		[Attribute(Name = "TypeDescriptionProviderAttribute", RVA = "0x10760", Offset = "0xFB60")]
		private sealed class TypeDescriptorComObject
		{
		}

		// Token: 0x0200011A RID: 282
		[Token(Token = "0x200011A")]
		private sealed class TypeDescriptorInterface
		{
		}
	}
}
