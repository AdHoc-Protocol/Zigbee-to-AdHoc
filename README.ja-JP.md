[English](README.md) | [简体中文](README.zh-CN.md) | 日本語 | [한국어](README.ko-KR.md)

<a id="zigbee-in-adhoc"></a>
# AdHoc における Zigbee

**Zigbee 4.0 のスタックと Zigbee Cluster Library 全体を、AdHoc の記述として書いたものです。この記述から、AdHoc は、選択した言語（C、C++、Rust、Java、C#、TypeScript、Go、Swift、Dart、Python）でデバイス、ゲートウェイ、アプリのコードを生成します。**

このプロジェクトは 2 つのことを示します。1 つ目に、AdHoc は汎用プロトコルを構築できます。ここでは、そのプロトコルは Zigbee で、クラスターごとに構築しています。2 つ目に、製品には汎用プロトコルが必要ないことがよくあります。その場合、AdHoc はタスクのためのより小さなプロトコルを作ります。

- **101 クラスター**：Zigbee Cluster Library 全体、リビジョン 8、第 3〜15 章。各クラスターは独自のプロジェクトです。
- Zigbee Core R23.2 の**スタック全体**：NWK、APS、ZDP、Annex I の TLV。
- **約 31 000 行の C#。** 各 pack、フィールド、列挙型のメンバー、定数には、仕様の該当セクションを示すコメントがあります。
- **1 つの記述から 10 言語**：OS なしのマイクロコントローラー上の C、C++、Rust、さらにコンピューター上の Java、C#、TypeScript、Go、Swift、Dart、Python。
- **エラーも警告もありません。** AdHocAgent はすべてのプロジェクトを受け入れます：コア、個々のクラスター、デバイス、例、すべてのクラスターをまとめたもの。

