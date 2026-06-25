using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000013 RID: 19
[Token(Token = "0x2000013")]
public class CUIColorPicker : MonoBehaviour
{
	// Token: 0x060002C9 RID: 713 RVA: 0x00016ED8 File Offset: 0x000150D8
	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x704BD0", Offset = "0x703FD0", VA = "0x10704BD0")]
	private void PPPBLNMNPBL(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (060002C9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::PPPBLNMNPBL(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00017270 File Offset: 0x00015470
	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject HINCAKIBKPA(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color PPAGDIKOPFL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0001729C File Offset: 0x0001549C
	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x6FD2B0", Offset = "0x6FC6B0", VA = "0x106FD2B0")]
	private static bool HLJPCHIIOEH(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00017348 File Offset: 0x00015548
	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x6FB440", Offset = "0x6FA840", VA = "0x106FB440")]
	public void FEHDBIFBHJD()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)67));
		ulong num4;
		num4 += num4;
		num4 += num4;
		num4 += num4;
		ulong num5;
		num5 += num5;
		long num6 = (long)(num5 * (ulong)((uint)186));
		int value = num;
		num6.m_value = (long)value;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x000173A0 File Offset: 0x000155A0
	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void PEGHDHAMKID()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x060002CF RID: 719 RVA: 0x000173B8 File Offset: 0x000155B8
	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject CBGIEIMOJCA(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x000173E4 File Offset: 0x000155E4
	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void SetOnValueChangeCallback(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color HHHGODNAFDA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x000173F8 File Offset: 0x000155F8
	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x6FC940", Offset = "0x6FBD40", VA = "0x106FC940")]
	private void GBKPMBMDKEG()
	{
		bool flag = ObscuredPrefs.HasKey("_DotSize");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00017424 File Offset: 0x00015624
	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x702900", Offset = "0x701D00", VA = "0x10702900")]
	private void NANAICFIPPE(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (060002D3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::NANAICFIPPE(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00017770 File Offset: 0x00015970
	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x704B50", Offset = "0x703F50", VA = "0x10704B50")]
	private static Vector2 POMGDEBEGBE(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00017794 File Offset: 0x00015994
	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject FJKOFNGGOMI(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x000177C0 File Offset: 0x000159C0
	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x705530", Offset = "0x704930", VA = "0x10705530")]
	public void SetRandomColor()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)1000));
		ulong num4;
		num4 += num4;
		long num5 = (long)(num4 * (ulong)((uint)1000));
		ulong num6;
		num6 += num6;
		long num7 = (long)(num6 * (ulong)((uint)1000));
		int value = num;
		num7.m_value = (long)value;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00017818 File Offset: 0x00015A18
	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x6F8580", Offset = "0x6F7980", VA = "0x106F8580")]
	private void Awake()
	{
		bool flag = ObscuredPrefs.HasKey("FurColorR");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00017844 File Offset: 0x00015A44
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x6FA5D0", Offset = "0x6F99D0", VA = "0x106FA5D0")]
	private void EKGFNNHKGIJ(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (060002D8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::EKGFNNHKGIJ(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00017BB4 File Offset: 0x00015DB4
	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x6FAF80", Offset = "0x6FA380", VA = "0x106FAF80")]
	private static bool EOOOHHMGAJA(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060002DA RID: 730 RVA: 0x00002050 File Offset: 0x00000250
	// (set) Token: 0x06000345 RID: 837 RVA: 0x0001AFD8 File Offset: 0x000191D8
	[Token(Token = "0x17000011")]
	public Color HMBEBEACEMD
	{
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x7056B0", Offset = "0x704AB0", VA = "0x107056B0")]
		set
		{
		}
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color PELAAPJMHHK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00017C60 File Offset: 0x00015E60
	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x704520", Offset = "0x703920", VA = "0x10704520")]
	private static bool OLOCOCGBOHJ(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00017D0C File Offset: 0x00015F0C
	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void JBDOGIJHDLI()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00017D24 File Offset: 0x00015F24
	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x6FB590", Offset = "0x6FA990", VA = "0x106FB590")]
	public void FELIPAEEEBG()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)162));
		ulong num4;
		num4 += num4;
		long num5 = (long)(num4 * (ulong)((uint)117));
		ulong num6;
		num6 += num6;
		long num7 = (long)(num6 * (ulong)((uint)167));
		int value = num;
		num7.m_value = (long)value;
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00017D7C File Offset: 0x00015F7C
	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x704760", Offset = "0x703B60", VA = "0x10704760")]
	private static bool OMOAKHAIEIJ(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x00017E28 File Offset: 0x00016028
	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x6FF630", Offset = "0x6FEA30", VA = "0x106FF630")]
	private static Vector2 KHEGDLEGFDL(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00017E4C File Offset: 0x0001604C
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void Update()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00017E64 File Offset: 0x00016064
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x6FA160", Offset = "0x6F9560", VA = "0x106FA160")]
	public void EHCCDHFKMHN()
	{
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00017E74 File Offset: 0x00016074
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void PGEPHKNPELK(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00017E88 File Offset: 0x00016088
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x6FA1F0", Offset = "0x6F95F0", VA = "0x106FA1F0")]
	private void EJOHOHGNKNI(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("HAT").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("A NEWBORN INVASION HAS BEGUN").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("|").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("_LIGHTING_ON").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[8];
		Color red = Color.red;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		Color[] array2 = new Color[3];
		int num = 0;
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[4] = num;
		int num2 = 0;
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[4] = num2;
		int num3 = 0;
		if (array2.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		array2[20] = num3;
		if (hueColors.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex;
		string stackTraceString = ex._stackTraceString;
		array2[12] = stackTraceString;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(1, 0);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 0)
		{
		}
		Color color = hueColors2[0];
		throw new NullReferenceException();
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001808C File Offset: 0x0001628C
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject DNLJAICBDGC(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x000180B8 File Offset: 0x000162B8
	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x6F94B0", Offset = "0x6F88B0", VA = "0x106F94B0")]
	private void CBBKPDNPGKD(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("NetworkManager").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("NetworkManager").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("Custard").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("Custard").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("_WaveFoam").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[5];
		Color red = Color.red;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		IndexOutOfRangeException ex;
		Color[] array2 = new Color[ex];
		int num = 0;
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[4] = num;
		int num2 = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num2;
		int num3 = 0;
		if (array2.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		array2[16] = num3;
		if (hueColors.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex2;
		string stackTraceString = ex2._stackTraceString;
		array2[12] = stackTraceString;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(1, 1);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 0)
		{
		}
		Color color = hueColors2[0];
		throw new NullReferenceException();
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x000182BC File Offset: 0x000164BC
	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x6FEE00", Offset = "0x6FE200", VA = "0x106FEE00")]
	public void JKKLMEBHJBL()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)167));
		ulong num4;
		num4 += num4;
		long num5 = (long)(num4 * (ulong)((uint)178));
		ulong num6;
		num6 += num6;
		num6 += num6;
		int value = num;
		num6.m_value = (ulong)value;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x00018310 File Offset: 0x00016510
	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x6FA180", Offset = "0x6F9580", VA = "0x106FA180")]
	private void EIMEEDFJKPN()
	{
		bool flag = ObscuredPrefs.HasKey("FOG_EXP");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x6FE640", Offset = "0x6FDA40", VA = "0x106FE640")]
	public void INABMEJEPPD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002EA RID: 746 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x704400", Offset = "0x703800", VA = "0x10704400")]
	public void NNPOAGBHDKG(Color JEHJNPJOLCO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002EB RID: 747 RVA: 0x0001833C File Offset: 0x0001653C
	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x6FF6B0", Offset = "0x6FEAB0", VA = "0x106FF6B0")]
	private static bool KNKHGAADJAD(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002EC RID: 748 RVA: 0x000183E8 File Offset: 0x000165E8
	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject KHFAFCJBEOB(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00018414 File Offset: 0x00016614
	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x6FEFD0", Offset = "0x6FE3D0", VA = "0x106FEFD0")]
	private static bool KAPGEEIEHPG(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002EE RID: 750 RVA: 0x000184C0 File Offset: 0x000166C0
	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x6FA160", Offset = "0x6F9560", VA = "0x106FA160")]
	public void SetDefaultColor()
	{
	}

	// Token: 0x060002EF RID: 751 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x6F77B0", Offset = "0x6F6BB0", VA = "0x106F77B0")]
	public void FOLBBPKEAGF(Color JEHJNPJOLCO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x000184D0 File Offset: 0x000166D0
	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x7044A0", Offset = "0x7038A0", VA = "0x107044A0")]
	private static Vector2 OLDDMLMMFLH(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x000184F4 File Offset: 0x000166F4
	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x6FB1C0", Offset = "0x6FA5C0", VA = "0x106FB1C0")]
	private static Vector2 FACKGLGOAAA(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color JAKIFIOOLAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00018518 File Offset: 0x00016718
	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void IFPIHKEAFGM()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x6FEB80", Offset = "0x6FDF80", VA = "0x106FEB80")]
	public void JHJPGGFMDEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x6FEB80", Offset = "0x6FDF80", VA = "0x106FEB80")]
	public void MEBGBHOEJNG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color HOKMJEPGCGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00018530 File Offset: 0x00016730
	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x6FB6E0", Offset = "0x6FAAE0", VA = "0x106FB6E0")]
	private static bool FHAGOAKPOLC(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x000185DC File Offset: 0x000167DC
	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x6FEBB0", Offset = "0x6FDFB0", VA = "0x106FEBB0")]
	private static void JGJIOPPICKE(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[3];
		int length = array.Length;
		if (length == 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = GFAMIDABCND;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = ref DNLGDMGLKLC;
		if (length > 2)
		{
			array[2] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[3];
			int length2 = array2.Length;
			array2[0] = GFAMIDABCND;
			array2[1] = ref DNLGDMGLKLC;
			array2[2] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00018690 File Offset: 0x00016890
	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x703220", Offset = "0x702620", VA = "0x10703220")]
	private void NAPBLAEIFNC(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (060002F9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::NAPBLAEIFNC(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00018A14 File Offset: 0x00016C14
	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x6FE690", Offset = "0x6FDA90", VA = "0x106FE690")]
	private void JAPDLIDHBDG()
	{
		bool flag = ObscuredPrefs.HasKey("_Size");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002FB")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color IHPFNGEMGBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00018A40 File Offset: 0x00016C40
	[Token(Token = "0x60002FC")]
	[Address(RVA = "0x6F9F20", Offset = "0x6F9320", VA = "0x106F9F20")]
	private static bool DNPNHMPLMBJ(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x060002FD RID: 765 RVA: 0x00018AEC File Offset: 0x00016CEC
	[Token(Token = "0x60002FD")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void PLMPGOFEIKD()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x060002FE RID: 766 RVA: 0x00018B04 File Offset: 0x00016D04
	[Token(Token = "0x60002FE")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject IOLEPFELBGG(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color KHJJCNBAJGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00018B30 File Offset: 0x00016D30
	[Token(Token = "0x6000300")]
	[Address(RVA = "0x7027A0", Offset = "0x701BA0", VA = "0x107027A0")]
	public void MNPPIJBNFEK()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)151));
		ulong num4;
		num4 += num4;
		long num5 = (long)(num4 * (ulong)((uint)50));
		ulong num6;
		num6 += num6;
		long num7 = (long)(num6 * (ulong)((uint)67));
		int value = num;
		num7.m_value = (long)value;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00018B84 File Offset: 0x00016D84
	[Token(Token = "0x6000301")]
	[Address(RVA = "0x6F9930", Offset = "0x6F8D30", VA = "0x106F9930")]
	public void CBLACDHNJKM()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		ulong num3;
		num3 += num3;
		long num4 = (long)(num3 * (ulong)((uint)195));
		ulong num5;
		num5 += num5;
		long num6 = (long)(num5 * (ulong)((uint)95));
		int value = num;
		num6.m_value = (long)value;
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00018BCC File Offset: 0x00016DCC
	[Token(Token = "0x6000302")]
	[Address(RVA = "0x704140", Offset = "0x703540", VA = "0x10704140")]
	private static Vector2 NHLMDFMDBLK(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000303")]
	[Address(RVA = "0x6F9CC0", Offset = "0x6F90C0", VA = "0x106F9CC0")]
	public void DBPDDNLCCAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000304")]
	[Address(RVA = "0x6F77B0", Offset = "0x6F6BB0", VA = "0x106F77B0")]
	public void AEFBDDAEHII(Color JEHJNPJOLCO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00018BF0 File Offset: 0x00016DF0
	[Token(Token = "0x6000305")]
	[Address(RVA = "0x6F98C0", Offset = "0x6F8CC0", VA = "0x106F98C0")]
	private void CBKDPCNAPPG()
	{
		bool flag = ObscuredPrefs.HasKey("FOG_LINEAR");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00018C1C File Offset: 0x00016E1C
	[Token(Token = "0x6000306")]
	[Address(RVA = "0x6F77D0", Offset = "0x6F6BD0", VA = "0x106F77D0")]
	private void AFGFPJLGMNJ(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (06000306)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::AFGFPJLGMNJ(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00018FC4 File Offset: 0x000171C4
	[Token(Token = "0x6000307")]
	[Address(RVA = "0x703EE0", Offset = "0x7032E0", VA = "0x10703EE0")]
	private static bool NFPPCPNBEFA(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00019070 File Offset: 0x00017270
	[Token(Token = "0x6000308")]
	[Address(RVA = "0x703CB0", Offset = "0x7030B0", VA = "0x10703CB0")]
	private static void NFJBPOCHBLC(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[2];
		int length = array.Length;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = GFAMIDABCND;
		array[0] = ref DNLGDMGLKLC;
		if (length > 7)
		{
			array[7] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[6];
			array2[0] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000309 RID: 777 RVA: 0x000190F4 File Offset: 0x000172F4
	[Token(Token = "0x6000309")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject DFEBCAPDMFH(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00019120 File Offset: 0x00017320
	[Token(Token = "0x600030A")]
	[Address(RVA = "0x6FD230", Offset = "0x6FC630", VA = "0x106FD230")]
	private void HGBMIOPIBBG()
	{
		while (!ObscuredPrefs.HasKey("VictoryText"))
		{
		}
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0001913C File Offset: 0x0001733C
	[Token(Token = "0x600030B")]
	[Address(RVA = "0x6FE2E0", Offset = "0x6FD6E0", VA = "0x106FE2E0")]
	public void ILONBIPOGOP()
	{
		/*
An exception occurred when decompiling this method (0600030B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::ILONBIPOGOP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:int64(var_3_14, mul:uint64[exp:int64](ldloc:uint64(var_2), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](189)))); 	stloc:Random(var_0_18, sub:Random(ldloc:Random(var_0_05), ldloc:int64[exp:Random](var_3_14))); 	stloc:uint64(var_4, add:uint64(ldloc:uint64(var_4), ldloc:uint64(var_4))); 	stloc:int64(var_5_26, mul:uint64[exp:int64](ldloc:uint64(var_4), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](49)))); 	stloc:Random(var_0_2C, sub:Random(ldloc:Random(var_0_18), ldloc:int64[exp:Random](var_5_26))); 	stloc:Random(var_0_31, sub:Random(ldloc:Random(var_0_2C), ldloc:uint64[exp:Random](var_4))); 	stloc:Random(var_0_36, sub:Random(ldloc:Random(var_0_31), ldloc:uint64[exp:Random](var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030C")]
	[Address(RVA = "0x6FEB80", Offset = "0x6FDF80", VA = "0x106FEB80")]
	public void JFMFKOGNIAL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600030D RID: 781 RVA: 0x00019184 File Offset: 0x00017384
	[Token(Token = "0x600030D")]
	[Address(RVA = "0x7041C0", Offset = "0x7035C0", VA = "0x107041C0")]
	private static bool NNJDKLNCHAG(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00019230 File Offset: 0x00017430
	[Token(Token = "0x600030E")]
	[Address(RVA = "0x6FD130", Offset = "0x6FC530", VA = "0x106FD130")]
	private static Vector2 GNBNOOJLEMC(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00019254 File Offset: 0x00017454
	[Token(Token = "0x600030F")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject NCNEJKKGNOG(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x00019280 File Offset: 0x00017480
	[Token(Token = "0x6000310")]
	[Address(RVA = "0x6FF490", Offset = "0x6FE890", VA = "0x106FF490")]
	private static Vector2 KDJGOEAABBE(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x06000311 RID: 785 RVA: 0x000192A4 File Offset: 0x000174A4
	[Token(Token = "0x6000311")]
	[Address(RVA = "0x6FE700", Offset = "0x6FDB00", VA = "0x106FE700")]
	private static bool JBNNKJFDFPI(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00019350 File Offset: 0x00017550
	[Token(Token = "0x6000312")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void BLEAJABLDKE(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x00019364 File Offset: 0x00017564
	[Token(Token = "0x6000313")]
	[Address(RVA = "0x6F9CF0", Offset = "0x6F90F0", VA = "0x106F9CF0")]
	private static void DKGDPGIDHLO(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[7];
		int length = array.Length;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = GFAMIDABCND;
		array[0] = ref DNLGDMGLKLC;
		if (length > 6)
		{
			array[6] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[7];
			array2[1] = ref DNLGDMGLKLC;
			array2[0] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000314 RID: 788 RVA: 0x000193F0 File Offset: 0x000175F0
	[Token(Token = "0x6000314")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void NDCKKKFDBOH()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00019408 File Offset: 0x00017608
	[Token(Token = "0x6000315")]
	[Address(RVA = "0x704AD0", Offset = "0x703ED0", VA = "0x10704AD0")]
	private static Vector2 PLGGJIGBBFE(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0001942C File Offset: 0x0001762C
	[Token(Token = "0x6000316")]
	[Address(RVA = "0x6FF510", Offset = "0x6FE910", VA = "0x106FF510")]
	public void KGMNDAGDICN()
	{
		/*
An exception occurred when decompiling this method (06000316)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::KGMNDAGDICN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:int32(var_1_07, ldc.i4:int32(0)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:int64(var_3_11, mul:uint64[exp:int64](ldloc:uint64(var_2), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](25)))); 	stloc:Random(var_0_15, sub:Random(ldloc:Random(var_0_05), ldloc:int64[exp:Random](var_3_11))); 	stloc:uint64(var_4, add:uint64(ldloc:uint64(var_4), ldloc:uint64(var_4))); 	stloc:int64(var_5_23, mul:uint64[exp:int64](ldloc:uint64(var_4), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](77)))); 	stloc:Random(var_0_29, sub:Random(ldloc:Random(var_0_15), ldloc:int64[exp:Random](var_5_23))); 	stloc:uint64(var_6, add:uint64(ldloc:uint64(var_6), ldloc:uint64(var_6))); 	stloc:int64(var_7_37, mul:uint64[exp:int64](ldloc:uint64(var_6), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](87)))); 	stloc:Random(var_0_3D, sub:Random(ldloc:Random(var_0_29), ldloc:int64[exp:Random](var_7_37))); 	stloc:int32(var_8_3F, ldloc:int32(var_1_07)); 	stfld:int64(int64::m_value, ldloc:int64[exp:int64&](var_7_37), ldloc:int32[exp:int64](var_8_3F)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00019484 File Offset: 0x00017684
	[Token(Token = "0x6000317")]
	[Address(RVA = "0x6FE400", Offset = "0x6FD800", VA = "0x106FE400")]
	private static void IMPEGMPCHNM(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[3];
		int length = array.Length;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = ref DNLGDMGLKLC;
		if (length > 6)
		{
			array[6] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[6];
			int length2 = array2.Length;
			array2[1] = ref DNLGDMGLKLC;
			array2[3] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00019518 File Offset: 0x00017718
	[Token(Token = "0x6000318")]
	[Address(RVA = "0x701D10", Offset = "0x701110", VA = "0x10701D10")]
	public void MBMLHMKFMPN()
	{
		/*
An exception occurred when decompiling this method (06000318)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::MBMLHMKFMPN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:int32(var_1_07, ldc.i4:int32(0)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:int64(var_3_14, mul:uint64[exp:int64](ldloc:uint64(var_2), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](146)))); 	stloc:Random(var_0_18, sub:Random(ldloc:Random(var_0_05), ldloc:int64[exp:Random](var_3_14))); 	stloc:uint64(var_4, add:uint64(ldloc:uint64(var_4), ldloc:uint64(var_4))); 	stloc:int64(var_5_26, mul:uint64[exp:int64](ldloc:uint64(var_4), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](35)))); 	stloc:Random(var_0_2C, sub:Random(ldloc:Random(var_0_18), ldloc:int64[exp:Random](var_5_26))); 	stloc:uint64(var_6, add:uint64(ldloc:uint64(var_6), ldloc:uint64(var_6))); 	stloc:int64(var_7_3A, mul:uint64[exp:int64](ldloc:uint64(var_6), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](89)))); 	stloc:Random(var_0_40, sub:Random(ldloc:Random(var_0_2C), ldloc:int64[exp:Random](var_7_3A))); 	stloc:int32(var_8_42, ldloc:int32(var_1_07)); 	stfld:int64(int64::m_value, ldloc:int64[exp:int64&](var_7_3A), ldloc:int32[exp:int64](var_8_42)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00019574 File Offset: 0x00017774
	[Token(Token = "0x6000319")]
	[Address(RVA = "0x6FD510", Offset = "0x6FC910", VA = "0x106FD510")]
	private static bool HNFBDMOJEJP(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00019620 File Offset: 0x00017820
	[Token(Token = "0x600031A")]
	[Address(RVA = "0x6FAF00", Offset = "0x6FA300", VA = "0x106FAF00")]
	private void ELJOKHHFILI()
	{
		while (!ObscuredPrefs.HasKey("|1"))
		{
		}
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600031B")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color HOELOPHEILB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0001963C File Offset: 0x0001783C
	[Token(Token = "0x600031C")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void EMONKAOOCOE()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00019654 File Offset: 0x00017854
	[Token(Token = "0x600031D")]
	[Address(RVA = "0x701380", Offset = "0x700780", VA = "0x10701380")]
	private void LPAMDALFFEM(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (0600031D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::LPAMDALFFEM(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600031E RID: 798 RVA: 0x000199A0 File Offset: 0x00017BA0
	[Token(Token = "0x600031E")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void ANDHEAEGCAL()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x000199B8 File Offset: 0x00017BB8
	[Token(Token = "0x600031F")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void KEHKOAKPFMA()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000320 RID: 800 RVA: 0x000199D0 File Offset: 0x00017BD0
	[Token(Token = "0x6000320")]
	[Address(RVA = "0x701E40", Offset = "0x701240", VA = "0x10701E40")]
	private void MHJCMFBPFKM(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (06000320)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::MHJCMFBPFKM(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00019D54 File Offset: 0x00017F54
	[Token(Token = "0x6000321")]
	[Address(RVA = "0x6FF230", Offset = "0x6FE630", VA = "0x106FF230")]
	private static void KCGLKBFHCEK(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[3];
		int length = array.Length;
		if (length == 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = GFAMIDABCND;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = ref DNLGDMGLKLC;
		if (length > 4)
		{
			array[4] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[8];
			int length2 = array2.Length;
			array2[1] = GFAMIDABCND;
			array2[0] = ref DNLGDMGLKLC;
			array2[8] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00019E00 File Offset: 0x00018000
	[Token(Token = "0x6000322")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void LFJJOKPMHFN(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00019E14 File Offset: 0x00018014
	[Token(Token = "0x6000323")]
	[Address(RVA = "0x6FD010", Offset = "0x6FC410", VA = "0x106FD010")]
	public void GIPHAHNKADL()
	{
		/*
An exception occurred when decompiling this method (06000323)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::GIPHAHNKADL()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:int32(var_1_07, ldc.i4:int32(0)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:Random(var_0_0F, sub:Random(ldloc:Random(var_0_05), ldloc:uint64[exp:Random](var_2))); 	stloc:uint64(var_3, add:uint64(ldloc:uint64(var_3), ldloc:uint64(var_3))); 	stloc:int64(var_4_19, mul:uint64[exp:int64](ldloc:uint64(var_3), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](99)))); 	stloc:Random(var_0_1F, sub:Random(ldloc:Random(var_0_0F), ldloc:int64[exp:Random](var_4_19))); 	stloc:uint64(var_5, add:uint64(ldloc:uint64(var_5), ldloc:uint64(var_5))); 	stloc:int64(var_6_2D, mul:uint64[exp:int64](ldloc:uint64(var_5), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](21)))); 	stloc:Random(var_0_33, sub:Random(ldloc:Random(var_0_1F), ldloc:int64[exp:Random](var_6_2D))); 	stloc:int32(var_7_35, ldloc:int32(var_1_07)); 	stfld:int64(int64::m_value, ldloc:int64[exp:int64&](var_6_2D), ldloc:int32[exp:int64](var_7_35)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00019E60 File Offset: 0x00018060
	[Token(Token = "0x6000324")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject LJBACPGCIPL(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00019E8C File Offset: 0x0001808C
	[Token(Token = "0x6000325")]
	[Address(RVA = "0x6FFEE0", Offset = "0x6FF2E0", VA = "0x106FFEE0")]
	private void LFMHKGIJEKJ(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("Menu").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("PlayerData").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("Canvas/TriggerZoneText").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("|").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[7];
		Color red = Color.red;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		Color[] array2 = new Color[6];
		int num = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num;
		int num2 = 0;
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[4] = num2;
		int num3 = 0;
		if (array2.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		array2[32] = num3;
		if (hueColors.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex;
		IDictionary data = ex._data;
		array2[20] = data;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(1, 2);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 0)
		{
		}
		Color color = hueColors2[0];
		throw new NullReferenceException();
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0001A090 File Offset: 0x00018290
	[Token(Token = "0x6000326")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject ONNKPLBDPFG(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0001A0BC File Offset: 0x000182BC
	[Token(Token = "0x6000327")]
	[Address(RVA = "0x6F8840", Offset = "0x6F7C40", VA = "0x106F8840")]
	private void BGGKHOIFLKG()
	{
		while (!ObscuredPrefs.HasKey("_AO_Target_TexelSize"))
		{
		}
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color LDHCDAKAONL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000329 RID: 809 RVA: 0x0001A0D8 File Offset: 0x000182D8
	[Token(Token = "0x6000329")]
	[Address(RVA = "0x703B80", Offset = "0x702F80", VA = "0x10703B80")]
	public void NEIOEMBJDGE()
	{
		/*
An exception occurred when decompiling this method (06000329)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::NEIOEMBJDGE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:int32(var_1_07, ldc.i4:int32(0)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:int64(var_3_11, mul:uint64[exp:int64](ldloc:uint64(var_2), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](19)))); 	stloc:Random(var_0_15, sub:Random(ldloc:Random(var_0_05), ldloc:int64[exp:Random](var_3_11))); 	stloc:uint64(var_4, add:uint64(ldloc:uint64(var_4), ldloc:uint64(var_4))); 	stloc:int64(var_5_26, mul:uint64[exp:int64](ldloc:uint64(var_4), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](165)))); 	stloc:Random(var_0_2C, sub:Random(ldloc:Random(var_0_15), ldloc:int64[exp:Random](var_5_26))); 	stloc:uint64(var_6, add:uint64(ldloc:uint64(var_6), ldloc:uint64(var_6))); 	stloc:Random(var_0_38, sub:Random(ldloc:Random(var_0_2C), ldloc:uint64[exp:Random](var_6))); 	stloc:int32(var_7_3A, ldloc:int32(var_1_07)); 	stfld:uint64(uint64::m_value, ldloc:uint64[exp:uint64&](var_6), ldloc:int32[exp:uint64](var_7_3A)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600032A RID: 810 RVA: 0x0001A12C File Offset: 0x0001832C
	[Token(Token = "0x600032A")]
	[Address(RVA = "0x6F8150", Offset = "0x6F7550", VA = "0x106F8150")]
	private void AKMHCGKLADD(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("BEAUTIFY_FRAME").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("CameraRoot/CameraControls").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("Beautify/BeautifyMobile").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("Mechanics found on relay!").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[8];
		Color red = Color.red;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		Color[] array2 = new Color[4];
		int num = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num;
		int num2 = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num2;
		int num3 = 0;
		if (array2.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		array2[24] = num3;
		if (hueColors.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex;
		IDictionary data = ex._data;
		array2[16] = data;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(1, 1);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 1)
		{
		}
		Color color = hueColors2[4];
		throw new NullReferenceException();
	}

	// Token: 0x0600032B RID: 811 RVA: 0x0001A330 File Offset: 0x00018530
	[Token(Token = "0x600032B")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject JDNPGIAIDDO(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0001A35C File Offset: 0x0001855C
	[Token(Token = "0x600032C")]
	[Address(RVA = "0x704420", Offset = "0x703820", VA = "0x10704420")]
	private void OCGGKAMDFFM()
	{
		while (!ObscuredPrefs.HasKey("ForwardSpeed"))
		{
		}
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0001A378 File Offset: 0x00018578
	[Token(Token = "0x600032D")]
	[Address(RVA = "0x6F85F0", Offset = "0x6F79F0", VA = "0x106F85F0")]
	private static void BBHPHJKDADF(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[5];
		int length = array.Length;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = GFAMIDABCND;
		array[0] = ref DNLGDMGLKLC;
		if (length > 7)
		{
			array[7] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[5];
			int length2 = array2.Length;
			array2[1] = GFAMIDABCND;
			array2[0] = ref DNLGDMGLKLC;
			array2[2] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600032E RID: 814 RVA: 0x0001A41C File Offset: 0x0001861C
	[Token(Token = "0x600032E")]
	[Address(RVA = "0x6FC9B0", Offset = "0x6FBDB0", VA = "0x106FC9B0")]
	private static void GECEGFJBEPL(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[0];
		int length = array.Length;
		if (length == 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = GFAMIDABCND;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = ref DNLGDMGLKLC;
		if (length > 8)
		{
			array[8] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[6];
			int length2 = array2.Length;
			array2[0] = GFAMIDABCND;
			array2[1] = ref DNLGDMGLKLC;
			array2[7] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600032F")]
	[Address(RVA = "0x6F8560", Offset = "0x6F7960", VA = "0x106F8560")]
	public void AOPDGKFOGKE(Color JEHJNPJOLCO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0001A4D0 File Offset: 0x000186D0
	[Token(Token = "0x6000330")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void IMJJKPGDCHO(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x0001A4E4 File Offset: 0x000186E4
	[Token(Token = "0x6000331")]
	[Address(RVA = "0x6FFB30", Offset = "0x6FEF30", VA = "0x106FFB30")]
	public void LDPJJCIGNNM()
	{
		System.Random random = new System.Random();
		int num = 0;
		ulong num2;
		num2 += num2;
		long num3 = (long)(num2 * (ulong)((uint)95));
		ulong num4;
		num4 += num4;
		long num5 = (long)(num4 * (ulong)((uint)114));
		ulong num6;
		num6 += num6;
		long num7 = (long)(num6 * (ulong)((uint)67));
		int value = num;
		num7.m_value = (long)value;
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0001A534 File Offset: 0x00018734
	[Token(Token = "0x6000332")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject FJJDHCDKDPB(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0001A560 File Offset: 0x00018760
	[Token(Token = "0x6000333")]
	[Address(RVA = "0x7002C0", Offset = "0x6FF6C0", VA = "0x107002C0")]
	private void LFOCJANJNMN(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (06000333)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::LFOCJANJNMN(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0001A8F0 File Offset: 0x00018AF0
	[Token(Token = "0x6000334")]
	[Address(RVA = "0x6FD4F0", Offset = "0x6FC8F0", VA = "0x106FD4F0")]
	public void JKIDIPNNFKL()
	{
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0001A900 File Offset: 0x00018B00
	[Token(Token = "0x6000335")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject LICHLHMGCKI(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0001A92C File Offset: 0x00018B2C
	[Token(Token = "0x6000336")]
	[Address(RVA = "0x6FF210", Offset = "0x6FE610", VA = "0x106FF210")]
	public void KCBOENDIIKK(Color JEHJNPJOLCO)
	{
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0001A93C File Offset: 0x00018B3C
	[Token(Token = "0x6000337")]
	[Address(RVA = "0x6FEF50", Offset = "0x6FE350", VA = "0x106FEF50")]
	private void JMAIHCJFBJI()
	{
		while (!ObscuredPrefs.HasKey("Enemy"))
		{
		}
	}

	// Token: 0x06000338 RID: 824 RVA: 0x0001A958 File Offset: 0x00018B58
	[Token(Token = "0x6000338")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void OIJALBOIPIP()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000339 RID: 825 RVA: 0x0001A970 File Offset: 0x00018B70
	[Token(Token = "0x6000339")]
	[Address(RVA = "0x6FD1B0", Offset = "0x6FC5B0", VA = "0x106FD1B0")]
	private static Vector2 GPPALJALANL(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0001A994 File Offset: 0x00018B94
	[Token(Token = "0x600033A")]
	[Address(RVA = "0x6FBFC0", Offset = "0x6FB3C0", VA = "0x106FBFC0")]
	private void FNOIMIIFNGG(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (0600033A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::FNOIMIIFNGG(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600033B")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color HECAPKDDDAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0001AD50 File Offset: 0x00018F50
	[Token(Token = "0x600033C")]
	[Address(RVA = "0x6FE940", Offset = "0x6FDD40", VA = "0x106FE940")]
	private static bool JEJFBJNDCAB(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0001ADFC File Offset: 0x00018FFC
	[Token(Token = "0x600033D")]
	[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
	public void AFBLNHIJMNA(Action<Color> DDCIFCNEOJH)
	{
		this.IFOMICNMLMD = DDCIFCNEOJH;
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0001AE10 File Offset: 0x00019010
	[Token(Token = "0x600033E")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void DHFAMOBNPCA()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x0600033F RID: 831 RVA: 0x0001AE28 File Offset: 0x00019028
	[Token(Token = "0x600033F")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void MAGPKFFAJBH()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000340")]
	[Address(RVA = "0x704120", Offset = "0x703520", VA = "0x10704120")]
	public void NHKDLGPBIDC(Color JEHJNPJOLCO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0001AE40 File Offset: 0x00019040
	[Token(Token = "0x6000341")]
	[Address(RVA = "0x6FBD00", Offset = "0x6FB100", VA = "0x106FBD00")]
	private static bool FJFHJOOOMJO(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0001AEEC File Offset: 0x000190EC
	[Token(Token = "0x6000342")]
	[Address(RVA = "0x6FD750", Offset = "0x6FCB50", VA = "0x106FD750")]
	private static bool IBGBADAPFBL(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0001AF98 File Offset: 0x00019198
	[Token(Token = "0x6000343")]
	[Address(RVA = "0x705680", Offset = "0x704A80", VA = "0x10705680")]
	public CUIColorPicker()
	{
		Color red = Color.red;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0001AFAC File Offset: 0x000191AC
	[Token(Token = "0x6000344")]
	[Address(RVA = "0x700E60", Offset = "0x700260", VA = "0x10700E60")]
	private void LLFHGPMECPE()
	{
		bool flag = ObscuredPrefs.HasKey("_BeautifyDepthBias");
		if (!flag)
		{
			Color value = this.defaultColor;
			flag.m_value = (value != null);
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0001AFE8 File Offset: 0x000191E8
	[Token(Token = "0x6000346")]
	[Address(RVA = "0x700C20", Offset = "0x700020", VA = "0x10700C20")]
	private static void LIPMGBNNKFD(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[1];
		int length = array.Length;
		if (length == 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = ref DNLGDMGLKLC;
		if (length > 4)
		{
			array[4] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[1];
			int length2 = array2.Length;
			array2[0] = ref DNLGDMGLKLC;
			array2[2] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0001B07C File Offset: 0x0001927C
	[Token(Token = "0x6000347")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void FNNCGPNNHKF()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0001B094 File Offset: 0x00019294
	[Token(Token = "0x6000348")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject FNDDMHOCOBA(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color MBMJODHEOOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0001B0C0 File Offset: 0x000192C0
	[Token(Token = "0x600034A")]
	[Address(RVA = "0x6F88C0", Offset = "0x6F7CC0", VA = "0x106F88C0")]
	private static bool BHEDPGBNGAB(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0001B16C File Offset: 0x0001936C
	[Token(Token = "0x600034B")]
	[Address(RVA = "0x6FB240", Offset = "0x6FA640", VA = "0x106FB240")]
	private static void FEDIGLLFFGN(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[5];
		if (array.Length > 1)
		{
			array[1] = ref DNLGDMGLKLC;
			array[0] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[8];
			array2[1] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0001B1DC File Offset: 0x000193DC
	[Token(Token = "0x600034C")]
	[Address(RVA = "0x6F8B00", Offset = "0x6F7F00", VA = "0x106F8B00")]
	private void BMHAJANHCIE(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (0600034C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::BMHAJANHCIE(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color EGLFELJEFJA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0001B54C File Offset: 0x0001974C
	[Token(Token = "0x600034E")]
	[Address(RVA = "0x6FE670", Offset = "0x6FDA70", VA = "0x106FE670")]
	public void IOMHPDGLKBM()
	{
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0001B55C File Offset: 0x0001975C
	[Token(Token = "0x600034F")]
	[Address(RVA = "0x701C90", Offset = "0x701090", VA = "0x10701C90")]
	private static Vector2 MBALNMAHAMH(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0001B580 File Offset: 0x00019780
	[Token(Token = "0x6000350")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void JCAMMPIBNJE()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0001B598 File Offset: 0x00019798
	[Token(Token = "0x6000351")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void BFCLGMNDIOE()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0001B5B0 File Offset: 0x000197B0
	[Token(Token = "0x6000352")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void HPPCOBHICCM()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0001B5C8 File Offset: 0x000197C8
	[Token(Token = "0x6000353")]
	[Address(RVA = "0x6F8530", Offset = "0x6F7930", VA = "0x106F8530")]
	private void KANMFIEOAKI()
	{
		while (this.LBLKINIKHGE == 0)
		{
		}
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color MLHHAPCKHMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0001B5E0 File Offset: 0x000197E0
	[Token(Token = "0x6000355")]
	[Address(RVA = "0x6FCC20", Offset = "0x6FC020", VA = "0x106FCC20")]
	private void GHGAPLJMMPM(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("_Unlit").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("_TimeX").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("_BlendDst").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("_FoamSpeed").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("AO 3 - ApplyPostEffect").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[4];
		Color red = Color.red;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		Color[] array2 = new Color[1];
		int num = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num;
		int num2 = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num2;
		int num3 = 0;
		int length = array2.Length;
		int num4 = num3;
		if (length == 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num4;
		if (hueColors.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex;
		IDictionary data = ex._data;
		if (length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		array2[32] = data;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(1, 1);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 0)
		{
		}
		Color color = hueColors2[0];
		throw new NullReferenceException();
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0001B7F8 File Offset: 0x000199F8
	[Token(Token = "0x6000356")]
	[Address(RVA = "0x6F9430", Offset = "0x6F8830", VA = "0x106F9430")]
	private static Vector2 BOGENKKCEIO(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0001B81C File Offset: 0x00019A1C
	[Token(Token = "0x6000357")]
	[Address(RVA = "0x700EE0", Offset = "0x7002E0", VA = "0x10700EE0")]
	private static bool LLHHPJODGIM(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0001B8C8 File Offset: 0x00019AC8
	[Token(Token = "0x6000358")]
	[Address(RVA = "0x6F9A80", Offset = "0x6F8E80", VA = "0x106F9A80")]
	private static bool DBDMOLHKNHB(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0001B974 File Offset: 0x00019B74
	[Token(Token = "0x6000359")]
	[Address(RVA = "0x6FF8F0", Offset = "0x6FECF0", VA = "0x106FF8F0")]
	private static bool LCJCMKKGIPO(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0001BA20 File Offset: 0x00019C20
	[Token(Token = "0x600035A")]
	[Address(RVA = "0x6FBF40", Offset = "0x6FB340", VA = "0x106FBF40")]
	private static Vector2 FLIODAENOGP(GameObject MNBDNDLBMHJ)
	{
		while (MNBDNDLBMHJ.transform == 0)
		{
		}
		Rect rect;
		return rect.size;
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0001BA44 File Offset: 0x00019C44
	[Token(Token = "0x600035B")]
	[Address(RVA = "0x7049A0", Offset = "0x703DA0", VA = "0x107049A0")]
	public void PIEKDEHAIEL()
	{
		/*
An exception occurred when decompiling this method (0600035B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::PIEKDEHAIEL()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Random(var_0_05, newobj:Random(Random::.ctor)); 	stloc:int32(var_1_07, ldc.i4:int32(0)); 	stloc:uint64(var_2, add:uint64(ldloc:uint64(var_2), ldloc:uint64(var_2))); 	stloc:int64(var_3_14, mul:uint64[exp:int64](ldloc:uint64(var_2), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](166)))); 	stloc:Random(var_0_18, sub:Random(ldloc:Random(var_0_05), ldloc:int64[exp:Random](var_3_14))); 	stloc:uint64(var_4, add:uint64(ldloc:uint64(var_4), ldloc:uint64(var_4))); 	stloc:int64(var_5_29, mul:uint64[exp:int64](ldloc:uint64(var_4), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](198)))); 	stloc:Random(var_0_2F, sub:Random(ldloc:Random(var_0_18), ldloc:int64[exp:Random](var_5_29))); 	stloc:uint64(var_6, add:uint64(ldloc:uint64(var_6), ldloc:uint64(var_6))); 	stloc:int64(var_7_3D, mul:uint64[exp:int64](ldloc:uint64(var_6), conv.u4:uint32[exp:uint64](ldc.i4:int32[exp:uint32](91)))); 	stloc:Random(var_0_43, sub:Random(ldloc:Random(var_0_2F), ldloc:int64[exp:Random](var_7_3D))); 	stloc:int32(var_8_45, ldloc:int32(var_1_07)); 	stfld:int64(int64::m_value, ldloc:int64[exp:int64&](var_7_3D), ldloc:int32[exp:int64](var_8_45)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0001BAA0 File Offset: 0x00019CA0
	[Token(Token = "0x600035C")]
	[Address(RVA = "0x6FB920", Offset = "0x6FAD20", VA = "0x106FB920")]
	private void FHBNEGMIJOB(Color OFAFGPIFMPI)
	{
		GameObject gameObject = base.transform.Find("Player").gameObject;
		GameObject satvalGO = gameObject;
		GameObject gameObject2 = base.transform.Find("Client disconnected!").gameObject;
		GameObject satvalKnob = gameObject2;
		GameObject gameObject3 = base.transform.Find("Jump").gameObject;
		GameObject hueGO = gameObject3;
		GameObject gameObject4 = base.transform.Find("_MACRO_WAVES_ON").gameObject;
		GameObject hueKnob = gameObject4;
		GameObject gameObject5 = base.transform.Find("FactoryTempTexture").gameObject;
		GameObject result = gameObject5;
		Color[] array = new Color[7];
		Color red = Color.red;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color yellow = Color.yellow;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		Color green = Color.green;
		if (array.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		Color cyan = Color.cyan;
		if (array.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		Color blue = Color.blue;
		if (array.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		Color magenta = Color.magenta;
		if (array.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		Color[] hueColors = array;
		Color[] array2 = new Color[6];
		int num = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num;
		int num2 = 0;
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = num2;
		int num3 = 0;
		if (array2.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		array2[12] = num3;
		if (hueColors.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		IndexOutOfRangeException ex;
		IDictionary data = ex._data;
		array2[12] = data;
		Color[] satvalColors = array2;
		Texture2D texture2D = new Texture2D(0, 2);
		Color[] hueColors2 = hueColors;
		while (hueColors2.Length <= 1)
		{
		}
		Color color = hueColors2[4];
		throw new NullReferenceException();
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0001BCA4 File Offset: 0x00019EA4
	[Token(Token = "0x600035D")]
	[Address(RVA = "0x6FFC80", Offset = "0x6FF080", VA = "0x106FFC80")]
	private static void LEADFAEMOLD(Color GFAMIDABCND, out float DNLGDMGLKLC, out float LGJLFEAACNE, out float IGBJAPAEELL)
	{
		float[] array = new float[7];
		int length = array.Length;
		if (length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = GFAMIDABCND;
		array[0] = ref DNLGDMGLKLC;
		if (length > 5)
		{
			array[5] = ref LGJLFEAACNE;
			float num = Mathf.Min(array);
			float[] array2 = new float[7];
			int length2 = array2.Length;
			array2[0] = GFAMIDABCND;
			array2[1] = ref DNLGDMGLKLC;
			array2[2] = ref LGJLFEAACNE;
			float num2 = Mathf.Max(array2);
			float num3 = Mathf.Repeat(0f, 0f);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
	public Color ANFHFNIFPFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0001BD4C File Offset: 0x00019F4C
	[Token(Token = "0x600035F")]
	[Address(RVA = "0x6FD990", Offset = "0x6FCD90", VA = "0x106FD990")]
	private void IKDJDJIPPPM(Color OFAFGPIFMPI)
	{
		/*
An exception occurred when decompiling this method (0600035F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CUIColorPicker::IKDJDJIPPPM(UnityEngine.Color)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0001C0CC File Offset: 0x0001A2CC
	[Token(Token = "0x6000360")]
	[Address(RVA = "0x701120", Offset = "0x700520", VA = "0x10701120")]
	private static bool LMJLJEDEHNG(GameObject MNBDNDLBMHJ, out Vector2 GPDGFABOBAI)
	{
		Transform transform;
		int num;
		do
		{
			transform = MNBDNDLBMHJ.transform;
			num = 0;
		}
		while (transform != 0 && transform == 0);
		Vector2 mousePosition = Input.mousePosition;
		Vector3 vector;
		float z = vector.z;
		Vector3 vector2;
		float z2 = vector2.z;
		Rect rect;
		Vector2 position = rect.position;
		Rect rect2;
		Vector2 max = rect2.max;
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect3;
		Vector2 position2 = rect3.position;
		Rect rect4;
		Vector2 max2 = rect4.max;
		float num3 = Mathf.Clamp(0f, 0f, (float)num);
		Rect rect5;
		rect5.m_Width = z2;
		Vector2 vector3;
		vector3.y = (float)num;
		return rect5.Contains(vector3);
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0001C178 File Offset: 0x0001A378
	[Token(Token = "0x6000361")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject NJNMFMAIBGO(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0001C1A4 File Offset: 0x0001A3A4
	[Token(Token = "0x6000362")]
	[Address(RVA = "0x6FD4F0", Offset = "0x6FC8F0", VA = "0x106FD4F0")]
	public void HMKGOJKLDNI()
	{
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0001C1B4 File Offset: 0x0001A3B4
	[Token(Token = "0x6000363")]
	[Address(RVA = "0x701360", Offset = "0x700760", VA = "0x10701360")]
	public void LNNKDJOFHHC(Color JEHJNPJOLCO)
	{
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0001C1C4 File Offset: 0x0001A3C4
	[Token(Token = "0x6000364")]
	[Address(RVA = "0x6F9880", Offset = "0x6F8C80", VA = "0x106F9880")]
	private GameObject POOLJIONLNE(string CKBKEEKGMIG)
	{
		Transform transform2;
		for (;;)
		{
			Transform transform = base.transform;
			if (transform != 0)
			{
				transform2 = transform.Find(CKBKEEKGMIG);
				if (transform2 != 0)
				{
					break;
				}
			}
		}
		return transform2.gameObject;
	}

	// Token: 0x040000E6 RID: 230
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000E6")]
	private Color AHEBNCKEHPG;

	// Token: 0x040000E7 RID: 231
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000E7")]
	private Action<Color> IFOMICNMLMD;

	// Token: 0x040000E8 RID: 232
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000E8")]
	private Action LBLKINIKHGE;

	// Token: 0x040000E9 RID: 233
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000E9")]
	public Color defaultColor;

	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	[CompilerGenerated]
	private sealed class HGPCMJBKMFB
	{
		// Token: 0x06000365 RID: 869 RVA: 0x0001C1F0 File Offset: 0x0001A3F0
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public HGPCMJBKMFB()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0001C204 File Offset: 0x0001A404
		[Token(Token = "0x6000366")]
		[Address(RVA = "0xCBE500", Offset = "0xCBD900", VA = "0x10CBE500")]
		internal void LHKGNDIPJOD()
		{
			int num = 0;
			int num2 = 0;
			Color[] array = this.satvalColors;
			Texture2D texture2D = this.satvalTex;
			num += num2;
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001C254 File Offset: 0x0001A454
		[Token(Token = "0x6000367")]
		[Address(RVA = "0xCBE590", Offset = "0xCBD990", VA = "0x10CBE590")]
		internal void MJPHDBHPGDH()
		{
			float hue = this.Hue;
			Color[] array = this.hueColors;
			int num2;
			int num = num2 + 1;
			int num3 = num2 + 1;
			float hue2 = this.Hue;
			num2 += num2;
			float value;
			num3.m_value = (int)value;
			Color value2;
			num3.m_value = value2;
			if (this.satvalColors.Length > 3)
			{
				this.resetSatValTexture();
				return;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0001C2CC File Offset: 0x0001A4CC
		[Token(Token = "0x6000368")]
		[Address(RVA = "0xCBE200", Offset = "0xCBD600", VA = "0x10CBE200")]
		internal void LALLNCMIMFN()
		{
			float value = this.Value;
			float saturation = this.Saturation;
			Color[] array = this.satvalColors;
			Color color = array[0];
			Color color2 = 0f * array;
			Color r = this.satvalColors[4];
			color2.r = r;
			Color r2 = this.satvalColors[8];
			Color color3;
			color3.r = r2;
			Color r3 = this.satvalColors[12];
			Color color4;
			color4.r = r3;
			Image component = this.result.GetComponent<Image>();
			Color ahebnckehpg = this.<>4__this.AHEBNCKEHPG;
			bool flag;
			if (flag)
			{
				CUIColorPicker cuicolorPicker = this.<>4__this;
				if (cuicolorPicker.IFOMICNMLMD != 0)
				{
					CUIColorPicker cuicolorPicker2 = this.<>4__this;
				}
				cuicolorPicker.AHEBNCKEHPG = ahebnckehpg;
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0001C3B4 File Offset: 0x0001A5B4
		[Token(Token = "0x6000369")]
		[Address(RVA = "0xCBDE70", Offset = "0xCBD270", VA = "0x10CBDE70")]
		internal void ALMCHFPIEOD()
		{
			if (Input.GetMouseButtonDown(0))
			{
				bool flag;
				if (flag)
				{
					return;
				}
				bool flag2;
				if (flag2)
				{
					CUIColorPicker cuicolorPicker = this.<>4__this;
					Action lblkinikhge = this.dragSV;
					cuicolorPicker.LBLKINIKHGE = lblkinikhge;
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0001C3F0 File Offset: 0x0001A5F0
		[Token(Token = "0x600036A")]
		[Address(RVA = "0xCBDF30", Offset = "0xCBD330", VA = "0x10CBDF30")]
		internal void BOGJIJCAFJA()
		{
			int hue = 0;
			Action action = this.applyHue;
			this.Hue = (float)hue;
			action();
			this.applySaturationValue();
			Transform transform = this.hueKnob.transform;
			GameObject gameObject = this.hueKnob;
			Vector3 localPosition = gameObject.transform.localPosition;
			Vector3 vector;
			float z = vector.z;
			gameObject.m_CachedPtr = (IntPtr)z;
			if (Input.GetMouseButtonUp(0))
			{
				CUIColorPicker cuicolorPicker = this.<>4__this;
				Action lblkinikhge = this.idle;
				cuicolorPicker.LBLKINIKHGE = lblkinikhge;
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0001C480 File Offset: 0x0001A680
		[Token(Token = "0x600036B")]
		[Address(RVA = "0xCBE0C0", Offset = "0xCBD4C0", VA = "0x10CBE0C0")]
		internal void HDBOLIEHPAA()
		{
			int num = 0;
			Action action = this.applySaturationValue;
			this.Saturation = (float)num;
			this.Value = (float)num;
			action();
			Transform transform = this.satvalKnob.transform;
			if (Input.GetMouseButtonUp(0))
			{
				CUIColorPicker cuicolorPicker = this.<>4__this;
				Action lblkinikhge = this.idle;
				cuicolorPicker.LBLKINIKHGE = lblkinikhge;
			}
		}

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EA")]
		public Texture2D satvalTex;

		// Token: 0x040000EB RID: 235
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000EB")]
		public Color[] satvalColors;

		// Token: 0x040000EC RID: 236
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000EC")]
		public float Hue;

		// Token: 0x040000ED RID: 237
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000ED")]
		public Color[] hueColors;

		// Token: 0x040000EE RID: 238
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000EE")]
		public Action resetSatValTexture;

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000EF")]
		public float Saturation;

		// Token: 0x040000F0 RID: 240
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F0")]
		public float Value;

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000F1")]
		public GameObject result;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000F2")]
		public CUIColorPicker <>4__this;

		// Token: 0x040000F3 RID: 243
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000F3")]
		public GameObject hueGO;

		// Token: 0x040000F4 RID: 244
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000F4")]
		public Action dragH;

		// Token: 0x040000F5 RID: 245
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000F5")]
		public GameObject satvalGO;

		// Token: 0x040000F6 RID: 246
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000F6")]
		public Action dragSV;

		// Token: 0x040000F7 RID: 247
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000F7")]
		public Vector2 hueSz;

		// Token: 0x040000F8 RID: 248
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000F8")]
		public Action applyHue;

		// Token: 0x040000F9 RID: 249
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000F9")]
		public Action applySaturationValue;

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000FA")]
		public GameObject hueKnob;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000FB")]
		public Action idle;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000FC")]
		public Vector2 satvalSz;

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000FD")]
		public GameObject satvalKnob;
	}
}
