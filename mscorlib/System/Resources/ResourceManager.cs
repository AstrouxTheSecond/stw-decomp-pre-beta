using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Represents a resource manager that provides convenient access to culture-specific resources at run time.</summary>
	// Token: 0x020001EF RID: 495
	[Token(Token = "0x20001EF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ResourceManager
	{
		// Token: 0x06001245 RID: 4677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001245")]
		[Address(RVA = "0x698780", Offset = "0x697B80", VA = "0x10698780")]
		private void Init()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.ResourceManager" /> class with default values.</summary>
		// Token: 0x06001246 RID: 4678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001246")]
		[Address(RVA = "0x699080", Offset = "0x698480", VA = "0x10699080")]
		protected ResourceManager()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.ResourceManager" /> class that looks up resources contained in files with the specified root name in the given assembly.</summary>
		/// <param name="baseName">The root name of the resource file without its extension but including any fully qualified namespace name. For example, the root name for the resource file named MyApplication.MyResource.en-US.resources is MyApplication.MyResource.</param>
		/// <param name="assembly">The main assembly for the resources.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="baseName" /> or <paramref name="assembly" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001247 RID: 4679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001247")]
		[Address(RVA = "0x699130", Offset = "0x698530", VA = "0x10699130")]
		public ResourceManager(string baseName, Assembly assembly)
		{
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001248")]
		[Address(RVA = "0x698EB0", Offset = "0x6982B0", VA = "0x10698EB0")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001249")]
		[Address(RVA = "0x698D80", Offset = "0x698180", VA = "0x10698D80")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600124A")]
		[Address(RVA = "0x698ED0", Offset = "0x6982D0", VA = "0x10698ED0")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600124B")]
		[Address(RVA = "0x6973C0", Offset = "0x6967C0", VA = "0x106973C0")]
		private void CommonAssemblyInit()
		{
		}

		/// <summary>Gets the root name of the resource files that the <see cref="T:System.Resources.ResourceManager" /> searches for resources.</summary>
		/// <returns>The root name of the resource files that the <see cref="T:System.Resources.ResourceManager" /> searches for resources.</returns>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001C7")]
		public virtual string BaseName
		{
			[Token(Token = "0x600124C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the location from which to retrieve default fallback resources.</summary>
		/// <returns>One of the enumeration values that specifies where the resource manager can look for fallback resources.</returns>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x0000E430 File Offset: 0x0000C630
		[Token(Token = "0x170001C8")]
		protected UltimateResourceFallbackLocation FallbackLocation
		{
			[Token(Token = "0x600124D")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return UltimateResourceFallbackLocation.MainAssembly;
			}
		}

		/// <summary>Generates the name of the resource file for the given <see cref="T:System.Globalization.CultureInfo" /> object.</summary>
		/// <param name="culture">The culture object for which a resource file name is constructed.</param>
		/// <returns>The name that can be used for a resource file for the given <see cref="T:System.Globalization.CultureInfo" /> object.</returns>
		// Token: 0x0600124E RID: 4686 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600124E")]
		[Address(RVA = "0x697A60", Offset = "0x696E60", VA = "0x10697A60", Slot = "5")]
		protected virtual string GetResourceFileName(CultureInfo culture)
		{
			return null;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600124F")]
		[Address(RVA = "0x697690", Offset = "0x696A90", VA = "0x10697690")]
		internal ResourceSet GetFirstResourceSet(CultureInfo culture)
		{
			return null;
		}

		/// <summary>Retrieves the resource set for a particular culture.</summary>
		/// <param name="culture">The culture whose resources are to be retrieved.</param>
		/// <param name="createIfNotExists">
		///   <see langword="true" /> to load the resource set, if it has not been loaded yet; otherwise, <see langword="false" />.</param>
		/// <param name="tryParents">
		///   <see langword="true" /> to use resource fallback to load an appropriate resource if the resource set cannot be found; <see langword="false" /> to bypass the resource fallback process.</param>
		/// <returns>The resource set for the specified culture.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="culture" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Resources.MissingManifestResourceException">
		///   <paramref name="tryParents" /> is <see langword="true" />, no usable set of resources has been found, and there are no default culture resources.</exception>
		// Token: 0x06001250 RID: 4688 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001250")]
		[Address(RVA = "0x697B70", Offset = "0x696F70", VA = "0x10697B70", Slot = "6")]
		public virtual ResourceSet GetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents)
		{
			return null;
		}

		/// <summary>Provides the implementation for finding a resource set.</summary>
		/// <param name="culture">The culture object to look for.</param>
		/// <param name="createIfNotExists">
		///   <see langword="true" /> to load the resource set, if it has not been loaded yet; otherwise, <see langword="false" />.</param>
		/// <param name="tryParents">
		///   <see langword="true" /> to check parent <see cref="T:System.Globalization.CultureInfo" /> objects if the resource set cannot be loaded; otherwise, <see langword="false" />.</param>
		/// <returns>The specified resource set.</returns>
		/// <exception cref="T:System.Resources.MissingManifestResourceException">The main assembly does not contain a .resources file, which is required to look up a resource.</exception>
		/// <exception cref="T:System.ExecutionEngineException">There was an internal error in the runtime.</exception>
		/// <exception cref="T:System.Resources.MissingSatelliteAssemblyException">The satellite assembly associated with <paramref name="culture" /> could not be located.</exception>
		// Token: 0x06001251 RID: 4689 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x698800", Offset = "0x697C00", VA = "0x10698800", Slot = "7")]
		protected virtual ResourceSet InternalGetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents)
		{
			return null;
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x698830", Offset = "0x697C30", VA = "0x10698830")]
		private ResourceSet InternalGetResourceSet(CultureInfo requestedCulture, bool createIfNotExists, bool tryParents, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001253")]
		[Address(RVA = "0x697260", Offset = "0x696660", VA = "0x10697260")]
		private static void AddResourceSet(Dictionary<string, ResourceSet> localResourceSets, string cultureName, ref ResourceSet rs)
		{
		}

		/// <summary>Returns the version specified by the <see cref="T:System.Resources.SatelliteContractVersionAttribute" /> attribute in the given assembly.</summary>
		/// <param name="a">The assembly to check for the <see cref="T:System.Resources.SatelliteContractVersionAttribute" /> attribute.</param>
		/// <returns>The satellite contract version of the given assembly, or <see langword="null" /> if no version was found.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Version" /> found in the assembly <paramref name="a" /> is invalid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="a" /> is <see langword="null" />.</exception>
		// Token: 0x06001254 RID: 4692 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001254")]
		[Address(RVA = "0x697EC0", Offset = "0x6972C0", VA = "0x10697EC0")]
		protected static Version GetSatelliteContractVersion(Assembly a)
		{
			return null;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0000E448 File Offset: 0x0000C648
		[Token(Token = "0x6001255")]
		[Address(RVA = "0x6974B0", Offset = "0x6968B0", VA = "0x106974B0")]
		internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2)
		{
			return default(bool);
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001256")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void SetAppXConfiguration()
		{
		}

		/// <summary>Returns the value of the string resource localized for the specified culture.</summary>
		/// <param name="name">The name of the resource to retrieve.</param>
		/// <param name="culture">An object that represents the culture for which the resource is localized.</param>
		/// <returns>The value of the resource localized for the specified culture, or <see langword="null" /> if <paramref name="name" /> cannot be found in a resource set.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The value of the specified resource is not a string.</exception>
		/// <exception cref="T:System.Resources.MissingManifestResourceException">No usable set of resources has been found, and there are no resources for a default culture. For information about how to handle this exception, see the "Handling MissingManifestResourceException and MissingSatelliteAssemblyException Exceptions" section in the <see cref="T:System.Resources.ResourceManager" /> class topic.</exception>
		/// <exception cref="T:System.Resources.MissingSatelliteAssemblyException">The default culture's resources reside in a satellite assembly that could not be found. For information about how to handle this exception, see the "Handling MissingManifestResourceException and MissingSatelliteAssemblyException Exceptions" section in the <see cref="T:System.Resources.ResourceManager" /> class topic.</exception>
		// Token: 0x06001257 RID: 4695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001257")]
		[Address(RVA = "0x6983B0", Offset = "0x6977B0", VA = "0x106983B0", Slot = "8")]
		public virtual string GetString(string name, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001258")]
		[Address(RVA = "0x698F30", Offset = "0x698330", VA = "0x10698F30")]
		static ResourceManager()
		{
		}

		/// <summary>Specifies the root name of the resource files that the <see cref="T:System.Resources.ResourceManager" /> searches for resources.</summary>
		// Token: 0x04000993 RID: 2451
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000993")]
		protected string BaseNameField;

		/// <summary>Contains a <see cref="T:System.Collections.Hashtable" /> that returns a mapping from cultures to <see cref="T:System.Resources.ResourceSet" /> objects.</summary>
		// Token: 0x04000994 RID: 2452
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000994")]
		[Obsolete]
		protected Hashtable ResourceSets;

		// Token: 0x04000995 RID: 2453
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000995")]
		[NonSerialized]
		private Dictionary<string, ResourceSet> _resourceSets;

		// Token: 0x04000996 RID: 2454
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000996")]
		private string moduleDir;

		/// <summary>Specifies the main assembly that contains the resources.</summary>
		// Token: 0x04000997 RID: 2455
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000997")]
		protected Assembly MainAssembly;

		// Token: 0x04000998 RID: 2456
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000998")]
		private Type _locationInfo;

		// Token: 0x04000999 RID: 2457
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000999")]
		private Type _userResourceSet;

		// Token: 0x0400099A RID: 2458
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400099A")]
		private CultureInfo _neutralResourcesCulture;

		// Token: 0x0400099B RID: 2459
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400099B")]
		[NonSerialized]
		private ResourceManager.CultureNameResourceSetPair _lastUsedResourceCache;

		// Token: 0x0400099C RID: 2460
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400099C")]
		private bool _ignoreCase;

		// Token: 0x0400099D RID: 2461
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x400099D")]
		private bool UseManifest;

		// Token: 0x0400099E RID: 2462
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x400099E")]
		[OptionalField]
		private bool UseSatelliteAssem;

		// Token: 0x0400099F RID: 2463
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400099F")]
		[OptionalField]
		private UltimateResourceFallbackLocation _fallbackLoc;

		// Token: 0x040009A0 RID: 2464
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40009A0")]
		[OptionalField]
		private Version _satelliteContractVersion;

		// Token: 0x040009A1 RID: 2465
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009A1")]
		[OptionalField]
		private bool _lookedForSatelliteContractVersion;

		// Token: 0x040009A2 RID: 2466
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40009A2")]
		[OptionalField]
		private Assembly _callingAssembly;

		// Token: 0x040009A3 RID: 2467
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009A3")]
		[OptionalField]
		private RuntimeAssembly m_callingAssembly;

		// Token: 0x040009A4 RID: 2468
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40009A4")]
		[NonSerialized]
		private IResourceGroveler resourceGroveler;

		/// <summary>Holds the number used to identify resource files.</summary>
		// Token: 0x040009A5 RID: 2469
		[Token(Token = "0x40009A5")]
		public static readonly int MagicNumber;

		/// <summary>Specifies the version of resource file headers that the current implementation of <see cref="T:System.Resources.ResourceManager" /> can interpret and produce.</summary>
		// Token: 0x040009A6 RID: 2470
		[Token(Token = "0x40009A6")]
		public static readonly int HeaderVersionNumber;

		// Token: 0x040009A7 RID: 2471
		[Token(Token = "0x40009A7")]
		private static readonly Type _minResourceSet;

		// Token: 0x040009A8 RID: 2472
		[Token(Token = "0x40009A8")]
		internal static readonly string ResReaderTypeName;

		// Token: 0x040009A9 RID: 2473
		[Token(Token = "0x40009A9")]
		internal static readonly string ResSetTypeName;

		// Token: 0x040009AA RID: 2474
		[Token(Token = "0x40009AA")]
		internal static readonly string MscorlibName;

		// Token: 0x040009AB RID: 2475
		[Token(Token = "0x40009AB")]
		internal static readonly int DEBUG;

		// Token: 0x020001F0 RID: 496
		[Token(Token = "0x20001F0")]
		internal class CultureNameResourceSetPair
		{
			// Token: 0x06001259 RID: 4697 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001259")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public CultureNameResourceSetPair()
			{
			}

			// Token: 0x040009AC RID: 2476
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009AC")]
			public string lastCultureName;

			// Token: 0x040009AD RID: 2477
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009AD")]
			public ResourceSet lastResourceSet;
		}

		// Token: 0x020001F1 RID: 497
		[Token(Token = "0x20001F1")]
		internal class ResourceManagerMediator
		{
			// Token: 0x0600125A RID: 4698 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600125A")]
			[Address(RVA = "0x697050", Offset = "0x696450", VA = "0x10697050")]
			internal ResourceManagerMediator(ResourceManager rm)
			{
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x0600125B RID: 4699 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001C9")]
			internal string ModuleDir
			{
				[Token(Token = "0x600125B")]
				[Address(RVA = "0x557280", Offset = "0x556680", VA = "0x10557280")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001CA RID: 458
			// (get) Token: 0x0600125C RID: 4700 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001CA")]
			internal Type LocationInfo
			{
				[Token(Token = "0x600125C")]
				[Address(RVA = "0x5BDB50", Offset = "0x5BCF50", VA = "0x105BDB50")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001CB RID: 459
			// (get) Token: 0x0600125D RID: 4701 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001CB")]
			internal Type UserResourceSet
			{
				[Token(Token = "0x600125D")]
				[Address(RVA = "0x697200", Offset = "0x696600", VA = "0x10697200")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001CC RID: 460
			// (get) Token: 0x0600125E RID: 4702 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001CC")]
			internal string BaseNameField
			{
				[Token(Token = "0x600125E")]
				[Address(RVA = "0x1DD2F0", Offset = "0x1DC6F0", VA = "0x101DD2F0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001CD RID: 461
			// (get) Token: 0x0600125F RID: 4703 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001CD")]
			internal CultureInfo NeutralResourcesCulture
			{
				[Token(Token = "0x600125F")]
				[Address(RVA = "0x6971C0", Offset = "0x6965C0", VA = "0x106971C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001260 RID: 4704 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001260")]
			[Address(RVA = "0x696FC0", Offset = "0x6963C0", VA = "0x10696FC0")]
			internal string GetResourceFileName(CultureInfo culture)
			{
				return null;
			}

			// Token: 0x170001CE RID: 462
			// (get) Token: 0x06001261 RID: 4705 RVA: 0x0000E460 File Offset: 0x0000C660
			// (set) Token: 0x06001262 RID: 4706 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001CE")]
			internal bool LookedForSatelliteContractVersion
			{
				[Token(Token = "0x6001261")]
				[Address(RVA = "0x697130", Offset = "0x696530", VA = "0x10697130")]
				get
				{
					return default(bool);
				}
				[Token(Token = "0x6001262")]
				[Address(RVA = "0x697220", Offset = "0x696620", VA = "0x10697220")]
				set
				{
				}
			}

			// Token: 0x170001CF RID: 463
			// (get) Token: 0x06001263 RID: 4707 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x06001264 RID: 4708 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001CF")]
			internal Version SatelliteContractVersion
			{
				[Token(Token = "0x6001263")]
				[Address(RVA = "0x6971E0", Offset = "0x6965E0", VA = "0x106971E0")]
				get
				{
					return null;
				}
				[Token(Token = "0x6001264")]
				[Address(RVA = "0x697240", Offset = "0x696640", VA = "0x10697240")]
				set
				{
				}
			}

			// Token: 0x06001265 RID: 4709 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001265")]
			[Address(RVA = "0x697000", Offset = "0x696400", VA = "0x10697000")]
			internal Version ObtainSatelliteContractVersion(Assembly a)
			{
				return null;
			}

			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x06001266 RID: 4710 RVA: 0x0000E478 File Offset: 0x0000C678
			[Token(Token = "0x170001D0")]
			internal UltimateResourceFallbackLocation FallbackLoc
			{
				[Token(Token = "0x6001266")]
				[Address(RVA = "0x697110", Offset = "0x696510", VA = "0x10697110")]
				get
				{
					return UltimateResourceFallbackLocation.MainAssembly;
				}
			}

			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06001267 RID: 4711 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001D1")]
			internal RuntimeAssembly CallingAssembly
			{
				[Token(Token = "0x6001267")]
				[Address(RVA = "0x6970F0", Offset = "0x6964F0", VA = "0x106970F0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x06001268 RID: 4712 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001D2")]
			internal RuntimeAssembly MainAssembly
			{
				[Token(Token = "0x6001268")]
				[Address(RVA = "0x697150", Offset = "0x696550", VA = "0x10697150")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x06001269 RID: 4713 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001D3")]
			internal string BaseName
			{
				[Token(Token = "0x6001269")]
				[Address(RVA = "0x6970C0", Offset = "0x6964C0", VA = "0x106970C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x040009AE RID: 2478
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009AE")]
			private ResourceManager _rm;
		}
	}
}
