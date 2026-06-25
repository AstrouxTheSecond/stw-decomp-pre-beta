using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents information about an operating system, such as the version and platform identifier. This class cannot be inherited.</summary>
	// Token: 0x02000184 RID: 388
	[Token(Token = "0x2000184")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class OperatingSystem : ICloneable, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.OperatingSystem" /> class, using the specified platform identifier value and version object.</summary>
		/// <param name="platform">One of the <see cref="T:System.PlatformID" /> values that indicates the operating system platform.</param>
		/// <param name="version">A <see cref="T:System.Version" /> object that indicates the version of the operating system.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="version" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="platform" /> is not a <see cref="T:System.PlatformID" /> enumeration value.</exception>
		// Token: 0x06000EFA RID: 3834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFA")]
		[Address(RVA = "0xB07570", Offset = "0xB06970", VA = "0x10B07570")]
		public OperatingSystem(PlatformID platform, Version version)
		{
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFB")]
		[Address(RVA = "0xB07650", Offset = "0xB06A50", VA = "0x10B07650")]
		private OperatingSystem(SerializationInfo information, StreamingContext context)
		{
		}

		/// <summary>Gets a <see cref="T:System.PlatformID" /> enumeration value that identifies the operating system platform.</summary>
		/// <returns>One of the <see cref="T:System.PlatformID" /> values.</returns>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x0000C420 File Offset: 0x0000A620
		[Token(Token = "0x17000165")]
		public PlatformID Platform
		{
			[Token(Token = "0x6000EFC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return PlatformID.Win32S;
			}
		}

		/// <summary>Gets a <see cref="T:System.Version" /> object that identifies the operating system.</summary>
		/// <returns>A <see cref="T:System.Version" /> object that describes the major version, minor version, build, and revision numbers for the operating system.</returns>
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000166")]
		public Version Version
		{
			[Token(Token = "0x6000EFD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the service pack version represented by this <see cref="T:System.OperatingSystem" /> object.</summary>
		/// <returns>The service pack version, if service packs are supported and at least one is installed; otherwise, an empty string ("").</returns>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000167")]
		public string ServicePack
		{
			[Token(Token = "0x6000EFE")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates an <see cref="T:System.OperatingSystem" /> object that is identical to this instance.</summary>
		/// <returns>An <see cref="T:System.OperatingSystem" /> object that is a copy of this instance.</returns>
		// Token: 0x06000EFF RID: 3839 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EFF")]
		[Address(RVA = "0xB072C0", Offset = "0xB066C0", VA = "0x10B072C0", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data necessary to deserialize this instance.</summary>
		/// <param name="info">The object to populate with serialization information.</param>
		/// <param name="context">The place to store and retrieve serialized data. Reserved for future use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000F00 RID: 3840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F00")]
		[Address(RVA = "0xB073D0", Offset = "0xB067D0", VA = "0x10B073D0", Slot = "5")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Converts the value of this <see cref="T:System.OperatingSystem" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the values returned by the <see cref="P:System.OperatingSystem.Platform" />, <see cref="P:System.OperatingSystem.Version" />, and <see cref="P:System.OperatingSystem.ServicePack" /> properties.</returns>
		// Token: 0x06000F01 RID: 3841 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F01")]
		[Address(RVA = "0xB07460", Offset = "0xB06860", VA = "0x10B07460", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000647 RID: 1607
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000647")]
		private PlatformID _platform;

		// Token: 0x04000648 RID: 1608
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000648")]
		private Version _version;

		// Token: 0x04000649 RID: 1609
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000649")]
		private string _servicePack;
	}
}
