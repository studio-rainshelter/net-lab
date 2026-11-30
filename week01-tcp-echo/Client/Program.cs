using System.Net.Sockets;

// TODO: 서버와 동일하게 Console.CancelKeyPress -> cts.Cancel()을 배선하세요.
using var cts = new CancellationTokenSource();

// TODO: TcpClient를 생성하고 await client.ConnectAsync(host, port, cts.Token)로
//       서버에 연결하세요.

// TODO: 서버 응답을 계속 읽어 콘솔에 출력하는 백그라운드 Task를 하나 시작하세요
//       (예: var receiveTask = ReceiveLoopAsync(stream, cts.Token);).
//       왜 별도 Task인가: 표준 입력을 기다리는 동안에도 서버가 보낸 데이터를
//       즉시 받아 출력해야 하기 때문입니다 — 하나의 await 루프로는 둘을
//       동시에 할 수 없습니다.

// TODO: 메인 루프에서 Console.In.ReadLineAsync(cts.Token)으로 한 줄씩 입력받아,
//       UTF8로 인코딩한 뒤 개행을 붙여 stream.WriteAsync(...)로 전송하세요.
//       힌트: 동기 Console.ReadLine()은 취소 토큰을 받지 않으므로 이 규칙에서
//       금지된 블로킹 호출입니다.
//       함정: Console.In은 내부적으로 SyncTextReader라서 ReadLineAsync(token)도
//       사실상 동기 ReadLine()을 호출한 뒤 완료된 Task를 돌려줍니다. 즉 토큰은
//       "시작 전"에만 확인되고, 입력 대기 중 Ctrl+C를 눌러도 Enter 전까지
//       깨어나지 않습니다. 왜 중요한가: 종료 신호가 와도 메인 루프가 멈추지
//       않아 graceful shutdown이 깨집니다. 해결 방향: 읽기를 Task.Run으로
//       스레드 풀에 넘기고, 그 Task를 .WaitAsync(cts.Token)로 기다려
//       "기다림"만이라도 취소 가능하게 만드세요.
//       반환값이 null이면 stdin이 닫힌 것(EOF, 예: 파이프 입력 끝)이므로 루프를 끝내세요.

static async Task ReceiveLoopAsync(NetworkStream stream, CancellationToken token)
{
    // TODO: 서버 처리 루프와 대칭적으로 구현하세요:
    //   버퍼를 하나 재사용하며 ReadAsync -> n == 0이면 서버가 연결을 닫은 것이므로
    //   종료 -> 받은 만큼(Span<byte> 또는 Memory<byte> 슬라이스)을
    //   UTF-8로 디코딩해 콘솔에 출력.
    //
    //   함정: 매 청크마다 Encoding.UTF8.GetString(...)을 호출하면, 한글처럼
    //   3바이트짜리 문자가 두 번의 ReadAsync에 걸쳐 쪼개져 도착했을 때 '�'로
    //   깨집니다(TCP는 문자 경계도 모릅니다). 루프 밖에서
    //   Encoding.UTF8.GetDecoder()로 Decoder를 하나 만들고,
    //   decoder.GetChars(ReadOnlySpan<byte>, Span<char>, flush: false)로
    //   디코딩하세요 — Decoder는 미완성 바이트를 다음 호출까지 기억합니다.
    //   (System.Text는 ImplicitUsings에 없으니 using System.Text; 추가)
}
