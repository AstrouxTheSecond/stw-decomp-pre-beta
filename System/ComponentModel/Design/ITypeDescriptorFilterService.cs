using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface to modify the set of member descriptors for a component in design mode.</summary>
	// Token: 0x0200012C RID: 300
	[Token(Token = "0x200012C")]
	public interface ITypeDescriptorFilterService
	{
		/// <summary>Filters the attributes that a component exposes through a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <param name="component">The component to filter the attributes of.</param>
		/// <param name="attributes">A dictionary of attributes that can be modified.</param>
		/// <returns>
		///   <see langword="true" /> if the set of filtered attributes is to be cached; <see langword="false" /> if the filter service must query again.</returns>
		// Token: 0x0600068D RID: 1677
		[Token(Token = "0x600068D")]
		[Address(Slot = "0")]
		bool FilterAttributes(IComponent component, IDictionary attributes);

		/// <summary>Filters the events that a component exposes through a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <param name="component">The component to filter events for.</param>
		/// <param name="events">A dictionary of events that can be modified.</param>
		/// <returns>
		///   <see langword="true" /> if the set of filtered events is to be cached; <see langword="false" /> if the filter service must query again.</returns>
		// Token: 0x0600068E RID: 1678
		[Token(Token = "0x600068E")]
		[Address(Slot = "1")]
		bool FilterEvents(IComponent component, IDictionary events);

		/// <summary>Filters the properties that a component exposes through a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <param name="component">The component to filter properties for.</param>
		/// <param name="properties">A dictionary of properties that can be modified.</param>
		/// <returns>
		///   <see langword="true" /> if the set of filtered properties is to be cached; <see langword="false" /> if the filter service must query again.</returns>
		// Token: 0x0600068F RID: 1679
		[Token(Token = "0x600068F")]
		[Address(Slot = "2")]
		bool FilterProperties(IComponent component, IDictionary properties);
	}
}
