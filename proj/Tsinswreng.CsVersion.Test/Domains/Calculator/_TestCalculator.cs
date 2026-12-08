using Tsinswreng.CsTreeTest;

namespace Tsinswreng.CsVersion.Test.Domains.Calculator;

[Doc($$"""
`{{nameof(ICalculator)}}` 的測試類主檔：只取被測對象、串起各分片。

一個被測類配一個測試類，各測試類分放在各自目錄；
一個被測函數配一個分片文件，本檔不寫用例。
""")]
public partial class TestCalculator : Tester{
	[Doc("""
	被測對象；純類、無依賴，故直接 new，不經容器。
	""")]
	ICalculator Calculator = new Calculator();

	[Doc("""
	掛上各分片；分片自己往本測試類的節點上掛用例。
	""")]
	public override void Init(){
		RegisterAdd();
		RegisterTryIntDivide();
	}
}
