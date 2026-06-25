using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Implements <see cref="T:System.ComponentModel.IComponent" /> and provides the base implementation for remotable components that are marshaled by value (a copy of the serialized object is passed).</summary>
	// Token: 0x020000F6 RID: 246
	[Token(Token = "0x20000F6")]
	[TypeConverter]
	[DesignerCategory]
	[TypeConverter(typeof(ComponentConverter))]
	[Attribute(Name = "DesignerCategoryAttribute", RVA = "0xDB90", Offset = "0xCF90")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xDB90", Offset = "0xCF90")]
	public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.MarshalByValueComponent" /> class.</summary>
		// Token: 0x0600052E RID: 1326 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MarshalByValueComponent()
		{
		}

		/// <summary>Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.</summary>
		// Token: 0x0600052F RID: 1327 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600052F")]
		[Address(RVA = "0x7A4B30", Offset = "0x7A3F30", VA = "0x107A4B30", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets or sets the site of the component.</summary>
		/// <returns>An object implementing the <see cref="T:System.ComponentModel.ISite" /> interface that represents the site of the component.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		public virtual ISite Site
		{
			[Token(Token = "0x6000530")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.ComponentModel.MarshalByValueComponent" />.</summary>
		// Token: 0x06000531 RID: 1329 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x7A48D0", Offset = "0x7A3CD0", VA = "0x107A48D0", Slot = "5")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.ComponentModel.MarshalByValueComponent" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000532 RID: 1330 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x7A4940", Offset = "0x7A3D40", VA = "0x107A4940", Slot = "8")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Gets the implementer of the <see cref="T:System.IServiceProvider" />.</summary>
		/// <param name="service">A <see cref="T:System.Type" /> that represents the type of service you want.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the implementer of the <see cref="T:System.IServiceProvider" />.</returns>
		// Token: 0x06000533 RID: 1331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x7A4BE0", Offset = "0x7A3FE0", VA = "0x107A4BE0", Slot = "9")]
		public virtual object GetService(Type service)
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.String" /> containing the name of the <see cref="T:System.ComponentModel.Component" />, if any. This method should not be overridden.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the <see cref="T:System.ComponentModel.Component" />, if any.  
		///  <see langword="null" /> if the <see cref="T:System.ComponentModel.Component" /> is unnamed.</returns>
		// Token: 0x06000534 RID: 1332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x7A4C30", Offset = "0x7A4030", VA = "0x107A4C30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000535")]
		[Address(RVA = "0x7A4CE0", Offset = "0x7A40E0", VA = "0x107A4CE0")]
		static MarshalByValueComponent()
		{
		}

		// Token: 0x04000393 RID: 915
		[Token(Token = "0x4000393")]
		private static readonly object EventDisposed;

		// Token: 0x04000394 RID: 916
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000394")]
		private ISite site;

		// Token: 0x04000395 RID: 917
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000395")]
		private EventHandlerList events;
	}
}
