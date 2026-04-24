using System;

// 1. Giả mạo thư mục Network.Http và các class bên trong
namespace Modules.Infrastructure.Network.Http
{
    public class HttpProxy { }
    public class HttpRequestModel { }
}

// 2. Giả mạo thư mục Network.Socketv2 và các class bên trong
namespace Modules.Infrastructure.Network.Socketv2
{
    public class WebSocketManager { }
    public class TeamChatMessage { }
    // SocketMessage<T> is already defined in Assembly-CSharp/magicsort/schemas/v1/message/SocketMessage.cs
}