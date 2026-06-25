using System;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface to add and remove the event handlers for events that add, change, remove or rename components, and provides methods to raise a <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentChanged" /> or <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentChanging" /> event.</summary>
	// Token: 0x02000126 RID: 294
	[Token(Token = "0x2000126")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IComponentChangeService
	{
		/// <summary>Announces to the component change service that a particular component has changed.</summary>
		/// <param name="component">The component that has changed.</param>
		/// <param name="member">The member that has changed. This is <see langword="null" /> if this change is not related to a single member.</param>
		/// <param name="oldValue">The old value of the member. This is valid only if the member is not <see langword="null" />.</param>
		/// <param name="newValue">The new value of the member. This is valid only if the member is not <see langword="null" />.</param>
		// Token: 0x06000687 RID: 1671
		[Token(Token = "0x6000687")]
		[Address(Slot = "0")]
		void OnComponentChanged(object component, MemberDescriptor member, object oldValue, object newValue);

		/// <summary>Announces to the component change service that a particular component is changing.</summary>
		/// <param name="component">The component that is about to change.</param>
		/// <param name="member">The member that is changing. This is <see langword="null" /> if this change is not related to a single member.</param>
		// Token: 0x06000688 RID: 1672
		[Token(Token = "0x6000688")]
		[Address(Slot = "1")]
		void OnComponentChanging(object component, MemberDescriptor member);
	}
}
