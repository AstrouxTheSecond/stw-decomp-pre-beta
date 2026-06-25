using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CMF
{
	// Token: 0x02000139 RID: 313
	[Token(Token = "0x2000139")]
	public class DemoMenu : MonoBehaviour
	{
		// Token: 0x060036E4 RID: 14052 RVA: 0x001342D8 File Offset: 0x001324D8
		[Token(Token = "0x60036E4")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void NLMKOLMMOOL()
		{
			Application.Quit();
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x001342EC File Offset: 0x001324EC
		[Token(Token = "0x60036E5")]
		[Address(RVA = "0xE23E10", Offset = "0xE23210", VA = "0x10E23E10")]
		public void SetShadowsEnabled(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x00134330 File Offset: 0x00132530
		[Token(Token = "0x60036E6")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void KLMFNNFLIPC(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x00134348 File Offset: 0x00132548
		[Token(Token = "0x60036E7")]
		[Address(RVA = "0xE214F0", Offset = "0xE208F0", VA = "0x10E214F0")]
		public void KIJGENDGKJG(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)1L);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x00134378 File Offset: 0x00132578
		[Token(Token = "0x60036E8")]
		[Address(RVA = "0xE21410", Offset = "0xE20810", VA = "0x10E21410")]
		public void JILCCHJMCLB(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.JGICCBBJPOH();
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x00134394 File Offset: 0x00132594
		[Token(Token = "0x60036E9")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void DBBICMMJACD(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x001343AC File Offset: 0x001325AC
		[Token(Token = "0x60036EA")]
		[Address(RVA = "0xE213A0", Offset = "0xE207A0", VA = "0x10E213A0")]
		public void JGICCBBJPOH()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x001343C8 File Offset: 0x001325C8
		[Token(Token = "0x60036EB")]
		[Address(RVA = "0xE1EF20", Offset = "0xE1E320", VA = "0x10E1EF20")]
		public void BJENLIPPBHP(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			if (AMAOJBIELOL)
			{
			}
			sceneLight.shadows = (LightShadows)((ulong)1L);
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x00134404 File Offset: 0x00132604
		[Token(Token = "0x60036EC")]
		[Address(RVA = "0xE1EE00", Offset = "0xE1E200", VA = "0x10E1EE00")]
		public void BALMIKGBHME()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x00134420 File Offset: 0x00132620
		[Token(Token = "0x60036ED")]
		[Address(RVA = "0xE21530", Offset = "0xE20930", VA = "0x10E21530")]
		private void KKFJHGNBCOC()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)2L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x001344BC File Offset: 0x001326BC
		[Token(Token = "0x60036EE")]
		[Address(RVA = "0xE1FE30", Offset = "0xE1F230", VA = "0x10E1FE30")]
		private void FKKAMAJHLNG()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)49L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = !activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036EF")]
		[Address(RVA = "0xE1EAE0", Offset = "0xE1DEE0", VA = "0x10E1EAE0")]
		private void AAGBMECLONA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036F0")]
		[Address(RVA = "0xE22EC0", Offset = "0xE222C0", VA = "0x10E22EC0")]
		private void OIPHOPNNHEB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x00134558 File Offset: 0x00132758
		[Token(Token = "0x60036F1")]
		[Address(RVA = "0xE1EE70", Offset = "0xE1E270", VA = "0x10E1EE70")]
		public void HIFPFPHDGBC(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036F2")]
		[Address(RVA = "0xE216B0", Offset = "0xE20AB0", VA = "0x10E216B0")]
		private void KKLPECEBEJC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x00134580 File Offset: 0x00132780
		[Token(Token = "0x60036F3")]
		[Address(RVA = "0xE23C00", Offset = "0xE23000", VA = "0x10E23C00")]
		public void PKMJCFJJCKH(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			if (AMAOJBIELOL)
			{
			}
			sceneLight.shadows = (LightShadows)((ulong)1L);
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x001345BC File Offset: 0x001327BC
		[Token(Token = "0x60036F4")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void NBHJHNOGAOA(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x001345D4 File Offset: 0x001327D4
		[Token(Token = "0x60036F5")]
		[Address(RVA = "0xE231A0", Offset = "0xE225A0", VA = "0x10E231A0")]
		public void ONJFNEAPDBN()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x001345F0 File Offset: 0x001327F0
		[Token(Token = "0x60036F6")]
		[Address(RVA = "0xE1EFB0", Offset = "0xE1E3B0", VA = "0x10E1EFB0")]
		public void BNFCKOBPFAK()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x0013460C File Offset: 0x0013280C
		[Token(Token = "0x60036F7")]
		[Address(RVA = "0xE223E0", Offset = "0xE217E0", VA = "0x10E223E0")]
		public void NGHHPJJNOPJ(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.PCFJFHMNODD();
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x00134628 File Offset: 0x00132828
		[Token(Token = "0x60036F8")]
		[Address(RVA = "0xE21470", Offset = "0xE20870", VA = "0x10E21470")]
		public void JKAAMBEKGDD(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x0013466C File Offset: 0x0013286C
		[Token(Token = "0x60036F9")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void SetFrameRateEnabled(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x00134684 File Offset: 0x00132884
		[Token(Token = "0x60036FA")]
		[Address(RVA = "0xE23DA0", Offset = "0xE231A0", VA = "0x10E23DA0")]
		public void RestartScene()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036FB")]
		[Address(RVA = "0xE224A0", Offset = "0xE218A0", VA = "0x10E224A0")]
		private void NMADBMJINMN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x001346A0 File Offset: 0x001328A0
		[Token(Token = "0x60036FC")]
		[Address(RVA = "0xE205D0", Offset = "0xE1F9D0", VA = "0x10E205D0")]
		public void HNHOMHCOGNL()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036FD")]
		[Address(RVA = "0xE23EA0", Offset = "0xE232A0", VA = "0x10E23EA0")]
		private void Start()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x001346BC File Offset: 0x001328BC
		[Token(Token = "0x60036FE")]
		[Address(RVA = "0xE23270", Offset = "0xE22670", VA = "0x10E23270")]
		private void PBLMFHGCHKE()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool active = activeSelf;
				gameObject.SetActive(active);
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-119L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag = !activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60036FF")]
		[Address(RVA = "0xE22780", Offset = "0xE21B80", VA = "0x10E22780")]
		private void NOELEADLHPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x00134754 File Offset: 0x00132954
		[Token(Token = "0x6003700")]
		[Address(RVA = "0xE1F8E0", Offset = "0xE1ECE0", VA = "0x10E1F8E0")]
		public void EGOIHFNGDJH()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x00134770 File Offset: 0x00132970
		[Token(Token = "0x6003701")]
		[Address(RVA = "0xE1EE70", Offset = "0xE1E270", VA = "0x10E1EE70")]
		public void CEBAOMPONFG(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x00134798 File Offset: 0x00132998
		[Token(Token = "0x6003702")]
		[Address(RVA = "0xE22260", Offset = "0xE21660", VA = "0x10E22260")]
		private void NDANCGLFMGN()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool active = activeSelf;
				gameObject.SetActive(active);
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)88L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x00134830 File Offset: 0x00132A30
		[Token(Token = "0x6003703")]
		[Address(RVA = "0xE1FCB0", Offset = "0xE1F0B0", VA = "0x10E1FCB0")]
		private void FJAAOKNMPIK()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-37L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x001348CC File Offset: 0x00132ACC
		[Token(Token = "0x6003704")]
		[Address(RVA = "0xE22440", Offset = "0xE21840", VA = "0x10E22440")]
		public void NKCIIPDDELJ(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.HNHOMHCOGNL();
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x001348E8 File Offset: 0x00132AE8
		[Token(Token = "0x6003705")]
		[Address(RVA = "0xE214F0", Offset = "0xE208F0", VA = "0x10E214F0")]
		public void MMJINOJGEDJ(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)1L);
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003706")]
		[Address(RVA = "0xE20DD0", Offset = "0xE201D0", VA = "0x10E20DD0")]
		private void IMNIMGPPHAL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x00134918 File Offset: 0x00132B18
		[Token(Token = "0x6003707")]
		[Address(RVA = "0xE22A90", Offset = "0xE21E90", VA = "0x10E22A90")]
		public void NPCIDMLLFPL(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x0013495C File Offset: 0x00132B5C
		[Token(Token = "0x6003708")]
		[Address(RVA = "0xE233E0", Offset = "0xE227E0", VA = "0x10E233E0")]
		public void PCFJFHMNODD()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x00134978 File Offset: 0x00132B78
		[Token(Token = "0x6003709")]
		[Address(RVA = "0xE22B10", Offset = "0xE21F10", VA = "0x10E22B10")]
		public void ODIOHKMCCOP(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.BALMIKGBHME();
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x00134994 File Offset: 0x00132B94
		[Token(Token = "0x600370A")]
		[Address(RVA = "0xE23C90", Offset = "0xE23090", VA = "0x10E23C90")]
		public void PMPCIKFJOHO(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.PCFJFHMNODD();
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x001349B0 File Offset: 0x00132BB0
		[Token(Token = "0x600370B")]
		[Address(RVA = "0xE1EE70", Offset = "0xE1E270", VA = "0x10E1EE70")]
		public void NDOCDAEDCND(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x001349D8 File Offset: 0x00132BD8
		[Token(Token = "0x600370C")]
		[Address(RVA = "0xE241A0", Offset = "0xE235A0", VA = "0x10E241A0")]
		private void Update()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)27L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = !activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x00134A74 File Offset: 0x00132C74
		[Token(Token = "0x600370D")]
		[Address(RVA = "0xE23CF0", Offset = "0xE230F0", VA = "0x10E23CF0")]
		public void POGAFPFHDFK(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			Scene activeScene = SceneManager.GetActiveScene();
			string sceneName;
			SceneManager.LoadScene(sceneName);
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600370E")]
		[Address(RVA = "0xE23920", Offset = "0xE22D20", VA = "0x10E23920")]
		private void PJJCFDEOGHN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x00134A94 File Offset: 0x00132C94
		[Token(Token = "0x600370F")]
		[Address(RVA = "0xE200E0", Offset = "0xE1F4E0", VA = "0x10E200E0")]
		public void GHMPGCLDODA(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.JGICCBBJPOH();
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x00134AB0 File Offset: 0x00132CB0
		[Token(Token = "0x6003710")]
		[Address(RVA = "0xE20060", Offset = "0xE1F460", VA = "0x10E20060")]
		public void GGEJODPLNON(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x00134AF4 File Offset: 0x00132CF4
		[Token(Token = "0x6003711")]
		[Address(RVA = "0xE20C50", Offset = "0xE20050", VA = "0x10E20C50")]
		private void IKHEMDFOIHB()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-31L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x00134B90 File Offset: 0x00132D90
		[Token(Token = "0x6003712")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void KEPHNHJHCAH()
		{
			Application.Quit();
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x00134BA4 File Offset: 0x00132DA4
		[Token(Token = "0x6003713")]
		[Address(RVA = "0xE21EF0", Offset = "0xE212F0", VA = "0x10E21EF0")]
		public void LMCFEKOLEJJ(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x00134BE8 File Offset: 0x00132DE8
		[Token(Token = "0x6003714")]
		[Address(RVA = "0xE20140", Offset = "0xE1F540", VA = "0x10E20140")]
		public void OEHPNNFIJAM(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)1L);
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x00134C10 File Offset: 0x00132E10
		[Token(Token = "0x6003715")]
		[Address(RVA = "0xE1FFB0", Offset = "0xE1F3B0", VA = "0x10E1FFB0")]
		public void FOMLMIBGMAK(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003716")]
		[Address(RVA = "0xE20950", Offset = "0xE1FD50", VA = "0x10E20950")]
		private void IHPCENDNNAN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x00134C40 File Offset: 0x00132E40
		[Token(Token = "0x6003717")]
		[Address(RVA = "0xE23740", Offset = "0xE22B40", VA = "0x10E23740")]
		private void PDPEGBKPMOB()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)108L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003718")]
		[Address(RVA = "0xE20640", Offset = "0xE1FA40", VA = "0x10E20640")]
		private void HOIOLOKGDNE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x00134CDC File Offset: 0x00132EDC
		[Token(Token = "0x6003719")]
		[Address(RVA = "0xE1F3E0", Offset = "0xE1E7E0", VA = "0x10E1F3E0")]
		private void CMLNGCKCHIB()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)113L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x00134D78 File Offset: 0x00132F78
		[Token(Token = "0x600371A")]
		[Address(RVA = "0xE20140", Offset = "0xE1F540", VA = "0x10E20140")]
		public void GPANLEKEBCH(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)1L);
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x00134DA0 File Offset: 0x00132FA0
		[Token(Token = "0x600371B")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void OFMOEJPJEGJ()
		{
			Application.Quit();
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x00134DB4 File Offset: 0x00132FB4
		[Token(Token = "0x600371C")]
		[Address(RVA = "0xE23210", Offset = "0xE22610", VA = "0x10E23210")]
		public void OnControllerPresetChosen(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.RestartScene();
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x00134DD0 File Offset: 0x00132FD0
		[Token(Token = "0x600371D")]
		[Address(RVA = "0xE214F0", Offset = "0xE208F0", VA = "0x10E214F0")]
		public void SetMenuEnabled(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)1L);
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600371E")]
		[Address(RVA = "0xE210C0", Offset = "0xE204C0", VA = "0x10E210C0")]
		private void JBAKDCIKMBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x00134E00 File Offset: 0x00133000
		[Token(Token = "0x600371F")]
		[Address(RVA = "0xE1EE70", Offset = "0xE1E270", VA = "0x10E1EE70")]
		public void BCCALLGMOPC(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003720")]
		[Address(RVA = "0xE21F80", Offset = "0xE21380", VA = "0x10E21F80")]
		private void LMDKAEDKEDB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x00134E28 File Offset: 0x00133028
		[Token(Token = "0x6003721")]
		[Address(RVA = "0xE1F330", Offset = "0xE1E730", VA = "0x10E1F330")]
		public void CJHLNOIHGIC(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			Scene activeScene = SceneManager.GetActiveScene();
			string sceneName;
			SceneManager.LoadScene(sceneName);
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003722")]
		[Address(RVA = "0xE1F590", Offset = "0xE1E990", VA = "0x10E1F590")]
		private void DDEBJBKMBNB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x00134E48 File Offset: 0x00133048
		[Token(Token = "0x6003723")]
		[Address(RVA = "0xE21E90", Offset = "0xE21290", VA = "0x10E21E90")]
		public void LLONAEEBKLJ(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.RestartScene();
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x00134E64 File Offset: 0x00133064
		[Token(Token = "0x6003724")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void QuitGame()
		{
			Application.Quit();
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x00134E78 File Offset: 0x00133078
		[Token(Token = "0x6003725")]
		[Address(RVA = "0xE20450", Offset = "0xE1F850", VA = "0x10E20450")]
		private void HMGFDCPGLNF()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool active = activeSelf;
				gameObject.SetActive(active);
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)100L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag = !activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(0) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003726")]
		[Address(RVA = "0xE22B70", Offset = "0xE21F70", VA = "0x10E22B70")]
		private void OEBHPLBBLOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x00134F10 File Offset: 0x00133110
		[Token(Token = "0x6003727")]
		[Address(RVA = "0xE1F880", Offset = "0xE1EC80", VA = "0x10E1F880")]
		public void DJICDFOAOAO(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.RestartScene();
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x00134F2C File Offset: 0x0013312C
		[Token(Token = "0x6003728")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void LPNLPLDFENA()
		{
			Application.Quit();
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x00134F40 File Offset: 0x00133140
		[Token(Token = "0x6003729")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void LNLPBPDMJPM(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x00134F58 File Offset: 0x00133158
		[Token(Token = "0x600372A")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void LIDNJNADCCK()
		{
			Application.Quit();
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x00134F6C File Offset: 0x0013316C
		[Token(Token = "0x600372B")]
		[Address(RVA = "0xE21990", Offset = "0xE20D90", VA = "0x10E21990")]
		public void KLLKBHDEDFE()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x00134F88 File Offset: 0x00133188
		[Token(Token = "0x600372C")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void HOKOOPFJDBE()
		{
			Application.Quit();
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x00134F9C File Offset: 0x0013319C
		[Token(Token = "0x600372D")]
		[Address(RVA = "0xE24320", Offset = "0xE23720", VA = "0x10E24320")]
		public DemoMenu()
		{
			List<GameObject> list = new List();
			this.controllers = list;
			List<Button> list2 = new List();
			this.buttons = list2;
			Color cyan = Color.cyan;
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x00134FD4 File Offset: 0x001331D4
		[Token(Token = "0x600372E")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void FBGFBHMFGDE(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x00134FEC File Offset: 0x001331EC
		[Token(Token = "0x600372F")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void ABCJPGCFOHI()
		{
			Application.Quit();
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x00135000 File Offset: 0x00133200
		[Token(Token = "0x6003730")]
		[Address(RVA = "0xE20370", Offset = "0xE1F770", VA = "0x10E20370")]
		public void HHLEFMOMOEG(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.BALMIKGBHME();
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x0013501C File Offset: 0x0013321C
		[Token(Token = "0x6003731")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void FEKLJBDBLCP()
		{
			Application.Quit();
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x00135030 File Offset: 0x00133230
		[Token(Token = "0x6003732")]
		[Address(RVA = "0xE203D0", Offset = "0xE1F7D0", VA = "0x10E203D0")]
		public void HIHAOAJJFEC(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = !AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x00135074 File Offset: 0x00133274
		[Token(Token = "0x6003733")]
		[Address(RVA = "0xE201F0", Offset = "0xE1F5F0", VA = "0x10E201F0")]
		private void HFGLHNCKCPO()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool flag = !activeSelf;
				gameObject.SetActive(flag);
				if (!flag)
				{
				}
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)123L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag2 = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)1L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x00135110 File Offset: 0x00133310
		[Token(Token = "0x6003734")]
		[Address(RVA = "0xE1EE70", Offset = "0xE1E270", VA = "0x10E1EE70")]
		public void MGOPBNGHFEC(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003735")]
		[Address(RVA = "0xE1F020", Offset = "0xE1E420", VA = "0x10E1F020")]
		private void BNGAOCKMLAP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x00135138 File Offset: 0x00133338
		[Token(Token = "0x6003736")]
		[Address(RVA = "0xE238C0", Offset = "0xE22CC0", VA = "0x10E238C0")]
		public void PIOLCMEMDED(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.BALMIKGBHME();
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x00135154 File Offset: 0x00133354
		[Token(Token = "0x6003737")]
		[Address(RVA = "0xE1FFB0", Offset = "0xE1F3B0", VA = "0x10E1FFB0")]
		public void PEBLJIDBLMH(bool AMAOJBIELOL)
		{
			GameObject gameObject;
			do
			{
				gameObject = this.demoMenuObject;
			}
			while (gameObject == 0);
			gameObject.SetActive(AMAOJBIELOL);
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x00135184 File Offset: 0x00133384
		[Token(Token = "0x6003738")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void OIGHELOCIAP(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x0013519C File Offset: 0x0013339C
		[Token(Token = "0x6003739")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void KPJLMEPLKGP(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x001351B4 File Offset: 0x001333B4
		[Token(Token = "0x600373A")]
		[Address(RVA = "0xE20170", Offset = "0xE1F570", VA = "0x10E20170")]
		public void HEDIOGCIPJB(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x001351F8 File Offset: 0x001333F8
		[Token(Token = "0x600373B")]
		[Address(RVA = "0xE20000", Offset = "0xE1F400", VA = "0x10E20000")]
		public void GDHHOACPJIO(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.RestartScene();
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x00135214 File Offset: 0x00133414
		[Token(Token = "0x600373C")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void HMJGLCABLEC(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600373D")]
		[Address(RVA = "0xE23450", Offset = "0xE22850", VA = "0x10E23450")]
		private void PDLJPLFJNBG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x0013522C File Offset: 0x0013342C
		[Token(Token = "0x600373E")]
		[Address(RVA = "0xE1F560", Offset = "0xE1E960", VA = "0x10E1F560")]
		public void KHHGJNHIONG(bool AMAOJBIELOL)
		{
			while (this.JBFOIIPMKJB == 0)
			{
			}
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600373F")]
		[Address(RVA = "0xE1F9B0", Offset = "0xE1EDB0", VA = "0x10E1F9B0")]
		private void FGJJBAPLOHO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x00135244 File Offset: 0x00133444
		[Token(Token = "0x6003740")]
		[Address(RVA = "0xE1EEA0", Offset = "0xE1E2A0", VA = "0x10E1EEA0")]
		public void BHMHNBBPLIA(bool AMAOJBIELOL)
		{
			DisableShadows ddbmgcdlmkg = this.DDBMGCDLMKG;
			Light sceneLight = ddbmgcdlmkg.sceneLight;
			ddbmgcdlmkg.NDHIKOCDFNB = AMAOJBIELOL;
			bool value__ = AMAOJBIELOL;
			LightShadows lightShadows;
			lightShadows.value__ = (value__ ? 1 : 0);
			sceneLight.shadows = lightShadows;
			ELBACAGPJCL.JCGFOJOKALB = AMAOJBIELOL;
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x00135288 File Offset: 0x00133488
		[Token(Token = "0x6003741")]
		[Address(RVA = "0xE21A00", Offset = "0xE20E00", VA = "0x10E21A00")]
		private void LBCJJLBBILI()
		{
			if (Input.GetKeyDown(this.menuKey))
			{
				bool activeSelf = this.demoMenuObject.activeSelf;
				GameObject gameObject = this.demoMenuObject;
				bool active = !activeSelf;
				gameObject.SetActive(active);
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-27L)))
			{
				bool activeSelf2 = this.demoMenuObject.activeSelf;
				GameObject gameObject2 = this.demoMenuObject;
				bool flag = activeSelf2;
				Cursor.lockState = (CursorLockMode)((ulong)0L);
			}
			if (Input.GetMouseButtonDown(1) && !this.demoMenuObject.activeSelf)
			{
				Cursor.lockState = (CursorLockMode)((ulong)0L);
				return;
			}
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003742")]
		[Address(RVA = "0xE21B80", Offset = "0xE20F80", VA = "0x10E21B80")]
		private void LDGGALIDJLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x00135320 File Offset: 0x00133520
		[Token(Token = "0x6003743")]
		[Address(RVA = "0xE22E60", Offset = "0xE22260", VA = "0x10E22E60")]
		public void OFHICMOKOLH(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.RestartScene();
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x0013533C File Offset: 0x0013353C
		[Token(Token = "0x6003744")]
		[Address(RVA = "0xE1F950", Offset = "0xE1ED50", VA = "0x10E1F950")]
		public void FCKCOKABELP(int JEKMJFCIAHN)
		{
			ELBACAGPJCL.AJDKAOEHMHG = JEKMJFCIAHN;
			this.HNHOMHCOGNL();
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x00135358 File Offset: 0x00133558
		[Token(Token = "0x6003745")]
		[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
		public void EODAMJKBEBP()
		{
			Application.Quit();
		}

		// Token: 0x040008D9 RID: 2265
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008D9")]
		public KeyCode menuKey = (KeyCode)((ulong)99L);

		// Token: 0x040008DA RID: 2266
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008DA")]
		private DisableShadows DDBMGCDLMKG;

		// Token: 0x040008DB RID: 2267
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008DB")]
		private FPSCounter JBFOIIPMKJB;

		// Token: 0x040008DC RID: 2268
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008DC")]
		public GameObject demoMenuObject;

		// Token: 0x040008DD RID: 2269
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008DD")]
		public List<GameObject> controllers;

		// Token: 0x040008DE RID: 2270
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008DE")]
		public List<Button> buttons;

		// Token: 0x040008DF RID: 2271
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40008DF")]
		public Toggle shadowToggle;

		// Token: 0x040008E0 RID: 2272
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008E0")]
		public GameObject regularArea;

		// Token: 0x040008E1 RID: 2273
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40008E1")]
		public GameObject topDownArea;

		// Token: 0x040008E2 RID: 2274
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40008E2")]
		public Color activeButtonColor;
	}
}
