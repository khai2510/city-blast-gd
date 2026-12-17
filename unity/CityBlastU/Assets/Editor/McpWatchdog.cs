// Ops (Lead, 17/12): keeps the MCP for Unity bridge connected for the relay loop.
// Every 15 s: if the local MCP server (127.0.0.1:8080) is up but this editor has no
// bridge session, start one (same call as the window's Connect button). Writes the
// state to unity/.loop/run/unity-mcp.state so relay.sh can check MCP after each turn.
// Editor-only, touches no game code.
using System;
using System.IO;
using System.Net.Sockets;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
static class McpWatchdog
{
    const double Every = 15.0;
    static double next;
    static bool starting;
    static int attempts;
    static readonly string StateFile =
        Path.GetFullPath(Path.Combine(Application.dataPath, "../../.loop/run/unity-mcp.state"));

    static McpWatchdog() { EditorApplication.update += Tick; }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next || starting) return;
        next = EditorApplication.timeSinceStartup + Every;
        bool server = PortOpen(8080);
        bool bridge = false;
        try { bridge = MCPServiceLocator.Bridge.IsRunning; } catch { }
        if (bridge) { attempts = 0; Write("connected"); return; }
        if (!server) { Write("server-down"); return; }
        Write("reconnecting " + (++attempts));
        Reconnect();
    }

    static async void Reconnect()
    {
        starting = true;
        try
        {
            bool ok = await MCPServiceLocator.Bridge.StartAsync();
            Debug.Log("[McpWatchdog] bridge reconnect " + (ok ? "ok" : "failed"));
            Write(ok ? "connected" : "reconnect-failed " + attempts);
        }
        catch (Exception e) { Write("reconnect-error " + e.GetType().Name); }
        finally { starting = false; }
    }

    static bool PortOpen(int port)
    {
        try
        {
            using var c = new TcpClient();
            var r = c.BeginConnect("127.0.0.1", port, null, null);
            bool ok = r.AsyncWaitHandle.WaitOne(300) && c.Connected;
            return ok;
        }
        catch { return false; }
    }

    static void Write(string s)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StateFile));
            File.WriteAllText(StateFile, $"{DateTimeOffset.Now.ToUnixTimeSeconds()} {s}\n");
        }
        catch { }
    }
}
