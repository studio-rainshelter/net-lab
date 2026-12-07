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
//
//       ⚠ 함정: Console.In은 SyncTextReader라서 ReadLineAsync(token)도 내부적으로는
//       동기 ReadLine()을 호출합니다. 토큰은 "호출 시작 시점"에만 확인되므로,
//       입력 대기 중에 Ctrl+C를 눌러도 Enter가 들어올 때까지 반환되지 않습니다
//       (.NET 10에서 직접 확인: 1초 뒤 취소된 토큰인데 4초 뒤 입력이 와서야 반환).
//       해결 방향: 입력 Task와 "토큰이 취소되면 완료되는 Task"를 Task.WhenAny로
//       경쟁시켜, 취소가 이기면 입력 Task는 버리고 루프를 빠져나오세요.
//       (힌트: Task.Delay(Timeout.Infinite, token) 또는 Task.WaitAsync(token))

static async Task ReceiveLoopAsync(NetworkStream stream, CancellationToken token)
{
    // TODO: 서버 처리 루프와 대칭적으로 구현하세요:
    //   버퍼를 하나 재사용하며 ReadAsync -> n == 0이면 서버가 연결을 닫은 것이므로
    //   종료 -> 받은 만큼(Span<byte> 또는 Memory<byte> 슬라이스)을
    //   Encoding.UTF8.GetString(...)로 디코딩해 콘솔에 출력.
    //
    //   ⚠ 함정: 한글은 UTF-8로 3바이트입니다. TCP는 경계를 보존하지 않으므로
    //   "안"의 3바이트가 두 번의 ReadAsync에 1+2로 쪼개져 올 수 있고, 그때
    //   매번 GetString을 하면 깨진 문자(�)가 출력됩니다. 루프 밖에서
    //   Encoding.UTF8.GetDecoder()로 Decoder를 하나 만들어 재사용하세요 —
    //   Decoder는 아직 완성되지 않은 바이트를 다음 호출까지 기억합니다.
    //   (Decoder.GetChars(ReadOnlySpan<byte>, Span<char>, bool flush) 오버로드 참고)
}
