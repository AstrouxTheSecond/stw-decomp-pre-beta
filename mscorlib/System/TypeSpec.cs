using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001A2 RID: 418
	[Token(Token = "0x20001A2")]
	internal class TypeSpec
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0000C978 File Offset: 0x0000AB78
		[Token(Token = "0x17000176")]
		internal bool HasModifiers
		{
			[Token(Token = "0x6000F9D")]
			[Address(RVA = "0x3585C0", Offset = "0x3579C0", VA = "0x103585C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F9E")]
		[Address(RVA = "0xFF4CF0", Offset = "0xFF40F0", VA = "0x10FF4CF0")]
		private string GetDisplayFullName(TypeSpec.DisplayNameFormat flags)
		{
			return null;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F9F")]
		[Address(RVA = "0xFF5100", Offset = "0xFF4500", VA = "0x10FF5100")]
		private StringBuilder GetModifierString(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000177")]
		internal string DisplayFullName
		{
			[Token(Token = "0x6000FA0")]
			[Address(RVA = "0xFF6630", Offset = "0xFF5A30", VA = "0x10FF6630")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FA1")]
		[Address(RVA = "0xFF52C0", Offset = "0xFF46C0", VA = "0x10FF52C0")]
		internal static TypeSpec Parse(string typeName)
		{
			return null;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FA2")]
		[Address(RVA = "0xFF6570", Offset = "0xFF5970", VA = "0x10FF6570")]
		internal static string UnescapeInternalName(string displayName)
		{
			return null;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FA3")]
		[Address(RVA = "0xFF5D90", Offset = "0xFF5190", VA = "0x10FF5D90")]
		internal Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FA4")]
		[Address(RVA = "0xFF4B70", Offset = "0xFF3F70", VA = "0x10FF4B70")]
		private void AddName(string type_name)
		{
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FA5")]
		[Address(RVA = "0xFF4B00", Offset = "0xFF3F00", VA = "0x10FF4B00")]
		private void AddModifier(ModifierSpec md)
		{
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FA6")]
		[Address(RVA = "0xFF64E0", Offset = "0xFF58E0", VA = "0x10FF64E0")]
		private static void SkipSpace(string name, ref int pos)
		{
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FA7")]
		[Address(RVA = "0xFF4C80", Offset = "0xFF4080", VA = "0x10FF4C80")]
		private static void BoundCheck(int idx, string s)
		{
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FA8")]
		[Address(RVA = "0xFF43A0", Offset = "0xFF37A0", VA = "0x10FF43A0")]
		private static TypeIdentifier ParsedTypeIdentifier(string displayName)
		{
			return null;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FA9")]
		[Address(RVA = "0xFF5370", Offset = "0xFF4770", VA = "0x10FF5370")]
		private static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn)
		{
			return null;
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FAA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TypeSpec()
		{
		}

		// Token: 0x04000863 RID: 2147
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000863")]
		private TypeIdentifier name;

		// Token: 0x04000864 RID: 2148
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000864")]
		private string assembly_name;

		// Token: 0x04000865 RID: 2149
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000865")]
		private List<TypeIdentifier> nested;

		// Token: 0x04000866 RID: 2150
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000866")]
		private List<TypeSpec> generic_params;

		// Token: 0x04000867 RID: 2151
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000867")]
		private List<ModifierSpec> modifier_spec;

		// Token: 0x04000868 RID: 2152
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000868")]
		private bool is_byref;

		// Token: 0x04000869 RID: 2153
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000869")]
		private string display_fullname;

		// Token: 0x020001A3 RID: 419
		[Token(Token = "0x20001A3")]
		[Flags]
		internal enum DisplayNameFormat
		{
			// Token: 0x0400086B RID: 2155
			[Token(Token = "0x400086B")]
			Default = 0,
			// Token: 0x0400086C RID: 2156
			[Token(Token = "0x400086C")]
			WANT_ASSEMBLY = 1,
			// Token: 0x0400086D RID: 2157
			[Token(Token = "0x400086D")]
			NO_MODIFIERS = 2
		}
	}
}
