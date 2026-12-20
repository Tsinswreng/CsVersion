namespace Tsinswreng.CsVersion.Git;

/// 在繼續打包前輸出倉庫警告；不設定退出碼，也不阻止打包。
///
/// 這裡只負責呈現，不負責判定哪些倉庫要檢查。呼叫方決定產品倉與相關庫倉，
/// 這裡再把未提交改動逐檔列出，並另外提示尚未推送的倉庫。
public static class ToolRepoWarning{

	/// 輸出所有不乾淨或尚未推送的倉庫；沒有問題時不輸出任何內容。
	public static void Print(IList<RepoSnapshot> States){
		var Repos = States.Where(X => X.IsRepo && X.Error == null).ToArray();
		PrintDirty(Repos);
		PrintUnpushed(Repos);
	}

	/// 列出未提交改動；路徑以各倉庫根目錄為基準。
	static void PrintDirty(RepoSnapshot[] Repos){
		var Dirty = Repos.Where(X => X.ChangedFileCount > 0).ToArray();
		if(Dirty.Length == 0){
			return;
		}
		Console.WriteLine("警告：以下倉庫有未提交改動，仍繼續打包。");
		foreach(var Repo in Dirty){
			Console.WriteLine($"{Repo.Dir}（{Repo.Name}）  {Repo.ChangedFileCount} 項");
			foreach(var Change in Repo.Changes){
				Console.WriteLine($"  {Change.Status} {Change.Path}");
			}
		}
		Console.WriteLine("註：後續源碼包由 git archive 匯出 HEAD 的已追蹤文件；上述未提交改動不會進入源碼包。");
	}

	/// 列出沒有上游分支或尚未推送完畢的倉庫；這些情況只警告，不影響打包。
	static void PrintUnpushed(RepoSnapshot[] Repos){
		var Unpushed = Repos
			.Where(X => !X.HasUpstream || X.Ahead > 0 || X.Unpushed)
			.ToArray();
		if(Unpushed.Length == 0){
			return;
		}
		Console.WriteLine("警告：以下倉庫的提交尚未全部推送，仍繼續打包。");
		foreach(var Repo in Unpushed){
			if(!Repo.HasUpstream){
				Console.WriteLine($"  {Repo.Name}  沒有上游分支");
			}else if(Repo.Ahead > 0){
				Console.WriteLine($"  {Repo.Name}  領先 {Repo.Upstream} {Repo.Ahead} 個提交");
			}else{
				Console.WriteLine($"  {Repo.Name}  尚未推送");
			}
		}
	}
}
