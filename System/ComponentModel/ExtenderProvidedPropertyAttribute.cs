using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies a property that is offered by an extender provider. This class cannot be inherited.</summary>
	// Token: 0x020000E3 RID: 227
	[Token(Token = "0x20000E3")]
	public sealed class ExtenderProvidedPropertyAttribute : Attribute
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x7A21C0", Offset = "0x7A15C0", VA = "0x107A21C0")]
		internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ExtenderProvidedPropertyAttribute" /> class.</summary>
		// Token: 0x060004F6 RID: 1270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ExtenderProvidedPropertyAttribute()
		{
		}

		/// <summary>Gets the extender provider that is providing the property.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.IExtenderProvider" /> that is providing the property.</returns>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		public IExtenderProvider Provider
		{
			[Token(Token = "0x60004F7")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of object that can receive the property.</summary>
		/// <returns>A <see cref="T:System.Type" /> describing the type of object that can receive the property.</returns>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public Type ReceiverType
		{
			[Token(Token = "0x60004F8")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004F9 RID: 1273 RVA: 0x00004110 File Offset: 0x00002310
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x7A2220", Offset = "0x7A1620", VA = "0x107A2220", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004FA RID: 1274 RVA: 0x00004128 File Offset: 0x00002328
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Provides an indication whether the value of this instance is the default value for the derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is the default attribute for the class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004FB RID: 1275 RVA: 0x00004140 File Offset: 0x00002340
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x7A22E0", Offset = "0x7A16E0", VA = "0x107A22E0", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x0400037E RID: 894
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400037E")]
		private PropertyDescriptor extenderProperty;

		// Token: 0x0400037F RID: 895
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400037F")]
		private IExtenderProvider provider;

		// Token: 0x04000380 RID: 896
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000380")]
		private Type receiverType;
	}
}
