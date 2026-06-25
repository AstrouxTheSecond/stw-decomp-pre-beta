using System;
using System.Configuration.Assemblies;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Mono;

namespace System.Reflection
{
	/// <summary>Describes an assembly's unique identity in full.</summary>
	// Token: 0x02000232 RID: 562
	[Token(Token = "0x2000232")]
	[ComDefaultInterface(typeof(_AssemblyName))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xA040", Offset = "0x9440")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xA040", Offset = "0x9440")]
	[Serializable]
	[StructLayout(0)]
	public sealed class AssemblyName : ICloneable, ISerializable, IDeserializationCallback, _AssemblyName
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyName" /> class.</summary>
		// Token: 0x06001377 RID: 4983 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001377")]
		[Address(RVA = "0xAFB9C0", Offset = "0xAFADC0", VA = "0x10AFB9C0")]
		public AssemblyName()
		{
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0000E8F8 File Offset: 0x0000CAF8
		[Token(Token = "0x6001378")]
		[Address(RVA = "0xAFB460", Offset = "0xAFA860", VA = "0x10AFB460")]
		private static bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyName" /> class with the specified display name.</summary>
		/// <param name="assemblyName">The display name of the assembly, as returned by the <see cref="P:System.Reflection.AssemblyName.FullName" /> property.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="assemblyName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="assemblyName" /> is a zero length string.</exception>
		/// <exception cref="T:System.IO.FileLoadException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///
		///
		///  The referenced assembly could not be found, or could not be loaded.</exception>
		// Token: 0x06001379 RID: 4985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001379")]
		[Address(RVA = "0xAFB4F0", Offset = "0xAFA8F0", VA = "0x10AFB4F0")]
		public AssemblyName(string assemblyName)
		{
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600137A")]
		[Address(RVA = "0xAFB700", Offset = "0xAFAB00", VA = "0x10AFB700")]
		internal AssemblyName(SerializationInfo si, StreamingContext sc)
		{
		}

		/// <summary>Gets or sets the simple name of the assembly. This is usually, but not necessarily, the file name of the manifest file of the assembly, minus its extension.</summary>
		/// <returns>The simple name of the assembly.</returns>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FC")]
		public string Name
		{
			[Token(Token = "0x600137B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600137C")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the culture supported by the assembly.</summary>
		/// <returns>An object that represents the culture supported by the assembly.</returns>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FD")]
		public CultureInfo CultureInfo
		{
			[Token(Token = "0x600137D")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x600137E")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets the attributes of the assembly.</summary>
		/// <returns>A value that represents the attributes of the assembly.</returns>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x0000E910 File Offset: 0x0000CB10
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FE")]
		public AssemblyNameFlags Flags
		{
			[Token(Token = "0x600137F")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return AssemblyNameFlags.None;
			}
			[Token(Token = "0x6001380")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets the full name of the assembly, also known as the display name.</summary>
		/// <returns>A string that is the full name of the assembly, also known as the display name.</returns>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001FF")]
		public string FullName
		{
			[Token(Token = "0x6001381")]
			[Address(RVA = "0xAFB9D0", Offset = "0xAFADD0", VA = "0x10AFB9D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the major, minor, build, and revision numbers of the assembly.</summary>
		/// <returns>An object that represents the major, minor, build, and revision numbers of the assembly.</returns>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001383 RID: 4995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000200")]
		public Version Version
		{
			[Token(Token = "0x6001382")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001383")]
			[Address(RVA = "0xAFBDF0", Offset = "0xAFB1F0", VA = "0x10AFBDF0")]
			set
			{
			}
		}

		/// <summary>Returns the full name of the assembly, also known as the display name.</summary>
		/// <returns>The full name of the assembly, or the class name if the full name cannot be determined.</returns>
		// Token: 0x06001384 RID: 4996 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001384")]
		[Address(RVA = "0xAFB4B0", Offset = "0xAFA8B0", VA = "0x10AFB4B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the public key of the assembly.</summary>
		/// <returns>A byte array that contains the public key of the assembly.</returns>
		/// <exception cref="T:System.Security.SecurityException">A public key was provided (for example, by using the <see cref="M:System.Reflection.AssemblyName.SetPublicKey(System.Byte[])" /> method), but no public key token was provided.</exception>
		// Token: 0x06001385 RID: 4997 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001385")]
		[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
		public byte[] GetPublicKey()
		{
			return null;
		}

		/// <summary>Gets the public key token, which is the last 8 bytes of the SHA-1 hash of the public key under which the application or assembly is signed.</summary>
		/// <returns>A byte array that contains the public key token.</returns>
		// Token: 0x06001386 RID: 4998 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001386")]
		[Address(RVA = "0xAFB2D0", Offset = "0xAFA6D0", VA = "0x10AFB2D0")]
		public byte[] GetPublicKeyToken()
		{
			return null;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x0000E928 File Offset: 0x0000CB28
		[Token(Token = "0x17000201")]
		private bool IsPublicKeyValid
		{
			[Token(Token = "0x6001387")]
			[Address(RVA = "0xAFBD40", Offset = "0xAFB140", VA = "0x10AFBD40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001388")]
		[Address(RVA = "0xAFB390", Offset = "0xAFA790", VA = "0x10AFB390")]
		private byte[] InternalGetPublicKeyToken()
		{
			return null;
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001389")]
		[Address(RVA = "0xAFBDD0", Offset = "0xAFB1D0", VA = "0x10AFBDD0")]
		private unsafe static void get_public_token(byte* token, byte* pubkey, int len)
		{
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600138A")]
		[Address(RVA = "0xAFADB0", Offset = "0xAFA1B0", VA = "0x10AFADB0")]
		private byte[] ComputePublicKeyToken()
		{
			return null;
		}

		/// <summary>Sets the public key identifying the assembly.</summary>
		/// <param name="publicKey">A byte array containing the public key of the assembly.</param>
		// Token: 0x0600138B RID: 5003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600138B")]
		[Address(RVA = "0xAFB480", Offset = "0xAFA880", VA = "0x10AFB480")]
		public void SetPublicKey(byte[] publicKey)
		{
		}

		/// <summary>Gets serialization information with all the data needed to recreate an instance of this <see langword="AssemblyName" />.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x0600138C RID: 5004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600138C")]
		[Address(RVA = "0xAFB120", Offset = "0xAFA520", VA = "0x10AFB120", Slot = "5")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Makes a copy of this <see cref="T:System.Reflection.AssemblyName" /> object.</summary>
		/// <returns>An object that is a copy of this <see cref="T:System.Reflection.AssemblyName" /> object.</returns>
		// Token: 0x0600138D RID: 5005 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600138D")]
		[Address(RVA = "0xAFAD10", Offset = "0xAFA110", VA = "0x10AFAD10", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and is called back by the deserialization event when deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		// Token: 0x0600138E RID: 5006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600138E")]
		[Address(RVA = "0xAFB440", Offset = "0xAFA840", VA = "0x10AFB440", Slot = "6")]
		public void OnDeserialization(object sender)
		{
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600138F")]
		[Address(RVA = "0xAFB110", Offset = "0xAFA510", VA = "0x10AFB110")]
		private unsafe static MonoAssemblyName* GetNativeName(IntPtr assembly_ptr)
		{
			return null;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001390")]
		[Address(RVA = "0xAFAED0", Offset = "0xAFA2D0", VA = "0x10AFAED0")]
		internal unsafe void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef)
		{
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001391")]
		[Address(RVA = "0xAFAE40", Offset = "0xAFA240", VA = "0x10AFAE40")]
		internal static AssemblyName Create(Assembly assembly, bool fillCodebase)
		{
			return null;
		}

		// Token: 0x04000AE5 RID: 2789
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AE5")]
		private string name;

		// Token: 0x04000AE6 RID: 2790
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AE6")]
		private string codebase;

		// Token: 0x04000AE7 RID: 2791
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AE7")]
		private int major;

		// Token: 0x04000AE8 RID: 2792
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000AE8")]
		private int minor;

		// Token: 0x04000AE9 RID: 2793
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AE9")]
		private int build;

		// Token: 0x04000AEA RID: 2794
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000AEA")]
		private int revision;

		// Token: 0x04000AEB RID: 2795
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AEB")]
		private CultureInfo cultureinfo;

		// Token: 0x04000AEC RID: 2796
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000AEC")]
		private AssemblyNameFlags flags;

		// Token: 0x04000AED RID: 2797
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AED")]
		private AssemblyHashAlgorithm hashalg;

		// Token: 0x04000AEE RID: 2798
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000AEE")]
		private StrongNameKeyPair keypair;

		// Token: 0x04000AEF RID: 2799
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AEF")]
		private byte[] publicKey;

		// Token: 0x04000AF0 RID: 2800
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000AF0")]
		private byte[] keyToken;

		// Token: 0x04000AF1 RID: 2801
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AF1")]
		private AssemblyVersionCompatibility versioncompat;

		// Token: 0x04000AF2 RID: 2802
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000AF2")]
		private Version version;

		// Token: 0x04000AF3 RID: 2803
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AF3")]
		private ProcessorArchitecture processor_architecture;

		// Token: 0x04000AF4 RID: 2804
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000AF4")]
		private AssemblyContentType contentType;
	}
}
