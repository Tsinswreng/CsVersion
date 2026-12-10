namespace Tsinswreng.CsVersion.Json;

using System.Text.Json.Serialization;
using Tsinswreng.CsVersion.Protocol;

[Doc($$"""
本庫所有協議型別的 JSON 源生成上下文。

*為什麼庫要自帶一份*：各產品的 `AppJsonCtx` 只掃自己專案裡標了
`IAppSerializable` 的型別，庫裡的型別不可能去實現每個產品各自的標記介面。
庫自己帶一份，產品與腳本都能直接序列化這些 DTO，不必再登記一次，AOT 下也安全。
""")]
[JsonSerializable(typeof(DtoManifest))]
[JsonSerializable(typeof(DtoManifestProduct))]
[JsonSerializable(typeof(DtoVerInfo))]
[JsonSerializable(typeof(DtoVerLib))]
[JsonSerializable(typeof(DtoVerProduct))]
[JsonSerializable(typeof(DtoRelease))]
internal partial class CsVersionJsonCtx : JsonSerializerContext{
}