**目次：** [2 つの思想](#two-ideologies-of-a-protocol) · [1 つの温度計](#one-thermometer-two-protocols) · [両方の場合](#adhoc-covers-both-cases) · [2 つの世界](#two-worlds-one-description) · [MQTT なし](#no-mqtt-your-own-broker-in-half-an-hour) · [どのプロトコルか](#which-protocol-for-which-case) · [構成](#how-the-description-is-organized) · [デバイスを記述する](#describe-a-device) · [対応付け](#how-zigbee-maps-onto-adhoc) · [出典](#sources-and-copyright)

<a id="two-ideologies-of-a-protocol"></a>
## プロトコルの 2 つの思想

Zigbee は **1 つの汎用プロトコル**です。これは、すべてのベンダーのすべてのデバイスに向けた 1 つの設計です。AdHoc は**プロトコルを作る汎用ツール**で、両方の場合に対応します：

- **一般化されたプロトコル**：それが目的である場合。このプロジェクトはその方法を示します：Zigbee のすべての概念を AdHoc で表現しています。
- **特化したプロトコル**：1 つの具体的なプロジェクトのためのもので、そのプロジェクトが使わないものは何も含みません。AdHoc という名前は、この場合から来ています。具体的な製品には、この場合のほうがよい結果になります。

**Zigbee：すべての場合に 1 つのプロトコル。** Zigbee はオープンな市場向けに書かれています。デバイスは、誰のゲートウェイ、スイッチ、アプリに出会うかを知りません。このため、プロトコルは、見知らぬ相手がデバイスを理解するために必要なものをすべて運びます：

- すべてのレポートに含まれる属性識別子とデータ型タグ
- すべてのフレームに含まれるプロファイル、エンドポイント、クラスター識別子
- 実行時の検出：Discover Attributes、Discover Commands、Simple Descriptor
- すべての製品が実装する必要がある必須クラスター（Basic、Identify）とデバイスタイプ
- 任意のクラスターの任意の属性を読み取り、書き込み、構成し、レポートする 1 つのジェネリックな方法

最小のセンサーも含めて、すべてのデバイスがこのしくみを持ちます。

**AdHoc：1 つのプロジェクトのためのプロトコル。** *Ad hoc* は「この目的のために」という意味です。プロトコルは、具体的なプロジェクトのビルドの一部です。AdHoc は 1 つの記述からすべての参加者を生成するため、各側はコンパイル時に相手側の pack を知っています。プロトコルが運ぶのは、プロジェクトが行うことだけです。値が何であるかを示す識別子も、型タグも、検出も、誰も送信しない pack もありません。デバイスが実行するのは、自身が送信および受信する pack のコードだけです。

違いは、**ピアが判明する時点**です。Zigbee はこの知識をフレームと実行時に移します。AdHoc はこの知識を記述とコンパイル時に移します。

<a id="one-thermometer-two-protocols"></a>
## 1 つの温度計、2 つのプロトコル

![2 本の横棒が 1 回の温度レポートを比較しています。上の棒は Zigbee で、電波上で 53 オクテットです。最初の部分は、順に MAC ヘッダー（9）、NWK ヘッダー（8）、補助セキュリティヘッダー（14）、APS ヘッダー（8）です。次の部分は、ZCL ヘッダー（3）、属性 ID とデータ型（3）、値（2）、MIC（4）、CRC（2）です。値以外のすべての部分は赤で、値は青です。下の棒は AdHoc で、3 バイトです：ワイヤー ID（1）と値（2）に、使う回線のフレームが加わります。キャプションには、Zigbee では 53 オクテット中の 2 オクテットだけが温度であると書かれています。](docs/img/readme-thermometer.ja-JP.svg)

<a id="the-thermometer-in-zigbee"></a>
### Zigbee の温度計

温度センサーは、16 ビットの値を一般コマンド Report Attributes（ZCL 2.5.11）で送信します。電波上では、1 回のレポートは 53 オクテットで、そのうち温度は 2 オクテットだけです。PHY は長さのためにさらに 1 オクテットを加えます。

<details>
<summary>53 オクテットの内訳</summary>

| 部分 | オクテット | 出典 |
|:--|--:|:--|
| ZCL ペイロード：属性 ID 2、データ型 1、値 2 | 5 | ZCL 2.5.11.1 |
| ZCL ヘッダー：フレーム制御、トランザクション番号、コマンド ID | 3 | ZCL Figure 2-2 |
| APS ヘッダー：フレーム制御、エンドポイント、クラスター ID、プロファイル ID、カウンター | 8 | Core Figure 2-3 |
| NWK ヘッダー：フレーム制御、アドレス、半径、シーケンス番号 | 8 | Core Figure 3-4 |
| NWK 補助セキュリティヘッダー | 14 | Core Figure 4-24, Table 4-40 |
| NWK MIC（セキュリティレベル 5、ENC-MIC-32） | 4 | Core 4.5.1.1.1, Table 4-40 |
| IEEE 802.15.4 MAC ヘッダー（9）と CRC（2） | 11 | Core Table 4-40 |
| **合計** | **53** | |

</details>

ネットワーク層の上では、ZCL ヘッダー、APS ヘッダー、ペイロードが 16 オクテットです。16 オクテットのうち、値は 2 オクテットだけです。残りの 14 オクテットは、見知らぬ相手にプロファイル、エンドポイント、クラスター、属性、データ型を伝えます。

デバイスは、クラスター Basic と Identify も実装します。Read Attributes、Configure Reporting、Discover Attributes、Default Response に応答し、Base Device Behavior のコミッショニングを経ます。この作業の大部分は、ピアが不明であるために存在します。

<a id="the-thermometer-in-adhoc"></a>
### AdHoc の温度計

`examples/Thermometer.cs` は、同じ製品を AdHoc の方法で記述します：

```csharp
/**
<see cref='InC'/>+-
*/
struct Sensor : Host {              // 温度計：C のファームウェア
    public class Reading { [MinMax(-4_000, 12_500)] short centi_celsius; }
}
/**
<see cref='InCS'/>+-
<see cref='InJAVA'/>+-
<see cref='InTS'/>+-
*/
struct Hub : Host {                 // ハブ：C#、Java、TypeScript
    public class Interval { [MinMax(10, 3_600)] ushort seconds; }
}
interface Link : Connects<Sensor, Hub> {
    [l____________<Sensor.Reading>]
    [____________r<Hub.Interval>]
    struct Live { }
}
```

ホストのドキュメントコメントにある言語マーカーが、そのホストの言語を選びます。ここでは、ジェネレーターは `Sensor` を C で、`Hub` を C#、Java、TypeScript で作ります。ホストの言語は 1 つでも複数でもかまいません。ハブを別の言語に移すには、マーカーを変更して再び生成します。

**すべてのホストは、ワイヤー上で互いを理解します。** 各 pack のバイトを決めるのは記述であり、言語はそれを変えません。C のファームウェアが送る `Reading` は、Java または TypeScript のハブが読むバイトと同じです。アダプターも、pack の 2 つ目の定義も書きません。ハブの言語が変わっても、センサーのファームウェアは変わりません。

レポートは、pack のワイヤー ID（1 バイト）と値（2 バイト）です。使う回線が、自身のフレームを加えます。ファームウェアには、ちょうど 2 つの pack のコードがあります。

コンパイラーは、値が 100 分の 1 度単位の符号付き 16 ビットの温度であることを、両側でチェックします。実行時にこのチェックを行うデータ型タグはありません。後で製品に湿度が必要になったら、記述にフィールドまたは pack を追加し、両側を再び生成します。番号テーブルは、古い pack のワイヤー ID を保持します。

<a id="the-thermometer-in-this-project"></a>
### このプロジェクトの温度計

`devices/TemperatureSensor.cs` は、Zigbee の方法を AdHoc で書いたものです。温度は依然として `ZclFoundation.ReportAttributes` で運ばれます：

- この pack は `AttributeReport` の配列を持ちます。各項目は、属性 ID とジェネリックな `AttributeValue` を持ちます：データ型タグと 7 つの表現からの選択で、配列と構造体では再帰的です。
- ヘッダー `ApsDelivery`（エンドポイント、グループ、プロファイル）と `ZclHeader`（トランザクション番号）が一緒に送られます。
- すべてのクラスター回線が、23 個の一般コマンドすべてを運びます。その結果、すべてのクラスターホストが、そのすべてのコードを持ちます。

この変換は Zigbee の汎用性を保ち、それとともにそのコストも保ちます。

<a id="adhoc-covers-both-cases"></a>
## AdHoc は両方の場合に対応する

**目的である場合は、一般化されたプロトコル。** このプロジェクトはそのようなプロトコルです：Zigbee の仕様から AdHoc で構築した、Zigbee のような汎用プロトコルです。実際の Zigbee デバイスとのワイヤー互換性は目的ではありません。要点は、汎用のアプローチが誰にでも開かれていることです。

自身のデバイスのために Zigbee のような世界を望む、コントローラー、センサー、スイッチのメーカーを考えてみます。この世界には、共通のコア、クラスター、クライアント側とサーバー側、属性、検出があります。AdHoc を使えば、メーカーはこれを一晩で構築できます：

- 記述が標準です。
- AdHocAgent が記述をチェックし、ジェネレーターが 10 言語でコードを作ります。
- 新しいデバイスタイプは、そのデバイスのクラスターを拡張する新しいプロジェクトです。

**そのような目的がない場合は、特化したプロトコル。** その場合、AdHoc は逆の方向に役立ちます：`examples/Thermometer.cs` のように、タスクのためのプロトコルを作ります。具体的な製品には、これがよりよい結果です。一般化されたプロトコルは、自分の世界でも Zigbee と同じコストを持ちます：

- 識別子と型タグが、すべての値と一緒にワイヤーに載ります。
- 値はジェネリックなコンテナーを通り、チェックはコンパイル時ではなく実行時に行われます。
- すべての回線が、デバイスに必要かどうかにかかわらず、一般コマンドとそのコードを運びます。
- 意味を保持するのはコメントと列挙値で、pack の型ではありません。
- プロトコルは、製品が決して出会わないピアのためにコストを払います。

**選択は自分次第で、ツールは両方の場合で同じです。**

このデモから得られるもの：

- **概念が対応することを示します。** クラスターはプロジェクトで、その 2 つの側はホストです。コマンドは、それを送信するホストの中の pack です。属性と値セットは列挙型です。デバイスは、自身が持つクラスターを拡張するプロジェクトです。
- AdHoc で**自分の汎用の世界を構成する方法を示します**：コアプロジェクトと、機能ごとに 1 つのプロジェクトです。それでも各デバイスは、自身が使うものだけを生成します。
- **Zigbee のセマンティクスのカタログです**：識別子、範囲、単位、動作。同じ分野の製品向けに狭いプロトコルを設計するときに使います。
- 実際の Zigbee ネットワークへの**ブリッジの出発点です**。このようなブリッジには、これらの番号が必要です。

<a id="two-worlds-one-description"></a>
## 2 つの世界、1 つの記述

AdHoc は 2 つの世界をつなぎます：**マイクロコントローラー**と**大型コンピューター**です。1 つの記述から、AdHoc は両方の世界のコードを同じようによく生成します。接続の両端は同じファイルから生まれるため、常に一致します。

**マイクロコントローラー。** C、C++、Rust のホストは、OS なしのチップ（Cortex-M、`no_std`）上で動作します。

- ランタイムライブラリは、シリアル化コアをネットワーク部分から分けています。小型ホストはコアだけを使います。
- 生成されたコードは、`External` を通してのみ回線に到達します。このため、対話のすべてのロジックは任意の回線上で動作します：UART、RS-485、無線、自分のスタック。このロジックには、ワイヤー ID によるディスパッチ、Actor、状態、ロールが含まれます。
- オペレーティングシステムがない場合、コードはロックなしで 1 つのスレッドで動作します。RTOS がある場合は、RTOS のロックを使います。
- デバイスは、使うものに対してだけコストを払います。文字列のコードを得るのは、pack に文字列フィールドがある場合だけです。タイマー、トンネル、配信保証、Actor インスタンスを得るのは、記述がそれらを宣言している場合だけです。

**大型コンピューター。** 同じ記述から、Java、C#、TypeScript、Go、Swift、Dart、Python、さらに C、C++、Rust が得られます。これらのホストは、サーバー、ゲートウェイ、デスクトップアプリとモバイルアプリ、ブラウザー、ツールです。ランタイムライブラリには独自のトランスポートがあります：TCP、UDP、WebSocket、中継、ホストをまたぐ仮想接続。

`examples/Thermometer.cs` は、十数行で両方の世界を示します。ジェネレーターは、温度計のファームウェア用に C で `Sensor` を、ゲートウェイ、サービス、アプリ用に C#、Java、TypeScript で `Hub` を作ります。この Zigbee の記述では、すべてのホストが 10 言語すべてを持ちます。`Node` とクラスターホストは、照明やスイッチ上のファームウェアとして動作し、ゲートウェイ、クラウドサービス、アプリとしても動作します。

**Zigbee では、人々は 2 つの世界を別々に構築します。** Connectivity Standards Alliance は仕様を公開し、コードは公開しません。スタックはチップベンダーから、C で、自身の無線チップ向けに提供されます。コンピューターは、コーディネーターのドングルとそのドングルのシリアルプロトコルを通して、ネットワークに到達します。コンピューター言語向けのライブラリは別々のコミュニティプロジェクトで、それぞれが Cluster Library を手で書いています：

- TypeScript の zigbee-herdsman、Zigbee2MQTT の下層
- Python の zigpy、Home Assistant の ZHA の下層
- Java の com.zsmartsystems.zigbee、openHAB の Zigbee バインディングの下層
- C# の ZigbeeNet、ほぼ Java ライブラリの移植

各ライブラリが対応するのは、その作者が必要としたクラスターとドングルです。各ライブラリには独自の API があり、どれもデバイス上では動作しません。AdHoc では、コンピューターとマイクロコントローラーは 1 つの記述のホストです。その間の pack は、両側で同じ pack です。新しい言語や新しいクラスターは、ジェネレーターをもう 1 回実行することであり、新しいライブラリではありません。

<a id="no-mqtt-your-own-broker-in-half-an-hour"></a>
## MQTT なし：30 分で作る自分のブローカー

![2 つの行が、センサーからアプリまでの 1 つの測定値の経路を比較しています。上の行は家庭での典型的な Zigbee 構成で、6 つのボックスがあります。最初の 3 つは、C で書かれたベンダーのスタックを持つセンサー、コーディネーターのドングル、TypeScript の zigbee-herdsman です。最後の 3 つは、ブリッジ Zigbee2MQTT、MQTT ブローカー、アプリです。ボックス間の矢印にはラベルがあります：Zigbee の無線、ドングルのシリアルプロトコル、API、JSON を使う MQTT、もう一度 JSON を使う MQTT。赤いキャプションには「5 つのプロトコルと、各段階での変換」と書かれています。下の行は AdHoc で、3 つのボックスがあります：C のデバイス、C# のブローカー、TypeScript と Java のアプリ。両方の矢印のラベルは「同じ型付き pack」です。下の行の上にはボックスがあります：PubSub.cs、1 つの記述。このボックスから 3 つのボックスすべてへ、「生成」というラベルの付いた黄色の破線が伸びています。](docs/img/readme-chain.ja-JP.svg)

2 つの世界が通信するために必要なものはすべて、AdHoc が生成するか、ランタイムライブラリが持っています。これには、pack とそのシリアル化、ディスパッチ、状態マシンが含まれ、さらに、通常はメッセージブローカーを追加して得るサービスも含まれます：

| 必要なもの | AdHoc が提供するもの |
|:--|:--|
| 回線を失った後も、購読とともに続くセッション | `[Resumable(seconds)]`：セッションは Actor と状態を保ったまま保留され、ピアがそれを取り戻します（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#keeping-a-session-across-a-lost-connection)） |
| 回線を失っても、1 回だけ順番どおりに届く配信 | `Resumable<HOST, PACKS>`：送信側がジャーナルを保持し、受信側が受け取らなかったものを、回線が切れたバイトから再び送信します。pack に余分なバイトは付きません（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#guaranteed-delivery)） |
| UDP 上の同じもの | `[UDP(seconds)]`：すべての pack が両方向で配信保証付きになり、`[UDP<…>]` はスナップショットを省きます（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#udp-connections)） |
| トピックごとの購読者 | `[Grouped]` Actor：ホストは、すべての接続のインスタンスをグループで保持します（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#actors-of-many-connections-grouped)） |
| 受信したメッセージのファンアウト | `Broadcaster`：ホストは受信したバイトを 1 回だけキャプチャし、2 回目のシリアル化なしで各購読者のキューに入れます（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#broadcast-of-a-received-pack-the-bytes-captured-once)） |
| 誰が発行し、誰が購読するかの制御 | ロールと権限（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#roles-and-rights)） |
| ゲートウェイの背後にあるデバイス | 仮想接続と中継（[マニュアル](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ja-JP.md#virtual-connections-and-relays)） |

このため、別のブローカープロトコルは必要ありません。家庭での典型的な Zigbee 構成には、多くの段階があります。測定値は、デバイスの無線から、コーディネーターのドングル、ホストライブラリ、Zigbee2MQTT のようなブリッジへと進みます。次に、文字列のトピックと JSON ペイロードを使う MQTT ブローカーに進み、その後アプリに届きます。各段階には、独自のプロトコルと変換があります。AdHoc では、デバイス、ブローカー、アプリは 1 つの記述のホストで、同じ型付き pack が全経路を進みます。

**30 分で作る自分の MQTT。** `examples/PubSub.cs` は約 120 行の発行/購読ブローカーで、その大部分はコメントです：

- C のデバイスが測定値を発行します。
- C# のブローカーがトピックごとの購読を保持し、各測定値をその購読者に送信します。
- TypeScript と Java のアプリが購読します。
- セッションは回線を失った後も続き、pack Subscribe と Unsubscribe は配信保証付きです。

ブローカーの中心は 1 つの接続です：

```csharp
[Resumable(60 * 60)]                         // アプリのセッションはアプリを 1 時間待つ
interface AppToBroker : Connects<App, Broker> {
    // Subscribe と Unsubscribe は、回線を失っても 1 回だけ順番どおりに届く
    interface Subscriptions : Resumable<App, (App.Subscribe, App.Unsubscribe)> {
        int resumable_megabytes => 1;
    }

    [Grouped]                                // ブローカーはすべてのアプリの購読をグループで保持する
    interface Subscription : Actor {
        int Actor.MaxActiveInstances => 64;  // アプリごとに最大 64 トピック

        [L____________<Live, App.Subscribe>]
        struct Start { }

        [____________r<Device.Reading>]      // ブローカーはそのトピックの測定値を送信する
        [L____________<End, App.Unsubscribe>]
        struct Live { }
    }
}
```

MQTT とは異なり、ペイロードは不透明なバイトの集まりではありません。測定値は型付き pack で、コンパイラーがすべての言語でそれをチェックします。

> [!NOTE]
> 購読者へのファンアウトはベストエフォートです。キューがいっぱいの購読者は、メッセージを受け取り損ねます。損失が重要な場合は、記述でブローカーへの区間を配信保証付きにできます。配信保証区間は、送信側に少なくとも 1 MB のジャーナルを保持します。このため、小さなチップは通常の pack を送信し、次の測定値が失われた測定値を置き換えます。

<a id="strengths-and-weaknesses"></a>
## 長所と短所

| | Zigbee：1 つの汎用プロトコル | AdHoc で作った特化したプロトコル |
|:--|:--|:--|
| ピアは誰か | ベンダーを問わず誰でもよく、実行時まで不明 | 1 つの記述のホストで、ビルド時に判明 |
| 相互運用性 | ベンダー間で、認定を通じて | 1 つの記述のすべてのホスト間：1 つの製品、または 1 つのベンダーのデバイスファミリー全体 |
| フレームが運ぶもの | データと、見知らぬ相手がそれを読むために必要なもの：ID、型、プロファイル、エンドポイント | データとワイヤー ID |
| デバイス上のコード | スタック、必須クラスター、ジェネリックな属性処理、コミッショニング | デバイスが送信および受信する pack だけ |
| 型チェック | 実行時、データ型タグで | コンパイル時、両側で |
| 検出とネゴシエーション | 組み込まれていて、必要 | 不要：記述が取り決めである |
| プロトコルの変更 | 標準化団体を通じて、新しい属性、クラスターのリビジョン、後方互換性の規則を伴う | 記述を編集して再び生成し、番号テーブルがワイヤー ID を保持する |
| トランスポート | 独自の無線スタック：IEEE 802.15.4、メッシュルーティング、ネットワークセキュリティ | プロジェクトの任意のトランスポート：ソケット、UART、無線、そして多数のホップには中継と仮想接続 |
| 言語とプラットフォーム | 無線チップ上のスタックと、コーディネーターとベンダーの SDK を通じたコンピューター | 1 つの記述から 10 言語：OS なしのマイクロコントローラー上の C、C++、Rust、さらにコンピューター上の Java、C#、TypeScript、Go、Swift、Dart、Python |
| エコシステム | 大規模：認定製品、ゲートウェイ、ツール | 自分のもの：記述が自分の標準 |
| 設計作業 | ライブラリからクラスターとデバイスタイプを選択する | pack を自分で設計し、標準のライブラリを参考にする |

<a id="which-protocol-for-which-case"></a>
## どの場合にどのプロトコルか

- **Zigbee**（本物のほう）：製品が、自分が制御しないデバイス、ゲートウェイ、アプリと連携する必要がある場合。たとえば、認定された任意のハブに参加する必要がある照明や、既存のエコシステム向けのセンサーです。
- **特化した AdHoc**：すべての端を自分が制御する場合：自分のセンサーと自分のハブ、自分のデバイスと自分のアプリ、自分の生産ラインにある自分の機械。その場合、汎用性はコストでしかありません。タスクのためのプロトコルは、より小さく、変更しやすく、コンパイラーがチェックします。
- **自分の世界で汎用の AdHoc**：ベンダーが、自身のデバイスファミリーを独自の「Zigbee」として連携させたい場合。この記述のように、共通のコアと、機能ごとに 1 つのプロジェクトを使います。これは一晩で構築でき、それでも各デバイスは自身が使うものだけを生成します。その場合でも、各機能はそのタスクが許す範囲で狭く保ちます。
- **ブリッジ**：両方の世界が出会う場合で、製品の内部には特化した AdHoc プロトコル、外部に対しては Zigbee を話すゲートウェイを置きます。このプロジェクトの Zigbee のセマンティクスが、そこで役立ちます。

<a id="how-the-description-is-organized"></a>
## 記述の構成

![3 つのレベルの記述。最上部はプロジェクト ZigbeeCore です。そのホスト Node は NWK、APS、ZDP、TLV を持ちます。このプロジェクトには、接続 Link と Mesh、ZCL 基盤もあります。中間のレベルには、ZclBasic、ZclIdentify、ZclOnOff、ZclLevel などのクラスタープロジェクトと、合計 101 クラスターを表すボックスがあります。各クラスターのボックスには、Server と Client の 2 つのホストがあります。「拡張」というラベルの付いた矢印が、クラスターから ZigbeeCore へ上に伸びています。最下部のレベルにはデバイスプロジェクトがあります：DimmableLight、DimmerSwitch、TemperatureSensor と、101 クラスターすべてを持つゲートウェイ用の ZigbeeAll。デバイスからの線は 1 本の線に合流し、そこから矢印がクラスターへ上に伸びています。そのラベルは「各デバイスは自身が持つクラスターを拡張する」です。最下部の黄色の注記には「各ホストは自身が使う pack、列挙型、定数だけを持つ」と書かれています。](docs/img/readme-layers.ja-JP.svg)

記述は Zigbee デバイスと同じ構造を持ちます：すべてのデバイスが持つ 1 つのコアと、クラスターごとに 1 つのプロジェクト。デバイスの記述は、そのデバイスのクラスタープロジェクトを拡張します。すると、AdHoc は各ホストに、そのホストが使う pack、列挙型、定数だけを与えます。

| ファイル | プロジェクト | 内容 |
|:--|:--|:--|
| `ZigbeeCore.cs` | `ZigbeeCore` | スタックを持つホスト `Node`（その本体に NWK、APS、ZDP、Annex I の TLV）と、接続 `Link` と `Mesh`。プロジェクトレベル：すべてのホストが必要とする型（アドレス、鍵、`ZclStatus`、ZCL データ型）と ZCL 基盤（第 2 章：一般コマンド、ヘッダー） |
| `clusters/<NN-Chapter>/<Cluster>.cs` | `Zcl<Cluster> : ZigbeeCore` | 1 つの ZCL クラスター：ホスト `<Cluster>Server` と `<Cluster>Client`、接続 `<Cluster>Link`。クラスターは 101 個あり、ZCL 第 3〜15 章です |
| `clusters/<NN-Chapter>/<Name>.lib.cs` | `Zcl<Name> : ZigbeeCore` | 複数のクラスターが共有する値セットで、ホストも接続も持たない。それを使うクラスターが、それを拡張します：`BasicIo`、`LightSensor`、`SmartEnergyUnits` |
| `clusters/<NN-Chapter>/README.md` | | 章：そのクラスターが何のためのものか、変換がそれをどう対応付けるか |
| `devices/*.cs` | たとえば `DimmableLight : ZclBasic, ZclIdentify, …` | デバイスの例：製品は自身が持つクラスターを取り入れる |
| `examples/Thermometer.cs` | `Thermometer` | 比較用の AdHoc の方法：温度計とそのハブ、2 つの pack、何も拡張しない |
| `examples/PubSub.cs` | `PubSub` | 自分の発行/購読ブローカー：C のデバイス、C# のブローカー、TypeScript と Java のアプリ、セッション、配信保証付きの購読、ファンアウトを含む |
| `ZigbeeAll.cs` | `ZigbeeAll : Zcl…`（101 個すべて） | すべてのクラスターをまとめたもの：ゲートウェイ用と、記述全体を 1 回の実行でチェックするため |

記述は約 31 000 行です：コアに 4 700 行、クラスターに 26 500 行。

<a id="describe-a-device"></a>
## デバイスを記述する

デバイスの記述は、そのデバイスのクラスタープロジェクトを拡張するプロジェクトです：

```csharp
public interface DimmableLight : ZclBasic, ZclIdentify, ZclGroups, ZclScenes, ZclOnOff, ZclLevel { }
```

照明のファームウェアは、照明が実行するホストから得られます：`Node`、`BasicServer`、`IdentifyServer`、`GroupsServer`、`ScenesServer`、`OnOffServer`、`LevelServer`。

照明を制御するスイッチは `devices/DimmerSwitch.cs` です。このスイッチは、`Node`、自身のユーティリティクラスター（Basic、Identify、Power Configuration）のサーバー、`OnOffClient` と `LevelClient` を実行します。

各ホストは、自身が送信および受信するものだけを得ます。仕様の他のクラスターは、デバイスの記述にはまったく含まれません。

別のクラスターの型を使うクラスターは、そのクラスターのプロジェクトを拡張します：

- Pulse Width Modulation は Level Control を拡張します。そのコマンドが Level Control のコマンドだからです。
- IAS ACE は、ゾーンタイプとゾーンステータスのために IAS Zone を拡張します。

<a id="check-the-description"></a>
## 記述をチェックする

AdHocAgent は、記述からコードを生成するたびに記述をチェックします。この記述のすべてのプロジェクトは、エラーも警告もなくこのチェックに合格します：コア、個別にチェックした 101 クラスター、デバイス、例、`ZigbeeAll`。

AdHocAgent は番号テーブルを書き込みます：各ファイルの先頭にある `/** packs … */` コメントです。これらのテーブルは記述の一部です。テーブルはワイヤー ID を安定に保つため、これらのプロジェクトからビルドしたすべてのデバイスが、pack に同じ ID を与えます。AdHocAgent は、記述のファイルに対して実行するたびにテーブルを更新します。

> [!WARNING]
> 番号テーブルはバージョン管理下に置きます。テーブルが失われると、AdHocAgent は新しいワイヤー ID を与え、新しいデバイスは古いデバイスを理解しません。

<a id="how-zigbee-maps-onto-adhoc"></a>
## Zigbee から AdHoc への対応付け

| Zigbee | AdHoc |
|:--|:--|
| 任意のデバイスのスタック：コーディネーターとトラストセンター、ルーター、エンドデバイス | 10 言語すべてのホスト `Node`。役割は、Zigbee スタックと同様に値 `LogicalType` です。NWK、APS、ZDP、TLV は `Node` の本体にあるため、それらを持つのは `Node` だけです |
| 隣接ノード間の IEEE 802.15.4 の 1 ホップ | `Link : Connects<Node, Node>`：NWK コマンド |
| ルーターを経由するエンドツーエンドの配信 | 65 536 個のトンネルと、ネットワークアドレスと同じ幅の 16 ビットのトンネル ID を持つ `Mesh : VirtuallyConnects<Node, Node, Node>`。APS セキュリティコマンド（Actor `ApsSecurity`）と ZDP（Actor `DeviceProfile`）を運びます |
| ZCL クラスター | `ZigbeeCore` を拡張するプロジェクト `Zcl<Cluster>` |
| クラスターのサーバー側とクライアント側 | ホスト `<Cluster>Server` と `<Cluster>Client`。その間に `<Cluster>Link : Connects<<Cluster>Client, <Cluster>Server>` があります |
| クラスターのコマンド | それを送信するホストの中の pack：クライアントからサーバーへのコマンドは `<Cluster>Client` に、サーバーからクライアントへのコマンドは `<Cluster>Server` にあります。回線の状態により、各側は自身のコマンドを送信できます |
| 一般コマンド（ZCL 第 2 章） | プロジェクトレベルの `ZclFoundation` の pack。Named Pack Set `ZclGeneralCommands` に含まれ、すべてのクラスター回線上で両方向に送信されます |
| ZCL フレーム制御の方向ビット | フィールドなし：一般コマンドを送信するホストが、その方向を決めます |
| クラスター識別子と属性識別子 | `<Cluster>Server` の中の `Cluster.ID` と `enum Attribute : ushort`。クライアントホストは `_<@<Cluster>Server>` でそれらを得ます。クライアント属性（`ClientAttribute`）は `<Cluster>Client` にあります |
| コマンド識別子 | pack の中の定数 `COMMAND_ID`。ワイヤー ID は AdHoc 自身の ID です |
| 存在ビット、個数、長さ、フレーム制御 | ワイヤーには載りません。存在しないことがあるフィールドは null 許容で、個数付きのリストは制限付きの配列です |
| TLV（Annex I） | `Node.Tlvs` と `Node.GlobalTlvs`、およびそれらを運ぶ pack の省略可能なフィールド |
| トランザクションシーケンス番号（ZDP、ZCL） | ヘッダーフィールド `zdp_transaction` と `zcl_transaction`。127 オクテットのフレームでは、1 オクテットのほうが RPC Actor のアドレスよりコストが小さくなります |
| ZCL フレームの APS アドレス指定：エンドポイント、グループ、プロファイル | ヘッダー `ApsDelivery`。各クラスターは `Modify<ApsDelivery>`（`<Cluster>ApsDelivery`）で自身のコマンドをこれに加え、`ZclHeader` にも同じ方法で加えます |
| 64 ビットの IEEE アドレス、16 ビットのネットワークアドレス、128 ビットの鍵 | TYPEDEF `IeeeAddress`（ulong）、`NwkAddress`（ushort）、`Key128`（UInt128） |

<a id="decisions-taken-in-the-conversion"></a>
### 変換で行った決定

<details>
<summary>10 の決定とその理由</summary>

- **1 つのファイルではなく、複数のプロジェクト。** Zigbee デバイスは、スタックといくつかのクラスターを実装します。コアは 1 つのプロジェクトで、各クラスターはコアを拡張するプロジェクトです。デバイスは自身が持つクラスターを拡張します。名前空間は `org.unirail.Zigbee` です。
- **クラスターは 2 つのホスト。** ZCL はすべてのクラスターにクライアント側とサーバー側を与え、デバイスは片側または両側を持てます。たとえば、照明は On/Off サーバーで、スイッチは On/Off クライアントです。各側はホストなので、デバイスは自身が持つ側だけを生成します。
- **各 pack は、それを送信するホストの中にあります。** 各列挙型と定数セットは、それを所有するホストの中にあります。スタックは `Node` の本体にあるため、クラスターホストはスタックを一切持ちません。クラスターの値セットはそのサーバーホストにあり、`_<@<Cluster>Server>` を通してクライアントに届きます。コアのプロジェクトレベルには、すべてのホストが必要とするものだけがあります。
- **共有される値セットはライブラリにあります。** 複数のクラスターが共有する値セットは、ライブラリプロジェクト（`*.lib.cs`）です。それを使うクラスターが、それを拡張します。OTA ファイル形式のように 1 つのクラスターだけが使う項目は、そのクラスターのサーバーホストにあります。
- クライアントとサーバーの間の**クラスター回線は直接の接続です**。実際のネットワークでは、ZCL フレームはスタックの APS データサービスを通ります。ここでは、トランスポートは、アプリケーションが生成された接続に与えるもの（`External`）です。ヘッダー `ApsDelivery` が、APS フレームのアドレス指定を運びます。
- **RPC ではなく、状態が持続する関数グループ Actor。** Zigbee はリクエストに別のコマンドで応答し、トランザクション番号でそれらを対応付けます。この番号はヘッダーフィールドです。
- コアの番号テーブルでは、**`Mesh` トンネルのワイヤー ID は 127 です**。コアは一般コマンドを決して送信しないため、一般コマンドに ID を与えず、各クラスタープロジェクトが自身で番号を付けます。トンネルが 17 だったときは、クラスタープロジェクトを拡張するプロジェクトで、トンネルと `DefaultResponse` が 1 つの ID で衝突しました。値 127 は、クラスター回線のどの ID（最大 82）よりも大きく、128 より小さい値です。
- **仕様の数値は明示的なままです**：コマンド ID、クラスター ID、属性 ID、ステータスコード。
- **同じ属性を持つクラスターには 1 つのプロジェクト。** Concentration Measurement と Water Content は、多数の ID の下で 1 つの属性レイアウトを持ちます。それぞれが、`enum ClusterId` を持つ 1 つのプロジェクトです。
- **非推奨の項目は残り**、そのコメントには deprecated という語が付いています。ブリッジは実際のネットワークでそれらに出会います。同じ名前で方向ごとに 1 つずつある 2 つの pack（Iso7816 Tunnel `TransferApdu`）は、2 つのホストの 2 つの pack です。

</details>

<a id="departures-from-the-specification"></a>
### 仕様からの逸脱

- **設計上、ワイヤー上で互換性はありません。** 互換性は目的ではありません。Zigbee のワイヤー形式には、IEEE 802.15.4 の PHY と MAC、NWK と APS のフレームヘッダー、フレームカウンターが含まれます。CCM* の補助セキュリティヘッダーと MIC も含まれます。AdHoc は独自のワイヤー形式を生成するため、これらの項目はどれもワイヤーに載りません。番号は、参照用と実際の Zigbee スタックへのブリッジ用に、定数と列挙型として残ります。
- **セキュリティ。** 記述は、NWK フレームと APS フレームの CCM* 暗号化をモデル化しません。AdHoc の変換チェーンの暗号化ステージも付けません。これらのステージにはオペレーティングシステムが必要で、ほとんどの Zigbee デバイスのファームウェアにはオペレーティングシステムがないためです。鍵と鍵交換のコマンド（Transport Key、鍵ネゴシエーション、Verify Key、Confirm Key）は、記述の中のデータです。
- **ルーティング。** ルート検出、ルートレコード、ソースルーティングは、`Link` 上の NWK コマンドです。ルーターはこれらを使って、`Mesh` トンネルの次ホップを選択します。
- **フラグメンテーション、APS 確認応答、重複の拒否**は、AdHoc のトランスポートの仕事です。

<a id="what-is-covered"></a>
### 対象範囲

<details>
<summary>スタックとライブラリの各部分</summary>

| 部分 | 内容 |
|:--|:--|
| NWK（`Node.Nwk`） | Core 3.4 の 15 個のコマンドと、フィールドとしてのその Annex K TLV：ルートリクエストと応答、ネットワークステータス、離脱、ルートレコード、再参加、リンクステータス、ネットワークレポートとネットワーク更新、エンドデバイスタイムアウト、リンク電力デルタ、ネットワークコミッショニング。さらに、フレーム定数、`Nwk.Constants`、NIB 属性 ID、NWK ステータスコードとネットワークステータスコード、セキュリティレベルと鍵識別子（4.5）、R23 の追加部分を含むビーコンリクエストとビーコンペイロード、ヘッダー `NwkHeader`、`Link` の状態 `Neighbours` |
| APS（`Node.Aps`） | APS フレーム定数、ステータス、AIB とトラストセンターポリシーの ID、鍵タイプ。Table 4-31 の 12 個の APS セキュリティコマンド：鍵タイプごとの Transport Key、Request Key、Switch Key、Update Device、Remove Device、Tunnel、Verify Key、Confirm Key、上りと下りの Relay Message。さらに、Annex G の定数と `Mesh` の Actor `ApsSecurity` |
| ZDP（`Node.Zdp`） | ノード記述子、電源記述子、シンプル記述子。R23.2 の 60 個の ZDP リクエスト、レスポンス、アナウンスと、`Security_*` コマンド、R23 のローカル TLV。さらに、ZDO ステータス、ヘッダー `ZdpHeader`、`Mesh` の Actor `DeviceProfile` |
| ZCL 基盤 | 23 個の一般コマンド、データ型、任意の ZCL 値のための `AttributeValue`（配列、セット、構造体を再帰的に）、グローバル属性 |
| ZCL クラスター | ZCL リビジョン 8、第 3〜15 章のすべてのクラスター：クラスター ID、すべての属性 ID（型、アクセス、既定値はコメントに）、フィールドを持つすべてのコマンド、値の列挙型とビットマップ |

</details>

<a id="known-gaps-and-contradictions-in-the-specification"></a>
### 仕様の既知の欠落と矛盾

<details>
<summary>欠落と、仕様が自己矛盾している箇所</summary>

関連する項目のコメントに、これらの箇所が記録されています。主なもの：

- PDF のテキストでは、ZCL リビジョン 8 の一部の属性テーブルが破損しています。一部の既定値は行と一致しないため、記述はそれらを省いています：Thermostat 0x0003 から 0x0009、Door Lock 0x0020 から 0x002B、Pump 0x0013 から 0x0017。
- Core：`trustCenterPolicies` と `allowJoins` は同じ AIB ID 0xAD を持ちます。鍵ネゴシエーションの状態「complete」は、Table 4-36 では 0x02、4.4.9.2.2 では 0x03 です。NWK `UNSUPPORTED_FEATURE` は、3.4.11.3.2 では 0x01、Table 3-61 では 0x02 で、記述はテーブルの値を使います。Mgmt_NWK_Unsolicited_Enhanced_Update_notify は、Table 2-100 では 0x803B、それ自身のセクションでは 0x003B で、記述は 0x803B を使います。
- 記述は次の項目をモデル化しません：
  - NIB テーブル（隣接ノード、ルーティング、アドレスマップ）の内容
  - Analog、Binary、Multistate クラスターのアプリケーション用途テーブル
  - ベンダー用の範囲
  - 一部の Smart Energy ステータスビットマップのビットレイアウト（その属性 ID はあります）
  - Zigbee Direct の鍵記述子（鍵タイプの値だけがあります）
- 非推奨の ZDP コマンドは、クラスター ID（`Node.Zdp.DeprecatedClusterIds`）だけを持ちます。R23.2 はそれらの見出しだけを残しているためです。
- AdHoc は、メンバーが 1 つの列挙型を受け入れません。このため、定義されたビットが 1 つだけのビットマップは、定数または `bool` フィールドです。

</details>

<a id="sources-and-copyright"></a>
## 出典と著作権

| 文書 | バージョン |
|:--|:--|
| Zigbee Specification (Core)、CSA 文書 05-3474-23 | リビジョン 23.2、2025 年 11 月 10 日（Zigbee 4.0） |
| Zigbee Cluster Library Specification、文書 07-5123 | リビジョン 8、2019 年 12 月（最新の公開 ZCL） |

Connectivity Standards Alliance は、2025 年 11 月に Zigbee 4.0 を発表しました。Zigbee 4.0 は、Core R23.2 に Base Device Behavior 3.1、Device Type Library 1.0、Zigbee Direct 1.1 を合わせたものです。Base Device Behavior は、コミッショニングの手順やタイムアウトなどの手順の集まりで、フレームではありません。Device Type Library は、デバイスタイプが持つ必要があるクラスターを示します。この 2 つの文書はフレームを追加しないため、変換にはこれらを含めていません。

両方の文書の公式の入手元は、CSA のダウンロードフォームです：<https://csa-iot.org/developer-resource/specifications-download-request/>。

**著作権。** 仕様の著作権は Connectivity Standards Alliance にあります。コメントは独自の言葉で書いた短い説明で、セクションへの参照を含みます。コメントは仕様のテキストのコピーではありません。識別子、番号、テーブルのデータは仕様のとおりです。コメントは仕様と合わせて読みます。
