[English](README.md) | [简体中文](README.zh-CN.md) | [日本語](README.ja-JP.md) | 한국어

<a id="zigbee-in-adhoc"></a>
# AdHoc의 Zigbee

**AdHoc 명세로 작성한 Zigbee 4.0 스택과 Zigbee Cluster Library 전체. 이 명세에서 AdHoc은 사용자가 선택한 언어(C, C++, Rust, Java, C#, TypeScript, Go, Swift, Dart, Python)로 장치, 게이트웨이, 앱의 코드를 생성합니다.**

이 프로젝트는 두 가지를 보여 줍니다. 첫째, AdHoc은 범용 프로토콜을 만들 수 있으며, 여기서 이 프로토콜은 클러스터 단위로 옮긴 Zigbee입니다. 둘째, 제품에는 범용 프로토콜이 필요하지 않은 경우가 많고, AdHoc은 작업에 맞는 더 작은 프로토콜을 만듭니다.

- **클러스터 101개**: Zigbee Cluster Library 전체, 리비전 8, 3~15장. 각 클러스터는 별도의 프로젝트입니다.
- Zigbee Core R23.2의 **전체 스택**: NWK, APS, ZDP, Annex I의 TLV.
- **C# 약 31 000줄.** 각 pack, 필드, 열거형 멤버, 상수에는 사양에서 해당 섹션을 가리키는 주석이 있습니다.
- **명세 하나에서 언어 열 개**: 운영 체제 없는 마이크로컨트롤러의 C, C++, Rust, 그리고 컴퓨터의 Java, C#, TypeScript, Go, Swift, Dart, Python.
- **오류도 경고도 없습니다.** AdHocAgent는 모든 프로젝트를 받아들입니다: 코어, 각 클러스터 단독, 장치, 예제, 모든 클러스터 전체.

**목차:** [두 가지 이념](#two-ideologies-of-a-protocol) · [온도계 하나](#one-thermometer-two-protocols) · [두 경우 모두](#adhoc-covers-both-cases) · [두 세계](#two-worlds-one-description) · [MQTT 없이](#no-mqtt-your-own-broker-in-half-an-hour) · [어떤 프로토콜](#which-protocol-for-which-case) · [구성](#how-the-description-is-organized) · [장치 기술](#describe-a-device) · [매핑](#how-zigbee-maps-onto-adhoc) · [출처](#sources-and-copyright)

<a id="two-ideologies-of-a-protocol"></a>
## 프로토콜의 두 가지 이념

Zigbee는 **범용 프로토콜 하나**입니다. 모든 벤더의 모든 장치를 위한 설계 하나입니다. AdHoc은 **프로토콜을 만드는 범용 도구**이며, 두 경우를 모두 다룹니다:

- 그것이 목표일 때는 **일반화된 프로토콜**. 이 프로젝트가 그 방법을 보여 줍니다: Zigbee의 모든 개념을 AdHoc으로 표현합니다.
- 구체적인 프로젝트 하나를 위한 **특화된 프로토콜**. 이 프로토콜에는 그 프로젝트가 쓰지 않는 것이 하나도 없습니다. AdHoc이라는 이름은 이 경우에서 왔습니다. 구체적인 제품에는 이 경우가 더 나은 결과를 줍니다.

**Zigbee: 모든 경우를 위한 프로토콜 하나.** Zigbee는 개방된 시장을 위해 작성되었습니다. 장치는 누구의 게이트웨이, 스위치, 앱을 만날지 모릅니다. 이 때문에 프로토콜은 낯선 상대가 장치를 이해하는 데 필요한 모든 것을 운반합니다:

- 모든 보고에 들어가는 속성 식별자와 데이터 타입 태그
- 모든 프레임에 들어가는 프로파일, 엔드포인트, 클러스터 식별자
- 런타임 탐색: Discover Attributes, Discover Commands, Simple Descriptor
- 모든 제품이 구현해야 하는 필수 클러스터(Basic, Identify)와 장치 유형
- 어떤 클러스터의 어떤 속성이든 읽고, 쓰고, 구성하고, 보고하는 포괄적인 방법 하나

가장 작은 센서까지 모든 장치가 이 메커니즘을 갖고 다닙니다.

**AdHoc: 프로젝트 하나를 위한 프로토콜.** *Ad hoc*은 “이 목적을 위한”이라는 뜻입니다. 프로토콜은 구체적인 프로젝트 빌드의 일부입니다. AdHoc은 모든 참여자를 명세 하나에서 생성하므로, 각 쪽은 컴파일 시점에 다른 쪽의 pack을 압니다. 프로토콜은 프로젝트가 하는 일만 운반합니다. 값이 무엇인지 알려 주는 식별자도, 타입 태그도, 탐색도, 아무도 보내지 않는 pack도 없습니다. 장치는 자신이 보내고 받는 pack의 코드만 실행합니다.

차이는 **피어를 알게 되는 시점**입니다. Zigbee는 이 지식을 프레임과 런타임으로 옮깁니다. AdHoc은 이 지식을 명세와 컴파일 시점으로 옮깁니다.

<a id="one-thermometer-two-protocols"></a>
## 온도계 하나, 프로토콜 둘

![가로 막대 두 개가 온도 보고 한 번을 비교합니다. 위쪽 막대는 Zigbee입니다: 무선 구간에서 53옥텟. 앞부분은 순서대로 MAC 헤더(9), NWK 헤더(8), 보조 보안 헤더(14), APS 헤더(8)입니다. 다음 부분은 ZCL 헤더(3), 속성 ID와 데이터 타입(3), 값(2), MIC(4), CRC(2)입니다. 파란색인 값을 빼고 모든 부분은 빨간색입니다. 아래쪽 막대는 AdHoc입니다: 3바이트, 즉 와이어 ID(1)와 값(2), 그리고 사용하는 링크의 프레임. 캡션은 Zigbee에서 53옥텟 중 2옥텟만 온도라고 말합니다.](docs/img/readme-thermometer.ko-KR.svg)

<a id="the-thermometer-in-zigbee"></a>
### Zigbee의 온도계

온도 센서는 16비트 값을 일반 명령 Report Attributes(ZCL 2.5.11)로 보냅니다. 무선 구간에서 보고 하나는 53옥텟이며, 그중 2옥텟만 온도입니다. PHY는 길이를 위해 옥텟 하나를 더 붙입니다.

<details>
<summary>53옥텟의 내역</summary>

| 부분 | 옥텟 | 출처 |
|:--|--:|:--|
| ZCL 페이로드: 속성 ID 2, 데이터 타입 1, 값 2 | 5 | ZCL 2.5.11.1 |
| ZCL 헤더: 프레임 제어, 트랜잭션 번호, 명령 ID | 3 | ZCL Figure 2-2 |
| APS 헤더: 프레임 제어, 엔드포인트, 클러스터 ID, 프로파일 ID, 카운터 | 8 | Core Figure 2-3 |
| NWK 헤더: 프레임 제어, 주소, 반경, 시퀀스 번호 | 8 | Core Figure 3-4 |
| NWK 보조 보안 헤더 | 14 | Core Figure 4-24, Table 4-40 |
| NWK MIC(보안 수준 5, ENC-MIC-32) | 4 | Core 4.5.1.1.1, Table 4-40 |
| IEEE 802.15.4 MAC 헤더(9)와 CRC(2) | 11 | Core Table 4-40 |
| **합계** | **53** | |

</details>

네트워크 계층 위에서 ZCL 헤더, APS 헤더, 페이로드는 16옥텟입니다. 16옥텟 중 2옥텟만 값입니다. 나머지 14옥텟은 낯선 상대에게 프로파일, 엔드포인트, 클러스터, 속성, 데이터 타입을 알려 줍니다.

장치는 Basic 클러스터와 Identify 클러스터도 구현합니다. 장치는 Read Attributes, Configure Reporting, Discover Attributes, Default Response에 응답하고, Base Device Behavior의 커미셔닝을 거칩니다. 이 작업의 대부분은 피어를 모르기 때문에 존재합니다.

<a id="the-thermometer-in-adhoc"></a>
### AdHoc의 온도계

`examples/Thermometer.cs` 파일은 같은 제품을 AdHoc 방식으로 기술합니다:

```csharp
/**
<see cref='InC'/>+-
*/
struct Sensor : Host {              // 온도계: C로 된 펌웨어
    public class Reading { [MinMax(-4_000, 12_500)] short centi_celsius; }
}
/**
<see cref='InCS'/>+-
<see cref='InJAVA'/>+-
<see cref='InTS'/>+-
*/
struct Hub : Host {                 // 허브: C#, Java, TypeScript
    public class Interval { [MinMax(10, 3_600)] ushort seconds; }
}
interface Link : Connects<Sensor, Hub> {
    [l____________<Sensor.Reading>]
    [____________r<Hub.Interval>]
    struct Live { }
}
```

호스트의 문서 주석에 있는 언어 마커가 그 호스트의 언어를 선택합니다. 여기서 생성기는 `Sensor`를 C로, `Hub`를 C#, Java, TypeScript로 만듭니다. 호스트의 언어는 하나일 수도 있고 여러 개일 수도 있습니다. 허브를 다른 언어로 옮기려면 마커를 바꾸고 다시 생성하세요.

**모든 호스트는 와이어에서 서로를 이해합니다.** 각 pack의 바이트는 명세가 정하고, 언어는 이를 바꾸지 않습니다. C 펌웨어가 보내는 `Reading`은 Java나 TypeScript로 된 허브가 읽는 바이트와 같습니다. 어댑터도, pack의 두 번째 정의도 작성하지 않습니다. 허브의 언어가 바뀌어도 센서 펌웨어는 그대로입니다.

보고 하나는 pack의 와이어 ID(1바이트)와 값(2바이트)입니다. 사용하는 링크가 자체 프레임을 붙입니다. 펌웨어에는 정확히 pack 두 개의 코드가 있습니다.

컴파일러는 양쪽에서 값이 100분의 1도 단위의 부호 있는 16비트 온도인지 검사합니다. 런타임에 이 검사를 하는 데이터 타입 태그는 없습니다. 나중에 제품에 습도가 필요하면 명세에 필드나 pack을 추가하고 양쪽을 다시 생성하세요. 번호 테이블은 기존 pack의 와이어 ID를 유지합니다.

<a id="the-thermometer-in-this-project"></a>
### 이 프로젝트의 온도계

`devices/TemperatureSensor.cs` 파일은 Zigbee 방식을 AdHoc으로 작성합니다. 온도는 여전히 `ZclFoundation.ReportAttributes` pack에 담겨 이동합니다:

- 이 pack에는 `AttributeReport` 배열이 있습니다. 각 항목에는 속성 ID와 포괄적인 `AttributeValue`가 있습니다: 데이터 타입 태그, 그리고 일곱 가지 표현 중 하나(배열과 구조체에서는 재귀적).
- 헤더 `ApsDelivery`(엔드포인트, 그룹, 프로파일)와 `ZclHeader`(트랜잭션 번호)가 함께 갑니다.
- 모든 클러스터 링크는 일반 명령 23개를 모두 운반합니다. 그 결과 모든 클러스터 호스트에 이 명령 모두의 코드가 있습니다.

변환은 Zigbee의 범용성을 유지하며, 그와 함께 비용도 유지합니다.

<a id="adhoc-covers-both-cases"></a>
## 두 경우를 모두 다루는 AdHoc

**그것이 목표일 때는 일반화된 프로토콜.** 이 프로젝트가 그런 프로토콜입니다: Zigbee 사양으로 AdHoc에서 만든, Zigbee와 같은 범용 프로토콜입니다. 실제 Zigbee 장치와의 와이어 호환성은 목표가 아닙니다. 요점은 범용 방식이 누구에게나 열려 있다는 것입니다.

컨트롤러, 센서, 스위치를 만드는 제조사가 자사 장치를 위한 Zigbee 같은 세계를 원한다고 생각해 보세요. 이 세계에는 공통 코어, 클러스터, 클라이언트 쪽과 서버 쪽, 속성, 탐색이 있습니다. AdHoc으로 제조사는 이 세계를 하룻저녁에 만듭니다:

- 명세가 표준입니다.
- AdHocAgent가 명세를 검사하고, 생성기가 언어 열 개로 코드를 만듭니다.
- 새 장치 유형은 그 장치의 클러스터를 확장하는 새 프로젝트입니다.

**그런 목표가 없을 때는 특화된 프로토콜.** 그러면 AdHoc은 반대 방향으로 돕습니다: `examples/Thermometer.cs`에서처럼 작업에 맞는 프로토콜을 만듭니다. 구체적인 제품에는 이것이 더 나은 결과입니다. 일반화된 프로토콜은 사용자 자신의 세계에서도 Zigbee에서와 같은 비용이 듭니다:

- 식별자와 타입 태그가 모든 값과 함께 와이어로 나갑니다.
- 값은 포괄적인 컨테이너를 거치고, 검사는 컴파일 시점이 아니라 런타임에 일어납니다.
- 장치에 필요하든 아니든, 모든 링크가 일반 명령과 그 코드를 운반합니다.
- 의미를 유지하는 것은 pack의 타입이 아니라 주석과 열거형 값입니다.
- 프로토콜은 제품이 결코 만나지 않는 피어를 위해 비용을 치릅니다.

**선택은 사용자의 몫이며, 두 경우 모두 도구는 같습니다.**

이 시연이 주는 것:

- **개념이 매핑된다는 것을 보여 줍니다.** 클러스터는 프로젝트이고, 그 두 쪽은 호스트입니다. 명령은 그 명령을 보내는 호스트 안의 pack입니다. 속성과 값 집합은 열거형입니다. 장치는 자신이 가진 클러스터를 확장하는 프로젝트입니다.
- AdHoc에서 **사용자 자신의 범용 세계를 구성하는 방법을 보여 줍니다**: 코어 프로젝트 하나와 기능마다 프로젝트 하나. 각 장치는 여전히 자신이 쓰는 것만 생성합니다.
- **Zigbee 의미 체계의 카탈로그입니다**: 식별자, 범위, 단위, 동작. 같은 분야의 제품을 위해 좁은 프로토콜을 설계할 때 사용하세요.
- 실제 Zigbee 네트워크로 가는 **브리지의 출발점입니다**. 그런 브리지에는 이 번호가 필요합니다.

<a id="two-worlds-one-description"></a>
## 두 세계, 명세 하나

AdHoc은 두 세계를 연결합니다: **마이크로컨트롤러**와 **큰 컴퓨터**. AdHoc은 명세 하나에서 두 세계 모두를 위한 코드를 똑같이 잘 생성합니다. 연결의 양 끝이 같은 파일에서 나오므로, 양 끝은 항상 일치합니다.

**마이크로컨트롤러.** C, C++, Rust 호스트는 운영 체제가 없는 칩(Cortex-M, `no_std`)에서 실행됩니다.

- 런타임 라이브러리는 직렬화 코어를 네트워크 부분과 분리해 둡니다. 소형 호스트는 코어만 가져갑니다.
- 생성된 코드는 `External`을 통해서만 링크에 닿습니다. 이 때문에 대화의 모든 로직이 어떤 링크에서든 실행됩니다: UART, RS-485, 무선, 사용자 자체 스택. 이 로직에는 와이어 ID에 따른 디스패치, Actor, 상태, 역할이 포함됩니다.
- 운영 체제가 없으면 코드는 잠금 없이 스레드 하나에서 실행됩니다. RTOS가 있으면 코드는 RTOS의 잠금을 사용합니다.
- 장치는 자신이 사용하는 것에만 비용을 치릅니다. 장치는 pack에 문자열 필드가 있을 때만 문자열 코드를 받습니다. 장치는 명세가 타이머, 터널, 전달 보장, Actor 인스턴스를 선언할 때만 이것들을 받습니다.

**큰 컴퓨터.** 같은 명세에서 Java, C#, TypeScript, Go, Swift, Dart, Python, 그리고 C, C++, Rust가 나옵니다. 이 호스트는 서버, 게이트웨이, 데스크톱 앱과 모바일 앱, 브라우저, 도구입니다. 런타임 라이브러리에는 자체 전송 계층이 있습니다: TCP, UDP, WebSocket, 릴레이, 호스트를 가로지르는 가상 연결.

`examples/Thermometer.cs` 파일은 열두어 줄로 두 세계를 모두 보여 줍니다. 생성기는 온도계 펌웨어용으로 C로 된 `Sensor`를 만들고, 게이트웨이, 서비스, 앱용으로 C#, Java, TypeScript로 된 `Hub`를 만듭니다. 이 Zigbee 명세에서는 모든 호스트가 언어 열 개를 모두 가집니다. `Node`와 클러스터 호스트는 조명이나 스위치의 펌웨어로 실행되며, 게이트웨이, 클라우드 서비스, 앱으로도 실행됩니다.

**Zigbee에서는 사람들이 두 세계를 따로 만듭니다.** Connectivity Standards Alliance는 코드가 아니라 사양을 공개합니다. 스택은 칩 벤더가 자사 무선 칩용으로 C로 만들어 제공합니다. 컴퓨터는 코디네이터 동글과 그 동글의 직렬 프로토콜을 통해 네트워크에 닿습니다. 컴퓨터 언어용 라이브러리는 별개의 커뮤니티 프로젝트이며, 각 라이브러리는 Cluster Library를 손으로 작성합니다:

- TypeScript로 된 zigbee-herdsman, Zigbee2MQTT의 기반
- Python으로 된 zigpy, Home Assistant ZHA의 기반
- Java로 된 com.zsmartsystems.zigbee, openHAB Zigbee 바인딩의 기반
- C#으로 된 ZigbeeNet, Java 라이브러리를 거의 그대로 이식한 것

각 라이브러리는 작성자에게 필요했던 클러스터와 동글을 다룹니다. 각 라이브러리에는 자체 API가 있으며, 어느 라이브러리도 장치에서 실행되지 않습니다. AdHoc에서는 컴퓨터와 마이크로컨트롤러가 명세 하나의 호스트입니다. 둘 사이의 pack은 양쪽에서 같은 pack입니다. 새 언어나 새 클러스터는 새 라이브러리가 아니라 생성기를 한 번 더 실행하는 일입니다.

<a id="no-mqtt-your-own-broker-in-half-an-hour"></a>
## MQTT 없이: 30분 만에 만드는 자체 브로커

![두 줄이 센서에서 앱까지 측정값 하나가 가는 경로를 비교합니다. 위쪽 줄은 가정의 전형적인 Zigbee 설치이며, 상자가 여섯 개 있습니다. 처음 세 상자는 C로 된 칩 벤더 스택을 가진 센서, 코디네이터 동글, TypeScript로 된 zigbee-herdsman입니다. 마지막 세 상자는 브리지 Zigbee2MQTT, MQTT 브로커, 앱입니다. 상자 사이의 화살표에는 레이블이 있습니다: Zigbee 무선, 동글의 직렬 프로토콜, API, JSON을 실은 MQTT, 다시 JSON을 실은 MQTT. 빨간 캡션은 이렇게 말합니다: 프로토콜 다섯 개, 단계마다 변환. 아래쪽 줄은 AdHoc이며, 상자가 세 개 있습니다: C로 된 장치, C#으로 된 브로커, TypeScript와 Java로 된 앱. 두 화살표 모두 레이블이 같습니다: 같은 타입의 pack. 아래쪽 줄 위에 상자가 하나 있습니다: PubSub.cs, 명세 하나. 생성이라는 레이블이 붙은 노란 점선이 이 상자에서 세 상자 모두로 갑니다.](docs/img/readme-chain.ko-KR.svg)

두 세계가 통신하는 데 필요한 모든 것은 AdHoc이 생성하거나 런타임 라이브러리에 들어 있습니다. 여기에는 pack과 그 직렬화, 디스패치, 상태 머신, 그리고 사람들이 보통 메시지 브로커를 추가해서 얻는 서비스도 포함됩니다:

| 필요한 것 | AdHoc이 주는 것 |
|:--|:--|
| 링크를 잃은 뒤에도 구독과 함께 이어지는 세션 | `[Resumable(seconds)]`: 세션은 Actor와 상태를 가진 채 일시 중단되고, 피어가 세션을 되찾습니다([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#keeping-a-session-across-a-lost-connection)) |
| 링크를 잃어도 한 번, 순서대로 하는 전달 | `Resumable<HOST, PACKS>`: 보내는 쪽은 저널을 유지하고, 수신기가 받지 못한 것을 링크가 끊긴 바이트부터 다시 보냅니다. pack에는 추가 바이트가 붙지 않습니다([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#guaranteed-delivery)) |
| UDP에서도 같은 것 | `[UDP(seconds)]`: 모든 pack의 전달이 양방향으로 보장되며, `[UDP<…>]` 특성은 스냅숏을 생략합니다([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#udp-connections)) |
| 토픽별 구독자 | `[Grouped]` Actor: 호스트는 모든 연결의 인스턴스를 그룹으로 유지합니다([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#actors-of-many-connections-grouped)) |
| 받은 메시지의 팬아웃 | `Broadcaster`: 호스트는 받은 바이트를 한 번 캡처해 각 구독자의 큐에 넣으며, 두 번째 직렬화는 없습니다([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#broadcast-of-a-received-pack-the-bytes-captured-once)) |
| 누가 게시하고 누가 구독하는지에 대한 제어 | 역할과 권한([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#roles-and-rights)) |
| 게이트웨이 뒤의 장치 | 가상 연결과 릴레이([매뉴얼](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.ko-KR.md#virtual-connections-and-relays)) |

이 때문에 별도의 브로커 프로토콜이 필요하지 않습니다. 가정의 전형적인 Zigbee 설치에는 단계가 많습니다. 측정값은 장치에서 무선으로 코디네이터 동글에 가고, 이어서 호스트 라이브러리와 Zigbee2MQTT 같은 브리지로 갑니다. 그다음 측정값은 문자열 토픽과 JSON 페이로드를 쓰는 MQTT 브로커로 가고, 그다음 앱으로 갑니다. 각 단계에는 자체 프로토콜과 변환이 있습니다. AdHoc에서는 장치, 브로커, 앱이 명세 하나의 호스트이며, 같은 타입의 pack이 끝까지 그대로 갑니다.

**30분 만에 만드는 자체 MQTT.** `examples/PubSub.cs` 파일은 약 120줄의 게시/구독 브로커이며, 그 대부분은 주석입니다:

- C로 된 장치가 측정값을 게시합니다.
- C#으로 된 브로커가 토픽별 구독을 유지하고 각 측정값을 그 구독자에게 보냅니다.
- TypeScript와 Java로 된 앱이 구독합니다.
- 세션은 링크를 잃은 뒤에도 이어지고, Subscribe pack과 Unsubscribe pack은 전달이 보장됩니다.

브로커의 중심은 연결 하나입니다:

```csharp
[Resumable(60 * 60)]                         // 앱의 세션은 앱을 한 시간 동안 기다림
interface AppToBroker : Connects<App, Broker> {
    // Subscribe와 Unsubscribe는 링크를 잃어도 한 번, 순서대로 도착함
    interface Subscriptions : Resumable<App, (App.Subscribe, App.Unsubscribe)> {
        int resumable_megabytes => 1;
    }

    [Grouped]                                // 브로커는 모든 앱의 구독을 그룹으로 유지함
    interface Subscription : Actor {
        int Actor.MaxActiveInstances => 64;  // 앱마다 토픽 최대 64개

        [L____________<Live, App.Subscribe>]
        struct Start { }

        [____________r<Device.Reading>]      // 브로커가 토픽의 측정값을 보냄
        [L____________<End, App.Unsubscribe>]
        struct Live { }
    }
}
```

MQTT와 달리 페이로드는 불투명한 바이트 집합이 아닙니다. 측정값은 타입이 지정된 pack이며, 컴파일러가 모든 언어에서 이 pack을 검사합니다.

> [!NOTE]
> 구독자로의 팬아웃은 최선 노력 방식입니다. 큐가 가득 찬 구독자는 메시지를 놓칩니다. 손실이 중요하다면 명세에서 브로커로 들어가는 구간을 전달 보장 구간으로 만들 수 있습니다. 전달 보장 구간은 보내는 쪽에 최소 1 MB의 저널을 유지합니다. 이 때문에 소형 칩은 보통 pack을 보내고, 다음 측정값이 잃어버린 측정값을 대신합니다.

<a id="strengths-and-weaknesses"></a>
## 강점과 약점

| | Zigbee: 범용 프로토콜 하나 | AdHoc으로 만든 특화된 프로토콜 |
|:--|:--|:--|
| 피어가 누구인가 | 어느 벤더의 누구든, 런타임까지 알 수 없음 | 명세 하나의 호스트, 빌드 시점에 알려짐 |
| 상호 운용성 | 벤더 간, 인증을 통해 | 명세 하나의 모든 호스트 사이: 제품 하나, 또는 벤더 하나의 장치 제품군 전체 |
| 프레임이 운반하는 것 | 데이터, 그리고 낯선 상대가 데이터를 읽는 데 필요한 것: ID, 타입, 프로파일, 엔드포인트 | 데이터와 와이어 ID |
| 장치의 코드 | 스택, 필수 클러스터, 포괄적인 속성 처리, 커미셔닝 | 장치가 보내고 받는 pack만 |
| 타입 검사 | 런타임에, 데이터 타입 태그로 | 컴파일 시점에, 양쪽에서 |
| 탐색과 협상 | 기본 제공, 필수 | 필요 없음: 명세가 곧 합의 |
| 프로토콜 변경 | 표준화 기구를 통해, 새 속성, 클러스터 리비전, 하위 호환성 규칙과 함께 | 명세를 수정하고 다시 생성, 번호 테이블이 와이어 ID를 유지 |
| 전송 계층 | 자체 무선 스택: IEEE 802.15.4, 메시 라우팅, 네트워크 보안 | 프로젝트의 어떤 전송 계층이든: 소켓, UART, 무선, 그리고 여러 홉을 위한 릴레이와 가상 연결 |
| 언어와 플랫폼 | 무선 칩의 스택, 그리고 코디네이터와 벤더 SDK를 통한 컴퓨터 | 명세 하나에서 언어 열 개: 운영 체제 없는 마이크로컨트롤러의 C, C++, Rust, 그리고 컴퓨터의 Java, C#, TypeScript, Go, Swift, Dart, Python |
| 생태계 | 큼: 인증된 제품, 게이트웨이, 도구 | 사용자 자신의 것: 명세가 사용자의 표준 |
| 설계 작업 | 라이브러리에서 클러스터와 장치 유형을 선택 | pack을 직접 설계, 표준의 라이브러리는 참고 자료로 사용 |

<a id="which-protocol-for-which-case"></a>
## 경우별 프로토콜 선택

- 실제 **Zigbee**: 제품이 사용자가 제어하지 않는 장치, 게이트웨이, 앱과 함께 동작해야 할 때. 예를 들면 인증된 어떤 허브에든 가입해야 하는 조명, 또는 기존 생태계를 위한 센서입니다.
- **AdHoc, 특화된 프로토콜**: 사용자가 모든 끝을 제어할 때. 사용자의 센서와 허브, 사용자의 장치와 앱, 사용자 생산 라인의 기계가 그런 경우입니다. 그러면 범용성은 비용일 뿐입니다. 작업에 맞는 프로토콜은 더 작고, 바꾸기 쉬우며, 컴파일러가 검사합니다.
- **AdHoc, 사용자 자신의 세계에서 범용**: 벤더가 자사 장치 제품군이 자체 “Zigbee”로서 함께 동작하기를 원할 때. 이 명세처럼 공통 코어와 기능마다 프로젝트 하나를 사용하세요. 이 세계는 하룻저녁에 만들 수 있으며, 각 장치는 여전히 자신이 쓰는 것만 생성합니다. 그렇더라도 각 기능은 작업이 허용하는 만큼 좁게 유지하세요.
- **브리지**: 두 세계가 만날 때. 제품 안에는 특화된 AdHoc 프로토콜이 있고, 바깥으로는 Zigbee를 말하는 게이트웨이가 있습니다. 이 프로젝트의 Zigbee 의미 체계가 거기에서 도움이 됩니다.

<a id="how-the-description-is-organized"></a>
## 명세의 구성

![세 층으로 나타낸 명세. 맨 위에는 ZigbeeCore 프로젝트가 있습니다. 이 프로젝트의 호스트 Node에는 NWK, APS, ZDP, TLV가 있습니다. 이 프로젝트에는 연결 Link와 Mesh, ZCL 기반도 있습니다. 가운데 층은 ZclBasic, ZclIdentify, ZclOnOff, ZclLevel 같은 클러스터 프로젝트와, 클러스터 101개 전체를 나타내는 상자 하나를 보여 줍니다. 각 클러스터 상자에는 호스트 두 개, Server와 Client가 있습니다. 확장이라는 레이블이 붙은 화살표가 클러스터에서 ZigbeeCore로 올라갑니다. 맨 아래 층은 장치 프로젝트를 보여 줍니다: DimmableLight, DimmerSwitch, TemperatureSensor, 그리고 클러스터 101개를 모두 가진 게이트웨이용 ZigbeeAll. 장치에서 나온 선은 선 하나로 모이고, 그 선에서 화살표가 클러스터로 올라가며, 레이블은 이렇습니다: 각 장치는 자신이 가진 클러스터를 확장합니다. 아래쪽의 노란 메모는 이렇게 말합니다: 각 호스트는 자신이 쓰는 pack, 열거형, 상수만 받습니다.](docs/img/readme-layers.ko-KR.svg)

명세는 Zigbee 장치와 같은 구조를 가집니다: 모든 장치가 가진 코어 하나와, 클러스터마다 프로젝트 하나. 장치 명세는 그 장치의 클러스터 프로젝트를 확장합니다. 그러면 AdHoc은 각 호스트에 그 호스트가 쓰는 pack, 열거형, 상수만 줍니다.

| 파일 | 프로젝트 | 내용 |
|:--|:--|:--|
| `ZigbeeCore.cs` | `ZigbeeCore` | 스택을 가진 호스트 `Node`(본문에 NWK, APS, ZDP, Annex I의 TLV), 그리고 연결 `Link`와 `Mesh`. 프로젝트 수준에는: 모든 호스트에 필요한 타입(주소, 키, `ZclStatus`, ZCL 데이터 타입)과 ZCL 기반(2장: 일반 명령, 헤더) |
| `clusters/<NN-Chapter>/<Cluster>.cs` | `Zcl<Cluster> : ZigbeeCore` | ZCL 클러스터 하나: 호스트 `<Cluster>Server`와 `<Cluster>Client`, 그리고 연결 `<Cluster>Link`. 클러스터는 101개이며, ZCL 3~15장입니다 |
| `clusters/<NN-Chapter>/<Name>.lib.cs` | `Zcl<Name> : ZigbeeCore` | 여러 클러스터가 공유하는 값 집합이며, 호스트도 연결도 없습니다. 이 값 집합을 쓰는 클러스터가 이를 확장합니다: `BasicIo`, `LightSensor`, `SmartEnergyUnits` |
| `clusters/<NN-Chapter>/README.md` | | 해당 장: 그 장의 클러스터가 무엇을 위한 것인지, 변환이 이 클러스터를 어떻게 매핑하는지 |
| `devices/*.cs` | 예: `DimmableLight : ZclBasic, ZclIdentify, …` | 예제 장치: 제품은 자신이 가진 클러스터를 가져옵니다 |
| `examples/Thermometer.cs` | `Thermometer` | 비교를 위한 AdHoc 방식: 온도계와 그 허브, pack 두 개, 아무것도 확장하지 않음 |
| `examples/PubSub.cs` | `PubSub` | 사용자 자체 게시/구독 브로커: C로 된 장치, C#으로 된 브로커, TypeScript와 Java로 된 앱, 그리고 세션, 전달이 보장된 구독, 팬아웃 |
| `ZigbeeAll.cs` | `ZigbeeAll : Zcl…`(101개 전부) | 모든 클러스터 전체: 게이트웨이용, 그리고 전체 명세를 한 번의 실행으로 검사하기 위한 것 |

명세는 약 31 000줄입니다: 코어에 4 700줄, 클러스터에 26 500줄.

<a id="describe-a-device"></a>
## 장치 기술하기

장치 명세는 그 장치의 클러스터 프로젝트를 확장하는 프로젝트입니다:

```csharp
public interface DimmableLight : ZclBasic, ZclIdentify, ZclGroups, ZclScenes, ZclOnOff, ZclLevel { }
```

조명의 펌웨어는 조명이 실행하는 호스트에서 나옵니다: `Node`, `BasicServer`, `IdentifyServer`, `GroupsServer`, `ScenesServer`, `OnOffServer`, `LevelServer`.

조명을 제어하는 스위치는 `devices/DimmerSwitch.cs` 파일입니다. 이 스위치는 `Node`, 자신의 유틸리티 클러스터(Basic, Identify, Power Configuration)의 서버, 그리고 `OnOffClient`와 `LevelClient`를 실행합니다.

각 호스트는 자신이 보내고 받는 것만 받습니다. 사양의 다른 클러스터는 장치의 명세에 전혀 들어 있지 않습니다.

다른 클러스터의 타입을 쓰는 클러스터는 그 클러스터의 프로젝트를 확장합니다:

- Pulse Width Modulation은 Level Control을 확장합니다. Pulse Width Modulation의 명령이 Level Control의 명령이기 때문입니다.
- IAS ACE는 존 유형과 존 상태 때문에 IAS Zone을 확장합니다.

<a id="check-the-description"></a>
## 명세 검사하기

AdHocAgent는 명세에서 코드를 생성할 때마다 명세를 검사합니다. 이 명세의 모든 프로젝트는 오류와 경고 없이 이 검사를 통과합니다: 코어, 하나씩 검사한 101개 클러스터, 장치, 예제, `ZigbeeAll`.

AdHocAgent는 번호 테이블을 씁니다: 각 파일 맨 위의 `/** packs … */` 주석입니다. 이 테이블은 명세의 일부입니다. 이 테이블은 와이어 ID를 안정적으로 유지하므로, 이 프로젝트로 빌드한 모든 장치는 pack에 같은 ID를 줍니다. AdHocAgent는 명세 파일에서 실행될 때마다 테이블을 업데이트합니다.

> [!WARNING]
> 번호 테이블을 버전 관리에 포함하세요. 테이블을 잃으면 AdHocAgent가 새 와이어 ID를 주고, 새 장치는 기존 장치를 이해하지 못합니다.

<a id="how-zigbee-maps-onto-adhoc"></a>
## Zigbee를 AdHoc에 매핑하는 방식

| Zigbee | AdHoc |
|:--|:--|
| 모든 장치의 스택: 코디네이터와 트러스트 센터, 라우터, 엔드 디바이스 | 언어 열 개 모두로 된 호스트 `Node`. 역할은 Zigbee 스택에서처럼 `LogicalType` 값입니다. NWK, APS, ZDP, TLV는 `Node`의 본문에 있으므로, `Node`만 이것들을 가집니다 |
| 이웃 사이의 IEEE 802.15.4 홉 하나 | `Link : Connects<Node, Node>`: NWK 명령 |
| 라우터를 거치는 종단 간 전달 | 터널 65 536개를 가진 `Mesh : VirtuallyConnects<Node, Node, Node>`, 네트워크 주소만큼 넓은 16비트 터널 ID. 이 연결은 APS 보안 명령(Actor `ApsSecurity`)과 ZDP(Actor `DeviceProfile`)를 운반합니다 |
| ZCL 클러스터 | `ZigbeeCore`를 확장하는 프로젝트 `Zcl<Cluster>` |
| 클러스터의 서버 쪽과 클라이언트 쪽 | 호스트 `<Cluster>Server`와 `<Cluster>Client`, 그리고 그 사이의 `<Cluster>Link : Connects<<Cluster>Client, <Cluster>Server>` |
| 클러스터의 명령 | 그 명령을 보내는 호스트 안의 pack: 클라이언트에서 서버로 가는 명령은 `<Cluster>Client`에, 서버에서 클라이언트로 가는 명령은 `<Cluster>Server`에 있습니다. 링크의 상태는 각 쪽이 자신의 명령을 보내도록 허용합니다 |
| 일반 명령(ZCL 2장) | 프로젝트 수준의 `ZclFoundation` pack, Named Pack Set `ZclGeneralCommands`에 있으며, 모든 클러스터 링크에서 양방향으로 보냅니다 |
| ZCL 프레임 제어의 방향 비트 | 필드 없음: 일반 명령을 보내는 호스트가 그 명령의 방향을 정합니다 |
| 클러스터 식별자와 속성 식별자 | `<Cluster>Server` 안의 `Cluster.ID`와 `enum Attribute : ushort`. 클라이언트 호스트는 `_<@<Cluster>Server>`로 이것들을 받습니다. 클라이언트 속성(`ClientAttribute`)은 `<Cluster>Client`에 있습니다 |
| 명령 식별자 | pack 안의 상수 `COMMAND_ID`. 와이어 ID는 AdHoc 자체 ID입니다 |
| 존재 비트, 개수, 길이, 프레임 제어 | 와이어에 없습니다. 없을 수 있는 필드는 nullable이고, 개수가 붙은 목록은 한도를 가진 배열입니다 |
| TLV(Annex I) | `Node.Tlvs`와 `Node.GlobalTlvs`, 그리고 TLV를 운반하는 pack의 선택적 필드 |
| 트랜잭션 시퀀스 번호(ZDP, ZCL) | 헤더 필드 `zdp_transaction`과 `zcl_transaction`. 127옥텟 프레임에서는 옥텟 하나가 RPC Actor의 주소보다 비용이 적습니다 |
| ZCL 프레임의 APS 주소 지정: 엔드포인트, 그룹, 프로파일 | 헤더 `ApsDelivery`. 각 클러스터는 `Modify<ApsDelivery>`(`<Cluster>ApsDelivery`)로 이 헤더에 자신의 명령을 추가하며, 같은 방식으로 `ZclHeader`에도 추가합니다 |
| 64비트 IEEE 주소, 16비트 네트워크 주소, 128비트 키 | TYPEDEF `IeeeAddress`(ulong), `NwkAddress`(ushort), `Key128`(UInt128) |

<a id="decisions-taken-in-the-conversion"></a>
### 변환에서 내린 결정

<details>
<summary>결정 열 가지와 그 이유</summary>

- **파일 하나가 아니라 프로젝트.** Zigbee 장치는 스택과 일부 클러스터를 구현합니다. 코어는 프로젝트 하나이고, 각 클러스터는 코어를 확장하는 프로젝트입니다. 장치는 자신이 가진 클러스터를 확장합니다. 네임스페이스는 `org.unirail.Zigbee`입니다.
- **클러스터는 호스트 두 개.** ZCL은 모든 클러스터에 클라이언트 쪽과 서버 쪽을 주며, 장치는 한쪽 또는 양쪽을 가질 수 있습니다. 예를 들어 조명은 On/Off 서버이고, 스위치는 On/Off 클라이언트입니다. 각 쪽은 호스트이므로, 장치는 자신이 가진 쪽만 생성합니다.
- **각 pack은 그 pack을 보내는 호스트 안에 있습니다.** 각 열거형과 상수 집합은 그것을 소유한 호스트 안에 있습니다. 스택은 `Node`의 본문에 있으므로 클러스터 호스트에는 스택이 전혀 없습니다. 클러스터의 값 집합은 그 클러스터의 서버 호스트에 있고, `_<@<Cluster>Server>`를 통해 클라이언트에 닿습니다. 코어의 프로젝트 수준에는 모든 호스트에 필요한 것만 있습니다.
- **공유 값 집합은 라이브러리에 있습니다.** 여러 클러스터가 공유하는 값 집합은 라이브러리 프로젝트(`*.lib.cs`)입니다. 이 값 집합을 쓰는 클러스터가 이 프로젝트를 확장합니다. OTA 파일 형식처럼 클러스터 하나만 쓰는 항목은 그 클러스터의 서버 호스트에 있습니다.
- **클러스터 링크는 클라이언트와 서버 사이의 직접 연결입니다.** 실제 네트워크에서는 ZCL 프레임이 스택의 APS 데이터 서비스를 거칩니다. 여기서 전송 계층은 애플리케이션이 생성된 연결에 주는 전송 계층(`External`)입니다. 헤더 `ApsDelivery`가 APS 프레임의 주소 지정을 운반합니다.
- **RPC가 아니라 상태가 유지되는 함수 그룹 Actor.** Zigbee는 요청에 별도의 명령으로 응답하고, 트랜잭션 번호로 요청과 응답을 짝짓습니다. 이 번호는 헤더 필드입니다.
- 코어의 번호 테이블에서 **`Mesh` 터널의 와이어 ID는 127입니다**. 코어는 일반 명령을 보내지 않으므로 일반 명령에 ID를 주지 않으며, 각 클러스터 프로젝트가 직접 번호를 매깁니다. 터널이 17일 때는 클러스터 프로젝트를 확장하는 프로젝트에서 터널과 `DefaultResponse`가 같은 ID에서 만났습니다. 값 127은 클러스터 링크의 모든 ID(최대 82)보다 크고 128보다 작습니다.
- **사양의 숫자 값은 명시적으로 유지합니다**: 명령 ID, 클러스터 ID, 속성 ID, 상태 코드.
- **같은 속성을 가진 클러스터는 프로젝트 하나.** Concentration Measurement와 Water Content는 여러 ID 아래에서 속성 배치 하나를 가집니다. 각각은 `enum ClusterId`를 가진 프로젝트 하나입니다.
- **사용 중단된 항목은 유지하며**, 그 주석에 deprecated라는 단어를 붙입니다. 브리지는 실제 네트워크에서 이 항목을 만납니다. 방향마다 하나씩 같은 이름을 가진 pack 두 개(Iso7816 Tunnel `TransferApdu`)는 두 호스트에 있는 pack 두 개입니다.

</details>

<a id="departures-from-the-specification"></a>
### 사양과 다른 점

- **설계상 와이어 호환이 아닙니다.** 호환성은 목표가 아닙니다. Zigbee의 와이어 형식에는 IEEE 802.15.4 PHY와 MAC, NWK 프레임 헤더와 APS 프레임 헤더, 프레임 카운터가 포함됩니다. 또한 CCM* 보조 보안 헤더와 MIC도 포함됩니다. AdHoc은 자체 와이어 형식을 생성하므로, 이 항목 중 어느 것도 와이어로 나가지 않습니다. 숫자는 참고용으로, 그리고 실제 Zigbee 스택으로 가는 브리지용으로 상수와 열거형으로 남습니다.
- **보안.** 명세는 NWK 프레임과 APS 프레임의 CCM* 암호화를 모델링하지 않습니다. AdHoc 변환 체인의 암호화 단계에는 운영 체제가 필요하지만 대부분의 Zigbee 장치 펌웨어에는 운영 체제가 없으므로, 명세는 이 암호화 단계를 붙이지 않습니다. 키와 키 교환 명령(Transport Key, 키 협상, Verify Key, Confirm Key)은 명세 안의 데이터입니다.
- **라우팅.** 라우트 탐색, 라우트 레코드, 소스 라우팅은 `Link`의 NWK 명령입니다. 라우터는 이 명령으로 `Mesh` 터널의 다음 홉을 선택합니다.
- **단편화, APS 확인 응답, 중복 거부**는 AdHoc 전송 계층이 맡는 일입니다.

<a id="what-is-covered"></a>
### 다루는 범위

<details>
<summary>스택과 라이브러리에서 다루는 부분</summary>

| 부분 | 내용 |
|:--|:--|
| NWK(`Node.Nwk`) | Core 3.4의 명령 15개와 필드로 들어간 Annex K TLV: 라우트 요청과 회신, 네트워크 상태, 탈퇴, 라우트 레코드, 재가입, 링크 상태, 네트워크 보고와 업데이트, 엔드 디바이스 시간 제한, 링크 전력 델타, 네트워크 커미셔닝. 또한 프레임 상수, `Nwk.Constants`, NIB 속성 ID, NWK 상태 코드와 네트워크 상태 코드, 보안 수준과 키 식별자(4.5), 비컨 요청과 R23 부록이 붙은 비컨 페이로드, 헤더 `NwkHeader`, `Link` 상태 `Neighbours` |
| APS(`Node.Aps`) | APS 프레임 상수, 상태, AIB와 트러스트 센터 정책 ID, 키 유형. Table 4-31의 APS 보안 명령 12개: 키 유형별 Transport Key, Request Key, Switch Key, Update Device, Remove Device, Tunnel, Verify Key, Confirm Key, 상향과 하향 Relay Message. 또한 Annex G 상수와 `Mesh` Actor `ApsSecurity` |
| ZDP(`Node.Zdp`) | 노드 디스크립터, 전원 디스크립터, 심플 디스크립터. R23.2의 ZDP 요청, 응답, 알림 60개와 `Security_*` 명령, R23 로컬 TLV. 또한 ZDO 상태, 헤더 `ZdpHeader`, `Mesh` Actor `DeviceProfile` |
| ZCL 기반 | 일반 명령 23개, 데이터 타입, 모든 ZCL 값을 위한 `AttributeValue`(배열, 집합, 구조체, 재귀적으로), 전역 속성 |
| ZCL 클러스터 | ZCL 리비전 8, 3~15장의 모든 클러스터: 클러스터 ID, 모든 속성 ID(타입, 접근, 기본값은 주석에), 필드를 포함한 모든 명령, 값 열거형과 비트맵 |

</details>

<a id="known-gaps-and-contradictions-in-the-specification"></a>
### 사양의 알려진 빈틈과 모순

<details>
<summary>빈틈, 그리고 사양이 스스로 모순되는 곳</summary>

관련 항목의 주석이 이런 곳을 기록합니다. 주요 항목:

- PDF 텍스트에서 ZCL 리비전 8의 일부 속성 표가 손상되어 있습니다. 일부 기본값은 행과 맞지 않으므로, 명세는 이 기본값을 생략합니다: Thermostat 0x0003~0x0009, Door Lock 0x0020~0x002B, Pump 0x0013~0x0017.
- Core: `trustCenterPolicies`와 `allowJoins`는 같은 AIB ID 0xAD를 가집니다. 키 협상 상태 “complete”는 Table 4-36에서는 0x02이고 4.4.9.2.2에서는 0x03입니다. NWK `UNSUPPORTED_FEATURE`는 3.4.11.3.2에서는 0x01이고 Table 3-61에서는 0x02이며, 명세는 표를 따릅니다. Mgmt_NWK_Unsolicited_Enhanced_Update_notify는 Table 2-100에서는 0x803B이고 그 명령 자체의 섹션에서는 0x003B이며, 명세는 0x803B를 사용합니다.
- 명세는 다음 항목을 모델링하지 않습니다:
  - NIB 테이블의 내용(이웃, 라우팅, 주소 맵)
  - Analog, Binary, Multistate 클러스터의 애플리케이션 사용 테이블
  - 벤더용 범위
  - 일부 Smart Energy 상태 비트맵의 비트 배치(속성 ID는 있음)
  - Zigbee Direct의 키 디스크립터(키 유형 값만 있음)
- R23.2가 사용 중단된 ZDP 명령의 제목만 남기므로, 이 명령에는 클러스터 ID(`Node.Zdp.DeprecatedClusterIds`)만 있습니다.
- AdHoc은 멤버가 하나인 열거형을 받아들이지 않습니다. 이 때문에 정의된 비트가 하나뿐인 비트맵은 상수나 `bool` 필드입니다.

</details>

<a id="sources-and-copyright"></a>
## 출처와 저작권

| 문서 | 버전 |
|:--|:--|
| Zigbee Specification (Core), CSA 문서 05-3474-23 | 리비전 23.2, 2025년 11월 10일(Zigbee 4.0) |
| Zigbee Cluster Library Specification, 문서 07-5123 | 리비전 8, 2019년 12월(최신 공개 ZCL) |

Connectivity Standards Alliance는 2025년 11월에 Zigbee 4.0을 발표했습니다. Zigbee 4.0은 Core R23.2에 Base Device Behavior 3.1, Device Type Library 1.0, Zigbee Direct 1.1을 합친 것입니다. Base Device Behavior는 프레임이 아니라, 커미셔닝 단계와 시간 제한 같은 절차의 모음입니다. Device Type Library는 장치 유형이 어떤 클러스터를 가져야 하는지 알려 줍니다. 이 두 문서는 프레임을 추가하지 않으므로, 변환에는 이 두 문서가 포함되지 않습니다.

두 문서의 공식 출처는 CSA의 다운로드 양식입니다: https://csa-iot.org/developer-resource/specifications-download-request/.

**저작권.** 사양의 저작권은 Connectivity Standards Alliance에 있습니다. 주석은 사양을 자체 표현으로 짧게 서술한 것이며, 섹션 참조가 붙어 있습니다. 주석은 사양 텍스트의 사본이 아닙니다. 식별자, 숫자, 표 데이터는 사양과 같습니다. 주석은 사양과 함께 읽으세요.
