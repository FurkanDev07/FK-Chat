using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;

namespace Yanki;

internal static class LegacyMigration
{
	private const string NewStorageKey = "yanki.settings.v1";

	private const string FlagName = "migrate-storage.flag";

	private static string FlagFile => Path.Combine(AppPaths.DataRoot, "migrate-storage.flag");

	private static readonly string[][] OldSources = new string[][]
	{
		new string[] { "MC Sohbet", "Local\\MCSohbet.SingleInstance.v1", "https://mcsohbet.example", "mcsohbet.settings.v1" },
		new string[] { "FK Sohbet", "Local\\FKSohbet.SingleInstance.v1", "https://fksohbet.example", "fksohbet.settings.v1" }
	};

	public static void MoveDataFolder()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			if (string.IsNullOrEmpty(folderPath))
			{
				return;
			}
			string text2 = Path.Combine(folderPath, "Yankı");
			if (Directory.Exists(text2))
			{
				return;
			}
			foreach (string[] source in OldSources)
			{
				string text = Path.Combine(folderPath, source[0]);
				if (!Directory.Exists(text))
				{
					continue;
				}
				while (OldAppRunning(source[1]))
				{
					if (MessageBox.Show(source[0] + " uygulamasının adı artık Yankı.\n\nAyarlarının (mikrofon, hoparlör, ses düzeyleri) Yankı'ya taşınabilmesi için açık olan " + source[0] + " uygulamasını kapat (tepsi simgesine sağ tıklayıp Çıkış), sonra \"Yeniden dene\"ye tıkla.\n\n\"İptal\": ayarlar taşınmadan devam edilir.", "Yankı", MessageBoxButtons.RetryCancel, MessageBoxIcon.Asterisk) != DialogResult.Retry)
					{
						return;
					}
					Thread.Sleep(500);
				}
				Directory.Move(text, text2);
				File.WriteAllText(Path.Combine(text2, FlagName), "1");
				return;
			}
		}
		catch
		{
		}
	}

	private static bool OldAppRunning(string mutexName)
	{
		try
		{
			if (Mutex.TryOpenExisting(mutexName, out var result))
			{
				result.Dispose();
				return true;
			}
		}
		catch (UnauthorizedAccessException)
		{
			return true;
		}
		catch
		{
		}
		return false;
	}

	public static void MoveAutostart()
	{
		try
		{
			bool flag = false;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true))
			{
				if (registryKey == null)
				{
					return;
				}
				foreach (string[] source in OldSources)
				{
					if (registryKey.GetValue(source[0]) is string text && text.Length > 0)
					{
						flag = true;
						registryKey.DeleteValue(source[0], throwOnMissingValue: false);
					}
				}
			}
			if (flag)
			{
				HostSettings.SetAutostart(enable: true);
			}
		}
		catch
		{
		}
	}

	public static async Task CopyLocalStorageAsync(CoreWebView2 core)
	{
		if (!File.Exists(FlagFile))
		{
			return;
		}
		try
		{
			File.Delete(FlagFile);
		}
		catch
		{
		}
		foreach (string[] source in OldSources)
		{
			await MigrateFromOriginAsync(core, source[2], source[3]);
		}
	}

	private static async Task MigrateFromOriginAsync(CoreWebView2 core, string oldOrigin, string oldKey)
	{
		EventHandler<CoreWebView2WebResourceRequestedEventArgs> serveBlank = (object s, CoreWebView2WebResourceRequestedEventArgs e) =>
		{
			if (e.Request.Uri.StartsWith(oldOrigin + "/", StringComparison.OrdinalIgnoreCase))
			{
				byte[] bytes = Encoding.UTF8.GetBytes("<!doctype html><meta charset=\"utf-8\"><title></title>");
				e.Response = core.Environment.CreateWebResourceResponse((Stream)new MemoryStream(bytes, writable: false), 200, "OK", "Content-Type: text/html; charset=utf-8");
			}
		};
		TaskCompletionSource<bool> loaded = new TaskCompletionSource<bool>();
		EventHandler<CoreWebView2NavigationCompletedEventArgs> done = (object s, CoreWebView2NavigationCompletedEventArgs e) =>
		{
			loaded.TrySetResult(e.IsSuccess);
		};
		try
		{
			core.AddWebResourceRequestedFilter(oldOrigin + "/*", (CoreWebView2WebResourceContext)0);
			core.WebResourceRequested += serveBlank;
			core.NavigationCompleted += done;
			core.Navigate(oldOrigin + "/migrate.html");
			if (await Task.WhenAny(loaded.Task, Task.Delay(5000)) != loaded.Task || !loaded.Task.Result)
			{
				return;
			}
			string text = SafeSettingsLiteral(await core.ExecuteScriptAsync("localStorage.getItem('" + oldKey + "')"));
			if (text == null)
			{
				return;
			}
			await core.AddScriptToExecuteOnDocumentCreatedAsync("try{if(!localStorage.getItem('" + NewStorageKey + "'))localStorage.setItem('" + NewStorageKey + "'," + text + ");}catch(e){}");
			try
			{
				await core.ExecuteScriptAsync("localStorage.removeItem('" + oldKey + "')");
			}
			catch
			{
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				core.NavigationCompleted -= done;
			}
			catch
			{
			}
			try
			{
				core.WebResourceRequested -= serveBlank;
			}
			catch
			{
			}
			try
			{
				core.RemoveWebResourceRequestedFilter(oldOrigin + "/*", (CoreWebView2WebResourceContext)0);
			}
			catch
			{
			}
		}
	}

	private static string SafeSettingsLiteral(string raw)
	{
		if (string.IsNullOrEmpty(raw) || raw == "null" || raw.Length > 65536)
		{
			return null;
		}
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (!(javaScriptSerializer.DeserializeObject(raw) is string text))
			{
				return null;
			}
			if (!(javaScriptSerializer.DeserializeObject(text) is Dictionary<string, object>))
			{
				return null;
			}
			return javaScriptSerializer.Serialize(text);
		}
		catch
		{
			return null;
		}
	}
}
