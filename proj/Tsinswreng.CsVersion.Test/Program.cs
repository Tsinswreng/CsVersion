using Tsinswreng.CsTreeTest;

namespace Tsinswreng.CsVersion.Test;

[Doc($$"""
測試入口：建樹 → 跑 → 退出碼，順序不可調換。

本模板的被測對象是不帶依賴的純類，故直接在測試類裏 `new`，不裝配容器；
被測對象一旦有依賴，就在此處建 `ServiceCollection` 並賦給專案的 Di。

#Eg[
	```sh
	dotnet run --project proj/Tsinswreng.CsVersion.Test
	```
]
""")]
internal static class Program{
	[Doc("""
	跑完整棵測試樹；有失敗用例時退出碼為 1。
	""")]
	public static async Task<i32> Main(){
		// 1: 建樹；此時各測試類被實例化，用例掛到樹上。
		var Tree = Tsinswreng.CsVersionTest.MkTree();

		// 2: 執行並打印匯總；默認不因失敗而拋，成敗由下面的退出碼表達。
		var Summary = await new TreeTestExecutor().RunEtPrint(Tree);

		// 3: 沒有失敗用例才算成功。
		return Summary.Failed > 0 ? 1 : 0;
	}
}
