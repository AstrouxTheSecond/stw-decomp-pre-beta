using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x020000A3 RID: 163
[Token(Token = "0x20000A3")]
public sealed class EOGAKBPDLDF : OAMBEMJPJAD<ColorGradingModel>
{
	// Token: 0x06001E7D RID: 7805 RVA: 0x000B9A54 File Offset: 0x000B7C54
	[Token(Token = "0x6001E7D")]
	[Address(RVA = "0xAD8490", Offset = "0xAD7890", VA = "0x10AD8490")]
	public EOGAKBPDLDF()
	{
		Color[] cemblkodlln = new Color[256];
		this.CEMBLKODLLN = cemblkodlln;
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x000B9A74 File Offset: 0x000B7C74
	[Token(Token = "0x6001E7E")]
	[Address(RVA = "0xAD68F0", Offset = "0xAD5CF0", VA = "0x10AD68F0")]
	public static Vector3 IOGGBAJLKKD(Color HEIEHBLHIGJ)
	{
		/*
An exception occurred when decompiling this method (06001E7E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::IOGGBAJLKKD(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](HEIEHBLHIGJ), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x000B9A90 File Offset: 0x000B7C90
	[Token(Token = "0x6001E7F")]
	[Address(RVA = "0xAD55C0", Offset = "0xAD49C0", VA = "0x10AD55C0")]
	private void IAPODDABMKD()
	{
		bool flag;
		if (!flag)
		{
			bool value__ = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)2L));
			RenderTextureFormat renderTextureFormat;
			RenderTexture renderTexture = new RenderTexture(-105, -86, 1, renderTextureFormat);
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			renderTexture.name = "4";
			renderTexture.hideFlags = (HideFlags)((ulong)-24L);
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			renderTexture.wrapMode = (TextureWrapMode)((ulong)0L);
			renderTexture.anisoLevel = 1;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("MRTBlending");
		int ocakbianlfj = 0;
		int ocakbianlfj2 = EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj;
		material.EnableKeyword("_DotSize");
		material.EnableKeyword("Collect");
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.LerpUnclamped(0f, 0f, 0f);
		int ocakbianlfj3 = 0;
		int kfialbbnfoc = EOGAKBPDLDF.KNJFNEJPNNH.KFIALBBNFOC;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj3;
		int ocakbianlfj4 = 0;
		int opnikdlbmih = EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj4;
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		int cignfiophlg = EOGAKBPDLDF.KNJFNEJPNNH.CIGNFIOPHLG;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Vector3 vector3;
		float z3 = vector3.z;
		int kgklcojipkc = EOGAKBPDLDF.KNJFNEJPNNH.KGKLCOJIPKC;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z;
		int cjnaiphahmj = EOGAKBPDLDF.KNJFNEJPNNH.CJNAIPHAHMJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z2;
		float opnikdlbmih2 = z3;
		int ndjgfddakln = EOGAKBPDLDF.KNJFNEJPNNH.NDJGFDDAKLN;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)opnikdlbmih2;
		Vector3 vector4;
		float z4 = vector4.z;
		Vector3 vector5;
		float z5 = vector5.z;
		Vector3 vector6;
		float z6 = vector6.z;
		int fiobinfmhhk = EOGAKBPDLDF.KNJFNEJPNNH.FIOBINFMHHK;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z4;
		int ggcmhiegidm = EOGAKBPDLDF.KNJFNEJPNNH.GGCMHIEGIDM;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z5;
		float opnikdlbmih3 = z6;
		int aibphgmlanj = EOGAKBPDLDF.KNJFNEJPNNH.AIBPHGMLANJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)opnikdlbmih3;
		int agjodcplakg = EOGAKBPDLDF.KNJFNEJPNNH.AGJODCPLAKG;
		int ijamipfepim = EOGAKBPDLDF.KNJFNEJPNNH.IJAMIPFEPIM;
		int pcgpbjdcnoh = EOGAKBPDLDF.KNJFNEJPNNH.PCGPBJDCNOH;
		int majlcofgolc = EOGAKBPDLDF.KNJFNEJPNNH.MAJLCOFGOLC;
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x000B9C80 File Offset: 0x000B7E80
	[Token(Token = "0x6001E80")]
	[Address(RVA = "0xAD6560", Offset = "0xAD5960", VA = "0x10AD6560")]
	private static Color IHJLAFCGDIP(Color EDEKBAHDNAO)
	{
		bool flag;
		if (!flag)
		{
			return EDEKBAHDNAO;
		}
	}

	// Token: 0x06001E81 RID: 7809 RVA: 0x000B9C98 File Offset: 0x000B7E98
	[Token(Token = "0x6001E81")]
	[Address(RVA = "0xAD2210", Offset = "0xAD1610", VA = "0x10AD2210")]
	private RenderTextureFormat CGDLPBFIFBA()
	{
		/*
An exception occurred when decompiling this method (06001E81)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.RenderTextureFormat EOGAKBPDLDF::CGDLPBFIFBA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:bool(var_0_08, call:bool(SystemInfo::SupportsRenderTextureFormat, conv.u8:uint64[exp:RenderTextureFormat](ldc.i8:int64[exp:uint64](0)))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x000B9CB0 File Offset: 0x000B7EB0
	[Token(Token = "0x6001E82")]
	[Address(RVA = "0xAD6670", Offset = "0xAD5A70", VA = "0x10AD6670")]
	public static void LOBMCALHHMK(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x000B9CFC File Offset: 0x000B7EFC
	[Token(Token = "0x6001E83")]
	[Address(RVA = "0xAD6D40", Offset = "0xAD6140", VA = "0x10AD6D40")]
	private Vector3 KOONGDGDBNF(float BCFOEOMPDNH, float DFFGMENJNLM)
	{
		/*
An exception occurred when decompiling this method (06001E83)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::KOONGDGDBNF(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:BCNFDAKNMMG(PKONAIIKBHF::DBFCEBFAMAF, ldloc:EOGAKBPDLDF[exp:PKONAIIKBHF](this), conv.u8:uint64[exp:BCNFDAKNMMG](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x000B9D14 File Offset: 0x000B7F14
	[Token(Token = "0x6001E84")]
	[Address(RVA = "0xAD76C0", Offset = "0xAD6AC0", VA = "0x10AD76C0")]
	public static Vector3 OACAKOHIBCF(Color HEIEHBLHIGJ)
	{
		/*
An exception occurred when decompiling this method (06001E84)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::OACAKOHIBCF(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](HEIEHBLHIGJ), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x000B9D30 File Offset: 0x000B7F30
	[Token(Token = "0x6001E85")]
	[Address(RVA = "0xAD79E0", Offset = "0xAD6DE0", VA = "0x10AD79E0")]
	private static Color OJEKLGPJHAN(Color EDEKBAHDNAO)
	{
		bool flag;
		if (!flag)
		{
			return EDEKBAHDNAO;
		}
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x000B9D48 File Offset: 0x000B7F48
	[Token(Token = "0x6001E86")]
	[Address(RVA = "0xAD7480", Offset = "0xAD6880", VA = "0x10AD7480")]
	private Vector3 MCDFEDEGGGA(float MIOPBNOACFK, float LLCBGEDMKJB)
	{
		/*
An exception occurred when decompiling this method (06001E86)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::MCDFEDEGGGA(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:BCNFDAKNMMG(PKONAIIKBHF::DBFCEBFAMAF, ldloc:EOGAKBPDLDF[exp:PKONAIIKBHF](this), conv.u8:uint64[exp:BCNFDAKNMMG](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x000B9D60 File Offset: 0x000B7F60
	[Token(Token = "0x6001E87")]
	[Address(RVA = "0xAD6670", Offset = "0xAD5A70", VA = "0x10AD6670")]
	public static void MGCOPJBMONB(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x000B9DAC File Offset: 0x000B7FAC
	[Token(Token = "0x6001E88")]
	[Address(RVA = "0xAD5010", Offset = "0xAD4410", VA = "0x10AD5010")]
	public static Vector3 HJGHKDBMPCB(Color BAKHMEMAILB)
	{
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Max(0f, 0f);
		Vector3 result;
		return result;
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x000B9DF4 File Offset: 0x000B7FF4
	[Token(Token = "0x6001E89")]
	[Address(RVA = "0xAD77E0", Offset = "0xAD6BE0", VA = "0x10AD77E0")]
	public static Vector3 OGLAJALIFPP(Color BAKHMEMAILB)
	{
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Max(0f, 0f);
		Vector3 result;
		return result;
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x000B9E3C File Offset: 0x000B803C
	[Token(Token = "0x6001E8A")]
	[Address(RVA = "0xAD3A40", Offset = "0xAD2E40", VA = "0x10AD3A40")]
	private void EKEPFLGACHH()
	{
		bool flag;
		if (!flag)
		{
			bool value__ = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)2L));
			RenderTextureFormat renderTextureFormat;
			RenderTexture renderTexture = new RenderTexture(1024, 32, 0, renderTextureFormat);
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			renderTexture.name = "Color Grading Log LUT";
			renderTexture.hideFlags = (HideFlags)((ulong)52L);
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			renderTexture.wrapMode = (TextureWrapMode)((ulong)1L);
			renderTexture.anisoLevel = 0;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Lut Generator");
		int ocakbianlfj = 0;
		int ocakbianlfj2 = EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj;
		material.EnableKeyword("TONEMAPPING_FILMIC");
		material.EnableKeyword("TONEMAPPING_NEUTRAL");
		float num = Mathf.LerpUnclamped(0f, 0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.LerpUnclamped(0f, 0f, (float)ocakbianlfj2);
		float num4 = Mathf.Max(0f, 0f);
		int ocakbianlfj3 = 0;
		int kfialbbnfoc = EOGAKBPDLDF.KNJFNEJPNNH.KFIALBBNFOC;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj3;
		int ocakbianlfj4 = 0;
		int opnikdlbmih = EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj4;
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		int cignfiophlg = EOGAKBPDLDF.KNJFNEJPNNH.CIGNFIOPHLG;
		int kgklcojipkc = EOGAKBPDLDF.KNJFNEJPNNH.KGKLCOJIPKC;
		int cjnaiphahmj = EOGAKBPDLDF.KNJFNEJPNNH.CJNAIPHAHMJ;
		int ndjgfddakln = EOGAKBPDLDF.KNJFNEJPNNH.NDJGFDDAKLN;
		int fiobinfmhhk = EOGAKBPDLDF.KNJFNEJPNNH.FIOBINFMHHK;
		int ggcmhiegidm = EOGAKBPDLDF.KNJFNEJPNNH.GGCMHIEGIDM;
		int aibphgmlanj = EOGAKBPDLDF.KNJFNEJPNNH.AIBPHGMLANJ;
		int agjodcplakg = EOGAKBPDLDF.KNJFNEJPNNH.AGJODCPLAKG;
		int ijamipfepim = EOGAKBPDLDF.KNJFNEJPNNH.IJAMIPFEPIM;
		int pcgpbjdcnoh = EOGAKBPDLDF.KNJFNEJPNNH.PCGPBJDCNOH;
		int majlcofgolc = EOGAKBPDLDF.KNJFNEJPNNH.MAJLCOFGOLC;
		Texture2D value = this.AFDPEBPJFEK();
		material.SetTextureImpl(majlcofgolc, value);
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x000B9FEC File Offset: 0x000B81EC
	[Token(Token = "0x6001E8B")]
	[Address(RVA = "0xAD14C0", Offset = "0xAD08C0", VA = "0x10AD14C0")]
	public static Vector3 ACMGONKPBHD(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001E8B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::ACMGONKPBHD(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x000BA008 File Offset: 0x000B8208
	[Token(Token = "0x6001E8C")]
	[Address(RVA = "0xAD8380", Offset = "0xAD7780", VA = "0x10AD8380")]
	private static Color PPBNCBAOGAF(Color EDEKBAHDNAO)
	{
		bool flag;
		if (!flag)
		{
			return EDEKBAHDNAO;
		}
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x000BA020 File Offset: 0x000B8220
	[Token(Token = "0x6001E8D")]
	[Address(RVA = "0xAD6080", Offset = "0xAD5480", VA = "0x10AD6080")]
	public void IGEINIHAECL()
	{
		float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
		int width = Screen.width;
		Rect rect;
		rect.m_Width = (float)width;
		rect.m_Height = (float)width;
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x000BA05C File Offset: 0x000B825C
	[Token(Token = "0x6001E8E")]
	[Address(RVA = "0xAD76A0", Offset = "0xAD6AA0", VA = "0x10AD76A0")]
	private TextureFormat NOBHPGNOBMO()
	{
		bool flag = SystemInfo.SupportsTextureFormat((TextureFormat)((ulong)17L));
		return TextureFormat.RGBA32;
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x000BA074 File Offset: 0x000B8274
	[Token(Token = "0x6001E8F")]
	[Address(RVA = "0xAD8030", Offset = "0xAD7430", VA = "0x10AD8030")]
	public static Vector3 PDEGPFHDGJK(Color FGOJMEIMLGI)
	{
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Max(0f, 0f);
		Vector3 result;
		return result;
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x000BA0BC File Offset: 0x000B82BC
	[Token(Token = "0x6001E90")]
	[Address(RVA = "0xAD6A10", Offset = "0xAD5E10", VA = "0x10AD6A10", Slot = "11")]
	public void IPIFOGNPEJD(Material GIBJMICCJGN)
	{
		bool flag;
		if (!flag)
		{
			this.IAPODDABMKD();
		}
		bool flag2 = this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L));
		string keyword = "Is server, gotta disconnect everyone.";
		if (flag2)
		{
			keyword = "";
		}
		GIBJMICCJGN.EnableKeyword(keyword);
		int cegadpapppo = EOGAKBPDLDF.KNJFNEJPNNH.CEGADPAPPPO;
		uint name;
		GIBJMICCJGN.SetFloatImpl((int)name, 0f);
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x000BA120 File Offset: 0x000B8320
	[Token(Token = "0x6001E91")]
	[Address(RVA = "0xAD6670", Offset = "0xAD5A70", VA = "0x10AD6670")]
	public static void IKHACNCMDBA(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000BA16C File Offset: 0x000B836C
	[Token(Token = "0x6001E92")]
	[Address(RVA = "0xAD61C0", Offset = "0xAD55C0", VA = "0x10AD61C0")]
	public static Vector3 IGOBICJDNGH(Color BAKHMEMAILB)
	{
		/*
An exception occurred when decompiling this method (06001E92)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::IGOBICJDNGH(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_04:; 	stloc:float32(var_9_19, call:float32(Mathf::Max, ldc.r4:float32(0.0), ldloc:bool[exp:float32](var_1))); 	stloc:float32(var_12_2A, call:float32(Mathf::Max, ldc.r4:float32(0.0), ldloc:bool[exp:float32](var_1))); 	stloc:float32(var_14_3B, call:float32(Mathf::Max, ldc.r4:float32(0.0), ldc.r4:float32(0.0))); 	stloc:float32(var_19_47, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_18))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x000BA1C4 File Offset: 0x000B83C4
	[Token(Token = "0x6001E93")]
	[Address(RVA = "0xAD6FA0", Offset = "0xAD63A0", VA = "0x10AD6FA0")]
	public static Vector3 LCGHEDILFAL(Color HIGINNALMAG)
	{
		/*
An exception occurred when decompiling this method (06001E93)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::LCGHEDILFAL(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_04:; 	stloc:float32(var_12_18, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_11))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x000BA1EC File Offset: 0x000B83EC
	[Token(Token = "0x6001E94")]
	[Address(RVA = "0xAD2CE0", Offset = "0xAD20E0", VA = "0x10AD2CE0")]
	private void EGDIOOFKMPN()
	{
		bool flag;
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)1L));
			RenderTexture renderTexture = new RenderTexture(-117, -4, 0, (RenderTextureFormat)((uint)1));
			renderTexture.name = "_WaveHeight";
			renderTexture.hideFlags = (HideFlags)((ulong)-90L);
			renderTexture.filterMode = (FilterMode)((ulong)0L);
			renderTexture.wrapMode = (TextureWrapMode)((ulong)1L);
			renderTexture.anisoLevel = 1;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_FurColor");
		int ocakbianlfj = 0;
		int ocakbianlfj2 = EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj;
		material.EnableKeyword("_BloomSourceTex");
		material.EnableKeyword("Attempting reconnect!");
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.LerpUnclamped(0f, 0f, 0f);
		int ocakbianlfj3 = 0;
		int kfialbbnfoc = EOGAKBPDLDF.KNJFNEJPNNH.KFIALBBNFOC;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj3;
		int ocakbianlfj4 = 0;
		int opnikdlbmih = EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH;
		EOGAKBPDLDF.KNJFNEJPNNH.OCAKBIANLFJ = ocakbianlfj4;
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		material.SetFloatImpl(58, 0f);
		int cignfiophlg = EOGAKBPDLDF.KNJFNEJPNNH.CIGNFIOPHLG;
		int kgklcojipkc = EOGAKBPDLDF.KNJFNEJPNNH.KGKLCOJIPKC;
		int cjnaiphahmj = EOGAKBPDLDF.KNJFNEJPNNH.CJNAIPHAHMJ;
		int ndjgfddakln = EOGAKBPDLDF.KNJFNEJPNNH.NDJGFDDAKLN;
		int x = 0;
		Vector3 vector;
		float z = vector.z;
		vector.x = (float)x;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.x = (float)x;
		Vector3 vector3;
		float z3 = vector3.z;
		int fiobinfmhhk = EOGAKBPDLDF.KNJFNEJPNNH.FIOBINFMHHK;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z;
		Material material2 = material;
		int ggcmhiegidm = EOGAKBPDLDF.KNJFNEJPNNH.GGCMHIEGIDM;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z2;
		int aibphgmlanj = EOGAKBPDLDF.KNJFNEJPNNH.AIBPHGMLANJ;
		EOGAKBPDLDF.KNJFNEJPNNH.OPNIKDLBMIH = (int)z3;
		int agjodcplakg = EOGAKBPDLDF.KNJFNEJPNNH.AGJODCPLAKG;
		int ijamipfepim = EOGAKBPDLDF.KNJFNEJPNNH.IJAMIPFEPIM;
		int pcgpbjdcnoh = EOGAKBPDLDF.KNJFNEJPNNH.PCGPBJDCNOH;
		int majlcofgolc = EOGAKBPDLDF.KNJFNEJPNNH.MAJLCOFGOLC;
		Texture2D value;
		material2.SetTextureImpl(majlcofgolc, value);
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000BA3B8 File Offset: 0x000B85B8
	[Token(Token = "0x6001E95")]
	[Address(RVA = "0xAD1C50", Offset = "0xAD1050", VA = "0x10AD1C50")]
	private RenderTextureFormat BEIFCNGABBD()
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)1L));
		return RenderTextureFormat.Depth;
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x000BA3D0 File Offset: 0x000B85D0
	[Token(Token = "0x6001E96")]
	[Address(RVA = "0xAD7430", Offset = "0xAD6830", VA = "0x10AD7430", Slot = "12")]
	public bool LKIBJPPGIGH()
	{
		return true;
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x000BA3F4 File Offset: 0x000B85F4
	[Token(Token = "0x6001E97")]
	[Address(RVA = "0xAD2750", Offset = "0xAD1B50", VA = "0x10AD2750")]
	public static Vector3 DFCJMHJHNPP(Color FGOJMEIMLGI)
	{
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Max(0f, 0f);
		Vector3 result;
		return result;
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x000BA43C File Offset: 0x000B863C
	[Token(Token = "0x6001E98")]
	[Address(RVA = "0xAD6700", Offset = "0xAD5B00", VA = "0x10AD6700")]
	private TextureFormat IMENPHONAEK()
	{
		bool flag = SystemInfo.SupportsTextureFormat((TextureFormat)((ulong)-29L));
		return TextureFormat.ARGB32;
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x000BA454 File Offset: 0x000B8654
	[Token(Token = "0x6001E99")]
	[Address(RVA = "0xAD26C0", Offset = "0xAD1AC0", VA = "0x10AD26C0")]
	public static void IJNMGGMDHIM(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x000BA4A0 File Offset: 0x000B86A0
	[Token(Token = "0x6001E9A")]
	[Address(RVA = "0xAD6F10", Offset = "0xAD6310", VA = "0x10AD6F10")]
	private bool KOPOPFFEBOB(RenderTexture NCNDJAPKHHO)
	{
		bool flag = NCNDJAPKHHO.IsCreated();
		bool result;
		return result;
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x06001E9B RID: 7835 RVA: 0x000BA4C0 File Offset: 0x000B86C0
	[Token(Token = "0x17000052")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001E9B")]
		[Address(RVA = "0xAD4830", Offset = "0xAD3C30", VA = "0x10AD4830", Slot = "5")]
		get
		{
			BCNFDAKNMMG dbfcebfamaf;
			do
			{
				dbfcebfamaf = this.DBFCEBFAMAF;
			}
			while (dbfcebfamaf == 0);
			return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
		}
	}

	// Token: 0x06001E9C RID: 7836 RVA: 0x000BA4E4 File Offset: 0x000B86E4
	[Token(Token = "0x6001E9C")]
	[Address(RVA = "0xAD15C0", Offset = "0xAD09C0", VA = "0x10AD15C0")]
	private float AEOMGGBMABJ(float MIOPBNOACFK)
	{
		return MIOPBNOACFK;
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x000BA4F4 File Offset: 0x000B86F4
	[Token(Token = "0x6001E9D")]
	[Address(RVA = "0xAD4E60", Offset = "0xAD4260", VA = "0x10AD4E60")]
	public static void GMAGGHIOHHL(Color HEIEHBLHIGJ, Color BAKHMEMAILB, Color LPFDJPOMAIE, out Vector3 PNMEGHMBJNM, out Vector3 HEJOAHFJMGL, out Vector3 JOCIDBBABBD)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref HEJOAHFJMGL;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref HEJOAHFJMGL;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x000BA540 File Offset: 0x000B8740
	[Token(Token = "0x6001E9E")]
	[Address(RVA = "0xAD1F70", Offset = "0xAD1370", VA = "0x10AD1F70", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		this.FBAJOHNGBBD = (ulong)0L;
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x000BA55C File Offset: 0x000B875C
	[Token(Token = "0x6001E9F")]
	[Address(RVA = "0xAD3870", Offset = "0xAD2C70", VA = "0x10AD3870")]
	public static Vector3 EKEHOMOLADB(Color HIGINNALMAG)
	{
		Vector3 result;
		return result;
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x000BA574 File Offset: 0x000B8774
	[Token(Token = "0x6001EA0")]
	[Address(RVA = "0xAD19C0", Offset = "0xAD0DC0", VA = "0x10AD19C0")]
	private Vector3 AJIHOALDKEG(float MIOPBNOACFK, float LLCBGEDMKJB)
	{
		/*
An exception occurred when decompiling this method (06001EA0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::AJIHOALDKEG(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:BCNFDAKNMMG(PKONAIIKBHF::DBFCEBFAMAF, ldloc:EOGAKBPDLDF[exp:PKONAIIKBHF](this), conv.u8:uint64[exp:BCNFDAKNMMG](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x000BA58C File Offset: 0x000B878C
	[Token(Token = "0x6001EA1")]
	[Address(RVA = "0xAD22C0", Offset = "0xAD16C0", VA = "0x10AD22C0")]
	public static Vector3 CLFPJCHFNEH(Color FGOJMEIMLGI)
	{
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Max(0f, 0f);
		Vector3 result;
		return result;
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x000BA5DC File Offset: 0x000B87DC
	[Token(Token = "0x6001EA2")]
	[Address(RVA = "0xAD1D70", Offset = "0xAD1170", VA = "0x10AD1D70")]
	public static void BGGIMMNDEOD(Color HEIEHBLHIGJ, Color BAKHMEMAILB, Color LPFDJPOMAIE, out Vector3 PNMEGHMBJNM, out Vector3 HEJOAHFJMGL, out Vector3 JOCIDBBABBD)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref HEJOAHFJMGL;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref HEJOAHFJMGL;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x000BA630 File Offset: 0x000B8830
	[Token(Token = "0x6001EA3")]
	[Address(RVA = "0xAD5200", Offset = "0xAD4600", VA = "0x10AD5200")]
	private static Color HMBMFONPPJE(Color EDEKBAHDNAO)
	{
		bool flag;
		if (!flag)
		{
			return EDEKBAHDNAO;
		}
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x000BA648 File Offset: 0x000B8848
	[Token(Token = "0x6001EA4")]
	[Address(RVA = "0xAD1600", Offset = "0xAD0A00", VA = "0x10AD1600")]
	private float AFDKIPHODDO(float MIOPBNOACFK)
	{
		return MIOPBNOACFK;
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x000BA658 File Offset: 0x000B8858
	[Token(Token = "0x6001EA5")]
	[Address(RVA = "0xAD6CB0", Offset = "0xAD60B0", VA = "0x10AD6CB0")]
	private bool KIAOBLJDEDB(RenderTexture NCNDJAPKHHO)
	{
		bool flag = NCNDJAPKHHO.IsCreated();
		bool result;
		return result;
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x000BA678 File Offset: 0x000B8878
	[Token(Token = "0x6001EA6")]
	[Address(RVA = "0xAD2510", Offset = "0xAD1910", VA = "0x10AD2510")]
	public static void DDPMFBOGAAG(Color HEIEHBLHIGJ, Color BAKHMEMAILB, Color LPFDJPOMAIE, out Vector3 PNMEGHMBJNM, out Vector3 HEJOAHFJMGL, out Vector3 JOCIDBBABBD)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref HEJOAHFJMGL;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref HEJOAHFJMGL;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x000BA6C4 File Offset: 0x000B88C4
	[Token(Token = "0x6001EA7")]
	[Address(RVA = "0xAD7D90", Offset = "0xAD7190", VA = "0x10AD7D90", Slot = "10")]
	public override void PCFIKCDHECN(Material GIBJMICCJGN)
	{
		bool flag;
		if (!flag)
		{
			this.EKEPFLGACHH();
		}
		bool flag2 = this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L));
		string keyword = "COLOR_GRADING";
		if (flag2)
		{
			keyword = "COLOR_GRADING_LOG_VIEW";
		}
		GIBJMICCJGN.EnableKeyword(keyword);
		int cegadpapppo = EOGAKBPDLDF.KNJFNEJPNNH.CEGADPAPPPO;
		uint name;
		GIBJMICCJGN.SetFloatImpl((int)name, 0f);
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x000BA728 File Offset: 0x000B8928
	[Token(Token = "0x6001EA8")]
	[Address(RVA = "0xAD7320", Offset = "0xAD6720", VA = "0x10AD7320")]
	private static Color LJIMKBBNKMK(Color EDEKBAHDNAO)
	{
		bool flag;
		if (!flag)
		{
			return EDEKBAHDNAO;
		}
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x000BA740 File Offset: 0x000B8940
	[Token(Token = "0x6001EA9")]
	[Address(RVA = "0xAD7220", Offset = "0xAD6620", VA = "0x10AD7220")]
	public static Vector3 LHLGJDPELDJ(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001EA9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::LHLGJDPELDJ(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x000BA75C File Offset: 0x000B895C
	[Token(Token = "0x6001EAA")]
	[Address(RVA = "0xAD4B40", Offset = "0xAD3F40", VA = "0x10AD4B40")]
	public static void GHIDIFDNIMP(Color HEIEHBLHIGJ, Color BAKHMEMAILB, Color LPFDJPOMAIE, out Vector3 PNMEGHMBJNM, out Vector3 HEJOAHFJMGL, out Vector3 JOCIDBBABBD)
	{
		Color edekbahdnao;
		Color color = EOGAKBPDLDF.PPBNCBAOGAF(edekbahdnao);
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		float num = Mathf.Max(0f, 0f);
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x000BA7BC File Offset: 0x000B89BC
	[Token(Token = "0x6001EAB")]
	[Address(RVA = "0xAD6720", Offset = "0xAD5B20", VA = "0x10AD6720")]
	private Vector3 IMLKMEKGLNL(float BCFOEOMPDNH, float DFFGMENJNLM)
	{
		/*
An exception occurred when decompiling this method (06001EAB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::IMLKMEKGLNL(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:BCNFDAKNMMG(PKONAIIKBHF::DBFCEBFAMAF, ldloc:EOGAKBPDLDF[exp:PKONAIIKBHF](this), conv.u8:uint64[exp:BCNFDAKNMMG](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x000BA7D4 File Offset: 0x000B89D4
	[Token(Token = "0x6001EAC")]
	[Address(RVA = "0xAD1A90", Offset = "0xAD0E90", VA = "0x10AD1A90")]
	public static Vector3 AJNEAMHJOAG(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001EAC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::AJNEAMHJOAG(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x000BA7F0 File Offset: 0x000B89F0
	[Token(Token = "0x6001EAD")]
	[Address(RVA = "0xAD2230", Offset = "0xAD1630", VA = "0x10AD2230")]
	public static void CHIPEEFCMJC(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x000BA83C File Offset: 0x000B8A3C
	[Token(Token = "0x6001EAE")]
	[Address(RVA = "0xAD2C90", Offset = "0xAD2090", VA = "0x10AD2C90", Slot = "13")]
	public bool ECENKJDPJPN()
	{
		return true;
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x000BA860 File Offset: 0x000B8A60
	[Token(Token = "0x6001EAF")]
	[Address(RVA = "0xAD1B90", Offset = "0xAD0F90", VA = "0x10AD1B90")]
	private Vector3 AKHNCBHGHHK(float MIOPBNOACFK, float LLCBGEDMKJB)
	{
		/*
An exception occurred when decompiling this method (06001EAF)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::AKHNCBHGHHK(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:BCNFDAKNMMG(PKONAIIKBHF::DBFCEBFAMAF, ldloc:EOGAKBPDLDF[exp:PKONAIIKBHF](this), conv.u8:uint64[exp:BCNFDAKNMMG](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x000BA878 File Offset: 0x000B8A78
	[Token(Token = "0x6001EB0")]
	[Address(RVA = "0xAD1C70", Offset = "0xAD1070", VA = "0x10AD1C70")]
	public static Vector3 BFIIIFCBIBF(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001EB0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::BFIIIFCBIBF(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x000BA894 File Offset: 0x000B8A94
	[Token(Token = "0x6001EB1")]
	[Address(RVA = "0xAD1FE0", Offset = "0xAD13E0", VA = "0x10AD1FE0")]
	public static void BMJFPKHHPEC(Color HEIEHBLHIGJ, Color BAKHMEMAILB, Color LPFDJPOMAIE, out Vector3 PNMEGHMBJNM, out Vector3 HEJOAHFJMGL, out Vector3 JOCIDBBABBD)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref HEJOAHFJMGL;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref HEJOAHFJMGL;
		Vector3 vector3 = EOGAKBPDLDF.FFIEBGDKPPC(ref PNMEGHMBJNM, 0f, 0f);
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x000BA8F8 File Offset: 0x000B8AF8
	[Token(Token = "0x6001EB2")]
	[Address(RVA = "0xAD29A0", Offset = "0xAD1DA0", VA = "0x10AD29A0")]
	private Vector3 DIIFNOEMCDK(float BCFOEOMPDNH, float DFFGMENJNLM)
	{
		/*
An exception occurred when decompiling this method (06001EB2)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::DIIFNOEMCDK(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_00:; 	brtrue(IL_00, cle:bool(ldc.i4:int32(0), ldloc:float32[exp:int32](DFFGMENJNLM))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1815
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1815
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1783
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x000BA908 File Offset: 0x000B8B08
	[Token(Token = "0x6001EB3")]
	[Address(RVA = "0xAD44F0", Offset = "0xAD38F0", VA = "0x10AD44F0")]
	public static Vector3 FDGBJCLCKAN(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001EB3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::FDGBJCLCKAN(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x000BA924 File Offset: 0x000B8B24
	[Token(Token = "0x6001EB4")]
	[Address(RVA = "0xAD5310", Offset = "0xAD4710", VA = "0x10AD5310", Slot = "14")]
	public void HPKDFLJPDFC(Material GIBJMICCJGN)
	{
		bool flag;
		if (!flag)
		{
			this.EGDIOOFKMPN();
		}
		bool flag2 = this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L));
		string keyword = "_ReflectionStrength";
		if (flag2)
		{
			keyword = "_GlobalStrength";
		}
		GIBJMICCJGN.EnableKeyword(keyword);
		int cegadpapppo = EOGAKBPDLDF.KNJFNEJPNNH.CEGADPAPPPO;
		uint name;
		GIBJMICCJGN.SetFloatImpl((int)name, 0f);
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x000BA988 File Offset: 0x000B8B88
	[Token(Token = "0x6001EB5")]
	[Address(RVA = "0xAD25A0", Offset = "0xAD19A0", VA = "0x10AD25A0")]
	private static Vector3 DEJNIJAEIBH(Vector3 IGBJAPAEELL, float CLNJLFIHKPK, float GILNPHPJCDD)
	{
		float num = Mathf.Clamp(0f, 0f, 0f);
		IGBJAPAEELL.z = 0f;
		return IGBJAPAEELL;
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x000BA9B8 File Offset: 0x000B8BB8
	[Token(Token = "0x6001EB6")]
	[Address(RVA = "0xAD7660", Offset = "0xAD6A60", VA = "0x10AD7660")]
	private float MGDKOCDCHMM(float MIOPBNOACFK)
	{
		return MIOPBNOACFK;
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x000BA9C8 File Offset: 0x000B8BC8
	[Token(Token = "0x6001EB7")]
	[Address(RVA = "0xAD7550", Offset = "0xAD6950", VA = "0x10AD7550")]
	public static Vector3 MCKJILKCJON(Color HEIEHBLHIGJ)
	{
		/*
An exception occurred when decompiling this method (06001EB7)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::MCKJILKCJON(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](HEIEHBLHIGJ), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x000BA9E4 File Offset: 0x000B8BE4
	[Token(Token = "0x6001EB8")]
	[Address(RVA = "0xAD4710", Offset = "0xAD3B10", VA = "0x10AD4710")]
	private static Vector3 FFIEBGDKPPC(Vector3 IGBJAPAEELL, float CLNJLFIHKPK, float GILNPHPJCDD)
	{
		float num = Mathf.Clamp(0f, 0f, 0f);
		IGBJAPAEELL.z = 0f;
		return IGBJAPAEELL;
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x000BAA14 File Offset: 0x000B8C14
	[Token(Token = "0x6001EB9")]
	[Address(RVA = "0xAD2B70", Offset = "0xAD1F70", VA = "0x10AD2B70")]
	private static Vector3 DLNAPBFPOIH(Vector3 IGBJAPAEELL, float CLNJLFIHKPK, float GILNPHPJCDD)
	{
		float num = Mathf.Clamp(0f, 0f, 0f);
		IGBJAPAEELL.z = 0f;
		return IGBJAPAEELL;
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x000BAA44 File Offset: 0x000B8C44
	[Token(Token = "0x6001EBA")]
	[Address(RVA = "0xAD26C0", Offset = "0xAD1AC0", VA = "0x10AD26C0")]
	public static void DEKGKMCIPFG(Color AGFJBEOMGEA, Color FGOJMEIMLGI, Color HIGINNALMAG, out Vector3 GIANGCCNHMB, out Vector3 LNHFCNBJEKB, out Vector3 JAOENKEJCME)
	{
		Vector3 vector;
		float z = vector.z;
		vector.z = z;
		vector.x = ref LNHFCNBJEKB;
		Vector3 vector2;
		float z2 = vector2.z;
		vector2.z = z2;
		vector2.x = ref LNHFCNBJEKB;
		Vector3 vector3;
		float z3 = vector3.z;
		vector3.z = z3;
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x000BAA90 File Offset: 0x000B8C90
	[Token(Token = "0x6001EBB")]
	[Address(RVA = "0xAD7AF0", Offset = "0xAD6EF0", VA = "0x10AD7AF0", Slot = "15")]
	public void OLNCAKAJHFN(Material GIBJMICCJGN)
	{
		bool flag;
		if (!flag)
		{
			this.EKEPFLGACHH();
		}
		bool flag2 = this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L));
		string keyword = "Custard";
		if (flag2)
		{
			keyword = "BEAUTIFY_VIGNETTING";
		}
		GIBJMICCJGN.EnableKeyword(keyword);
		int cegadpapppo = EOGAKBPDLDF.KNJFNEJPNNH.CEGADPAPPPO;
		uint name;
		GIBJMICCJGN.SetFloatImpl((int)name, 0f);
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000BAAF4 File Offset: 0x000B8CF4
	[Token(Token = "0x6001EBC")]
	[Address(RVA = "0xAD45F0", Offset = "0xAD39F0", VA = "0x10AD45F0")]
	public static Vector3 FFCJNDECCDP(Color HEIEHBLHIGJ)
	{
		/*
An exception occurred when decompiling this method (06001EBC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::FFCJNDECCDP(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](HEIEHBLHIGJ), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x000BAB10 File Offset: 0x000B8D10
	[Token(Token = "0x6001EBD")]
	[Address(RVA = "0xAD8280", Offset = "0xAD7680", VA = "0x10AD8280")]
	public static Vector3 PFEEGIMBLII(Color LPFDJPOMAIE)
	{
		/*
An exception occurred when decompiling this method (06001EBD)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::PFEEGIMBLII(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](LPFDJPOMAIE), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x000BAB2C File Offset: 0x000B8D2C
	[Token(Token = "0x6001EBE")]
	[Address(RVA = "0xAD4880", Offset = "0xAD3C80", VA = "0x10AD4880")]
	private RenderTextureFormat FPEHBHAFPOP()
	{
		/*
An exception occurred when decompiling this method (06001EBE)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.RenderTextureFormat EOGAKBPDLDF::FPEHBHAFPOP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:bool(var_0_08, call:bool(SystemInfo::SupportsRenderTextureFormat, conv.u8:uint64[exp:RenderTextureFormat](ldc.i8:int64[exp:uint64](2)))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x000BAB44 File Offset: 0x000B8D44
	[Token(Token = "0x6001EBF")]
	[Address(RVA = "0xAD1640", Offset = "0xAD0A40", VA = "0x10AD1640")]
	private Texture2D AFDPEBPJFEK()
	{
		Texture2D fbajohngbbd = this.FBAJOHNGBBD;
		bool flag;
		if (flag)
		{
			bool flag2 = SystemInfo.SupportsTextureFormat((TextureFormat)((ulong)17L));
			TextureFormat textureFormat;
			Texture2D texture2D = new Texture2D(128, 2, textureFormat, false, true);
			uint value__;
			textureFormat.value__ = (int)value__;
			texture2D.name = "Internal Curves Texture";
			texture2D.hideFlags = (HideFlags)((ulong)52L);
			texture2D.anisoLevel = 0;
			texture2D.wrapMode = (TextureWrapMode)((ulong)1L);
			texture2D.filterMode = (FilterMode)((ulong)1L);
			this.FBAJOHNGBBD = texture2D;
		}
		int num = 0;
		int num2 = 0;
		Color[] cemblkodlln = this.CEMBLKODLLN;
		Color[] array = cemblkodlln;
		if (num < array.Length)
		{
			Color[] cemblkodlln2 = this.CEMBLKODLLN;
			num2 += 16;
			num++;
			Texture2D fbajohngbbd2 = this.FBAJOHNGBBD;
			this.FBAJOHNGBBD.Apply(false, false);
			return this.FBAJOHNGBBD;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000BAC1C File Offset: 0x000B8E1C
	[Token(Token = "0x6001EC0")]
	[Address(RVA = "0xAD1EE0", Offset = "0xAD12E0", VA = "0x10AD1EE0")]
	private bool BGPHBKAOKMB(RenderTexture NCNDJAPKHHO)
	{
		bool flag = NCNDJAPKHHO.IsCreated();
		bool result;
		return result;
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x000BAC3C File Offset: 0x000B8E3C
	[Token(Token = "0x6001EC1")]
	[Address(RVA = "0xAD6470", Offset = "0xAD5870", VA = "0x10AD6470")]
	public static Vector3 IHFAJOFEPLF(Color AGFJBEOMGEA)
	{
		/*
An exception occurred when decompiling this method (06001EC1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 EOGAKBPDLDF::IHFAJOFEPLF(UnityEngine.Color)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_06, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_3))); 	stfld:float32(Color::b, ldloc:Color[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Color&](AGFJBEOMGEA), ldloc:float32(var_4_06)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x000BAC58 File Offset: 0x000B8E58
	[Token(Token = "0x6001EC2")]
	[Address(RVA = "0xAD48A0", Offset = "0xAD3CA0", VA = "0x10AD48A0", Slot = "16")]
	public void GGDDJABIOLA(Material GIBJMICCJGN)
	{
		bool flag;
		if (!flag)
		{
			this.EKEPFLGACHH();
		}
		bool flag2 = this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L));
		string keyword = "";
		if (flag2)
		{
			keyword = "_TimeX";
		}
		GIBJMICCJGN.EnableKeyword(keyword);
		int cegadpapppo = EOGAKBPDLDF.KNJFNEJPNNH.CEGADPAPPPO;
		uint name;
		GIBJMICCJGN.SetFloatImpl((int)name, 0f);
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x000BACBC File Offset: 0x000B8EBC
	[Token(Token = "0x6001EC3")]
	[Address(RVA = "0xAD4EF0", Offset = "0xAD42F0", VA = "0x10AD4EF0")]
	private static Vector3 HFPKCHAGMGE(Vector3 IGBJAPAEELL, float CLNJLFIHKPK, float GILNPHPJCDD)
	{
		float num = Mathf.Clamp(0f, 0f, 0f);
		IGBJAPAEELL.z = 0f;
		return IGBJAPAEELL;
	}

	// Token: 0x0400044D RID: 1101
	[Token(Token = "0x400044D")]
	private const int BBBJKPADONN = 32;

	// Token: 0x0400044E RID: 1102
	[Token(Token = "0x400044E")]
	private const int DODIJMHBCKH = 128;

	// Token: 0x0400044F RID: 1103
	[Token(Token = "0x400044F")]
	private const float JFBLFPACLHB = 0.0078125f;

	// Token: 0x04000450 RID: 1104
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000450")]
	private Texture2D FBAJOHNGBBD;

	// Token: 0x04000451 RID: 1105
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000451")]
	private Color[] CEMBLKODLLN;

	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	private static class KNJFNEJPNNH
	{
		// Token: 0x06001EC4 RID: 7876 RVA: 0x000BACEC File Offset: 0x000B8EEC
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001EC4")]
		[Address(RVA = "0xADFCD0", Offset = "0xADF0D0", VA = "0x10ADFCD0")]
		static KNJFNEJPNNH()
		{
		}

		// Token: 0x04000452 RID: 1106
		[Token(Token = "0x4000452")]
		internal static readonly int OCAKBIANLFJ = Shader.PropertyToID("_LutParams");

		// Token: 0x04000453 RID: 1107
		[Token(Token = "0x4000453")]
		internal static readonly int KFIALBBNFOC = Shader.PropertyToID("_NeutralTonemapperParams1");

		// Token: 0x04000454 RID: 1108
		[Token(Token = "0x4000454")]
		internal static readonly int OPNIKDLBMIH = Shader.PropertyToID("_NeutralTonemapperParams2");

		// Token: 0x04000455 RID: 1109
		[Token(Token = "0x4000455")]
		internal static readonly int AOIFKGDFCAN = Shader.PropertyToID("_HueShift");

		// Token: 0x04000456 RID: 1110
		[Token(Token = "0x4000456")]
		internal static readonly int IDNDNBBEHCH = Shader.PropertyToID("_Saturation");

		// Token: 0x04000457 RID: 1111
		[Token(Token = "0x4000457")]
		internal static readonly int AJIFKDALDEJ = Shader.PropertyToID("_Contrast");

		// Token: 0x04000458 RID: 1112
		[Token(Token = "0x4000458")]
		internal static readonly int CIGNFIOPHLG = Shader.PropertyToID("_Balance");

		// Token: 0x04000459 RID: 1113
		[Token(Token = "0x4000459")]
		internal static readonly int KGKLCOJIPKC = Shader.PropertyToID("_Lift");

		// Token: 0x0400045A RID: 1114
		[Token(Token = "0x400045A")]
		internal static readonly int CJNAIPHAHMJ = Shader.PropertyToID("_InvGamma");

		// Token: 0x0400045B RID: 1115
		[Token(Token = "0x400045B")]
		internal static readonly int NDJGFDDAKLN = Shader.PropertyToID("_Gain");

		// Token: 0x0400045C RID: 1116
		[Token(Token = "0x400045C")]
		internal static readonly int FIOBINFMHHK = Shader.PropertyToID("_Slope");

		// Token: 0x0400045D RID: 1117
		[Token(Token = "0x400045D")]
		internal static readonly int GGCMHIEGIDM = Shader.PropertyToID("_Power");

		// Token: 0x0400045E RID: 1118
		[Token(Token = "0x400045E")]
		internal static readonly int AIBPHGMLANJ = Shader.PropertyToID("_Offset");

		// Token: 0x0400045F RID: 1119
		[Token(Token = "0x400045F")]
		internal static readonly int AGJODCPLAKG = Shader.PropertyToID("_ChannelMixerRed");

		// Token: 0x04000460 RID: 1120
		[Token(Token = "0x4000460")]
		internal static readonly int IJAMIPFEPIM = Shader.PropertyToID("_ChannelMixerGreen");

		// Token: 0x04000461 RID: 1121
		[Token(Token = "0x4000461")]
		internal static readonly int PCGPBJDCNOH = Shader.PropertyToID("_ChannelMixerBlue");

		// Token: 0x04000462 RID: 1122
		[Token(Token = "0x4000462")]
		internal static readonly int MAJLCOFGOLC = Shader.PropertyToID("_Curves");

		// Token: 0x04000463 RID: 1123
		[Token(Token = "0x4000463")]
		internal static readonly int DMHPHGNBHFM = Shader.PropertyToID("_LogLut");

		// Token: 0x04000464 RID: 1124
		[Token(Token = "0x4000464")]
		internal static readonly int CEGADPAPPPO = Shader.PropertyToID("_LogLut_Params");

		// Token: 0x04000465 RID: 1125
		[Token(Token = "0x4000465")]
		internal static readonly int GLFHMAIINIP = Shader.PropertyToID("_ExposureEV");
	}
}
