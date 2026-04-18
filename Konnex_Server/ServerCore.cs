using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using Konnex_Server.Managers;

namespace Konnex_Server
{
    public class ServerCore
    {
        private TcpListener listener;

        // userId -> client
        private Dictionary<int, TcpClient> onlineUsers = new Dictionary<int, TcpClient>();

        public void Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            Console.WriteLine($"[SERVER] Listening at port {port}...");

            Thread acceptThread = new Thread(AcceptClients);
            acceptThread.IsBackground = true;
            acceptThread.Start();
        }

        private void AcceptClients()
        {
            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("[CLIENT] Connected!");

                Thread t = new Thread(() => HandleClient(client));
                t.IsBackground = true;
                t.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[2048];

            UserManager userManager = new UserManager();
            int currentUserId = -1;

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"[RECV] {message}");

                    string response = HandleCommand(message, client, userManager, ref currentUserId);

                    Send(stream, response);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
            }
            finally
            {
                if (currentUserId != -1)
                {
                    RemoveUser(currentUserId);
                }

                client.Close();
                Console.WriteLine("[CLIENT] Disconnected");
            }
        }

        // ================= CORE COMMAND =================
        private string HandleCommand(string message, TcpClient client, UserManager userManager, ref int currentUserId)
        {
            var parts = message.Split('|');

            if (parts.Length == 0)
                return "INVALID_FORMAT";

            string type = parts[0];

            try
            {
                // ===== LOGIN =====
                if (type == "LOGIN" && parts.Length >= 3)
                {
                    int id = userManager.Login(parts[1], parts[2]);

                    if (id != -1)
                    {
                        currentUserId = id;

                        lock (onlineUsers)
                        {
                            onlineUsers[id] = client;
                        }

                        Console.WriteLine($"[LOGIN] {parts[1]} (ID: {id})");

                        BroadcastOnlineUsers();

                        return $"LOGIN_SUCCESS|{id}";
                    }

                    return "LOGIN_FAIL";
                }

                // ===== REGISTER =====
                if (type == "REGISTER" && parts.Length >= 3)
                {
                    bool ok = userManager.Register(parts[1], parts[2]);
                    return ok ? "REGISTER_SUCCESS" : "REGISTER_FAIL";
                }

                // ===== SEND PRIVATE =====
                if (type == "SEND" && parts.Length >= 3)
                {
                    int targetId = int.Parse(parts[1]);
                    string content = parts[2];

                    lock (onlineUsers)
                    {
                        if (onlineUsers.ContainsKey(targetId))
                        {
                            string msg = $"MESSAGE|{currentUserId}|{content}";
                            Send(onlineUsers[targetId].GetStream(), msg);
                            return "SEND_OK";
                        }
                    }

                    return "USER_OFFLINE";
                }

                // ===== GET ONLINE USERS =====
                if (type == "GET_ONLINE")
                {
                    return GetOnlineUserList();
                }

                // ===== LOGOUT =====
                if (type == "LOGOUT")
                {
                    if (currentUserId != -1)
                    {
                        RemoveUser(currentUserId);
                    }

                    return "LOGOUT_SUCCESS";
                }

                return "UNKNOWN_COMMAND";
            }
            catch
            {
                return "SERVER_ERROR";
            }
        }

        // ================= HELPER =================

        private void Send(NetworkStream stream, string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
        }

        private void RemoveUser(int userId)
        {
            lock (onlineUsers)
            {
                if (onlineUsers.ContainsKey(userId))
                {
                    onlineUsers.Remove(userId);
                    Console.WriteLine($"[LOGOUT] User {userId} offline");
                }
            }

            BroadcastOnlineUsers();
        }

        private void BroadcastOnlineUsers()
        {
            string list = GetOnlineUserList();

            lock (onlineUsers)
            {
                foreach (var client in onlineUsers.Values)
                {
                    try
                    {
                        Send(client.GetStream(), list);
                    }
                    catch { }
                }
            }
        }

        private string GetOnlineUserList()
        {
            List<string> ids = new List<string>();

            lock (onlineUsers)
            {
                foreach (var id in onlineUsers.Keys)
                {
                    ids.Add(id.ToString());
                }
            }

            return "ONLINE|" + string.Join(",", ids);
        }
    }
}