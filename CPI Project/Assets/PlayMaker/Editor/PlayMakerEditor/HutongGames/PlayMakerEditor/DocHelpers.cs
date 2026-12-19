using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class DocHelpers
	{

		private static StreamWriter sw;

		private static void MiniCap(string arguments, bool waitForExit)
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				Arguments = arguments,
				FileName = "C:\\Program Files\\MiniCap\\MiniCap.exe",
				WindowStyle = ProcessWindowStyle.Hidden,
				CreateNoWindow = true
			};
			if (waitForExit)
			{
				using (Process process = Process.Start(startInfo))
				{
					process.WaitForExit();
					return;
				}
			}
			Process.Start(startInfo);
		}

		private static void CaptureRegion(Rect region, string savePath, string filename)
		{
			string text = " -save \"" + savePath + "\"";
			string text2 = " -captureregion " + region.xMin + " " + region.yMin + " " + region.xMax + " " + region.yMax + " ";
			MiniCap(text2 + text + "\"" + filename + ".png\" -exit", waitForExit: true);
		}

		public static void StartStateActionListCapture()
		{
			string text = FsmEditor.SelectedFsmGameObject.name + "_" + FsmEditor.SelectedFsm.Name + "_" + FsmEditor.SelectedState.Name + ".txt";
			sw = File.CreateText("C:\\ActionScreens\\SampleScreens\\" + text);
			sw.WriteLine("<div id=\"actionBreakdown\">");
			sw.WriteLine("<h3>Overview</h3>");
			sw.WriteLine("<p>TODO</p>");
			sw.WriteLine("<h3>Actions</h3>");
			sw.WriteLine("<table>");
		}

		public static void CaptureStateInspectorAction(Rect region, string actionName, int actionIndex)
		{
			if (sw == null)
			{
				UnityEngine.Debug.LogError("Must call StartStateActionListCapture first!");
				return;
			}
			UnityEngine.Debug.Log("CaptureStateInspectorAction: " + actionName);
			string text = Labels.StripNamespace(actionName);
			actionName = FsmEditor.SelectedFsmGameObject.name + "_" + FsmEditor.SelectedFsm.Name + "_" + FsmEditor.SelectedState.Name + "_" + actionIndex + "_" + text;
			region.x += FsmEditor.Window.position.x + FsmEditor.Inspector.View.x;
			region.y += FsmEditor.Window.position.y + FsmEditor.Inspector.View.y + 43f;
			CaptureRegion(region, "C:\\ActionScreens\\SampleScreens\\", actionName);
			sw.WriteLine("<tr>");
			string text2 = "https://hutonggames.fogbugz.com/default.asp?";
			int wikiPageNumber = GetWikiPageNumber(text);
			text2 = ((wikiPageNumber <= 0) ? (text2 + "ixWiki=1&pg=pgSearchWiki&qWiki=" + text) : (text2 + "W" + wikiPageNumber));
			sw.WriteLine("<td width=\"301px\"><a href = \"" + text2 + "\">");
			sw.WriteLine("<div id=\"actionSample\"><img src=\"http://hutonggames.com/docs/img/" + actionName + ".png\" title=\"\" /></div>");
			sw.WriteLine("</a></td>");
			sw.WriteLine("<td><p><strong>" + Labels.NicifyVariableName(text) + "</strong></p>");
			sw.WriteLine("<p>TODO</p></td>");
			sw.WriteLine("</tr>");
		}

		public static void EndStateActionListCapture()
		{
			if (sw != null)
			{
				sw.WriteLine("</table>");
				sw.WriteLine("</div>");
				sw.Close();
			}
		}

		public static int GetWikiPageNumber(string topic)
		{
			if (Enum.IsDefined(typeof(WikiPages), topic))
			{
				return (int)Enum.Parse(typeof(WikiPages), topic, ignoreCase: true);
			}
			return 0;
		}

		public static string GetWikiPageUrl(WikiPages page)
		{
			int num = (int)page;
			return "https://hutonggames.fogbugz.com/default.asp?W" + num;
		}

		public static string GetWikiPageUrl(string topic)
		{
			int wikiPageNumber = GetWikiPageNumber(topic);
			if (wikiPageNumber > 0)
			{
				return "https://hutonggames.fogbugz.com/default.asp?W" + wikiPageNumber;
			}
			return string.Empty;
		}
	}
}
