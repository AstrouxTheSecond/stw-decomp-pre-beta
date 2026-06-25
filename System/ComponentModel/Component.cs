using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides the base implementation for the <see cref="T:System.ComponentModel.IComponent" /> interface and enables object sharing between applications.</summary>
	// Token: 0x020000C6 RID: 198
	[Token(Token = "0x20000C6")]
	[DesignerCategory]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xCDF0", Offset = "0xC1F0")]
	[Attribute(Name = "DesignerCategoryAttribute", RVA = "0xCDF0", Offset = "0xC1F0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCDF0", Offset = "0xC1F0")]
	public class Component : MarshalByRefObject
	{
		/// <summary>Gets a value indicating whether the component can raise an event.</summary>
		/// <returns>
		///   <see langword="true" /> if the component can raise events; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00003CA8 File Offset: 0x00001EA8
		[Token(Token = "0x17000099")]
		protected virtual bool CanRaiseEvents
		{
			[Token(Token = "0x600046C")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00003CC0 File Offset: 0x00001EC0
		[Token(Token = "0x1700009A")]
		internal bool CanRaiseEventsInternal
		{
			[Token(Token = "0x600046D")]
			[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x79DB20", Offset = "0x79CF20", VA = "0x1079DB20")]
		static Component()
		{
		}

		// Token: 0x04000344 RID: 836
		[Token(Token = "0x4000344")]
		private static readonly object EventDisposed;
	}
}
