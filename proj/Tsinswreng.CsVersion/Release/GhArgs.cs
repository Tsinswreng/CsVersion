namespace Tsinswreng.CsVersion.Release;

using Tsinswreng.CsCore;
using Tsinswreng.CsVersion.Protocol;

[Doc($$"""
組 `gh release create` 的參數。

*只組參數、不執行*：執行留給呼叫方（它才知道用哪個執行器、怎麼收輸出）。
這樣同一個發佈流程可以給腳本用、也可以拿來做 dry-run 或測試。
""")]
public static class GhArgs{

	/// 組出參數序列（不含 `gh` 本身）。
	[Doc(@"#Prm[發佈描述。]#Prm[產物目錄；`Files` 是相對這個目錄的路徑。]#Prm[說明檔的絕對路徑；空字串代表改用自動生成。]#Rtn[要交給 `gh` 的參數。]")]
	public static IList<str> Mk(DtoRelease Release, str Dir, str NotesAbsPath){
		var Ans = new List<str>{"release", "create", Release.Tag};
		foreach(var One in Release.Files){
			Ans.Add(Path.Combine(Dir, One.Replace('/', Path.DirectorySeparatorChar)));
		}
		Ans.Add("--title");
		Ans.Add(Release.Title);
		if(string.IsNullOrWhiteSpace(NotesAbsPath)){
			// 沒有說明檔就讓 GitHub 依提交自動生成，不留空白正文。
			Ans.Add("--generate-notes");
		}else{
			Ans.Add("--notes-file");
			Ans.Add(NotesAbsPath);
		}
		if(Release.Draft){
			Ans.Add("--draft");
		}
		if(Release.Prerelease){
			Ans.Add("--prerelease");
		}
		return Ans;
	}
}
