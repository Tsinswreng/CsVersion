namespace Tsinswreng.CsVersion.Release;

using Tsinswreng.CsCore;

[Doc($$"""
找一版的版本說明檔。

*約定*：`ChangeLog/<序號>-<版本>/<語系>/index.typ`（或 `.md`）。
優先繁體中文，其次版本目錄根，再其次其他語系；都找不到就回空字串。

*不規定格式*：使用者寫什麼就傳什麼，這裡只負責找到那個檔。
""")]
public static class ToolNotes{

	/// 版本說明目錄名。
	public const str DirName = "ChangeLog";

	/// 找說明檔。
	[Doc(@"#Prm[產品根目錄。]#Prm[版本目錄名，例如 `0001-0.1.0`。]#Rtn[相對產品根的路徑（`/` 分隔）；找不到回空字串。]")]
	public static str Find(str Root, str Name){
		var Dir = Path.Combine(Root, DirName, Name);
		if(!Directory.Exists(Dir)){
			return "";
		}

		// 慣例名優先：語系目錄下的 index.typ／index.md。
		foreach(var One in new[]{"zh-Hant/index.typ", "zh-Hant/index.md", "index.typ", "index.md"}){
			var Full = Path.Combine(Dir, One.Replace('/', Path.DirectorySeparatorChar));
			if(File.Exists(Full)){
				return $"{DirName}/{Name}/{One}";
			}
		}

		// 其他語系：遞迴找第一個 index.typ，再找 index.md。
		var Files = Directory.EnumerateFiles(Dir, "*", SearchOption.AllDirectories).ToArray();
		foreach(var Wanted in new[]{"index.typ", "index.md"}){
			var Hit = Files.FirstOrDefault(X => string.Equals(Path.GetFileName(X), Wanted, StringComparison.Ordinal));
			if(Hit != null){
				return ToRelative(Root, Hit);
			}
		}

		// 最後：目錄裡只有一個檔就用它。
		return Files.Length == 1 ? ToRelative(Root, Files[0]) : "";
	}

	/// 把絕對路徑換成相對產品根的形式，讓 `release.json` 可以照原樣搬。
	static str ToRelative(str Root, str Path){
		var RootFull = System.IO.Path.GetFullPath(Root);
		var Full = System.IO.Path.GetFullPath(Path);
		return Full.StartsWith(RootFull, StringComparison.OrdinalIgnoreCase)
			? System.IO.Path.GetRelativePath(RootFull, Full).Replace('\\', '/')
			: Full.Replace('\\', '/');
	}
}
