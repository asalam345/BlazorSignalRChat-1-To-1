# Team Chat — Blazor + SignalR (one-to-one messaging)

A real-time **private messaging** app built with **Blazor Server (.NET 8, Interactive Server
render mode)** and **SignalR**: everyone who's online shows up in a contact list on the left,
and clicking a name opens a private, one-to-one conversation — like a lightweight Messenger/Slack
DM view. Custom visual design (deep teal / gold, custom message bubbles, live presence dot,
unread badges) rather than default Bootstrap styling.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- Any modern browser

## Run it

```bash
cd BlazorSignalRChat
dotnet restore
dotnet run
```

Then open the URL printed in the console (default: `http://localhost:5140`).

To try the one-to-one chat, open the same URL in **two or three different browser tabs/windows
(or one normal + one incognito)** and pick a different display name in each. Every tab sees the
others appear in its left-hand contact list in real time; click a name to open a private thread
with just that person — messages sent there are **not** broadcast to anyone else.

## How it works

| File | Responsibility |
|---|---|
| `Hubs/ChatHub.cs` | SignalR hub — tracks connection-id ↔ display-name, broadcasts the live user list, and routes `SendPrivateMessage` to exactly one recipient (plus an echo back to the sender) |
| `Components/Pages/Chat.razor` | The page — join screen, contact sidebar, and a per-contact message thread stored client-side in a `Dictionary<string, List<ChatMessage>>` keyed by the other person's name |
| `wwwroot/css/chat.css` | All styling — color tokens, sidebar/contact-row states, unread badge, message bubble shapes, mobile collapse (sidebar ⇄ conversation) |
| `wwwroot/js/chat.js` | Tiny JS interop helper that auto-scrolls the open thread on new messages |
| `Program.cs` | Wires up Razor Components + SignalR and maps the `/chathub` endpoint |

## Current limitations (by design, for a demo)

- **Names, not accounts.** Users are identified by the display name they type in — there's no
  login. Two people can't use the *same* name at the same time (the join screen blocks it based
  on who's currently online), but names aren't reserved once someone disconnects.
- **No message history.** Conversations live in each browser's memory for the session only;
  refreshing the page clears them, and a message sent to someone who's offline is only delivered
  if they're connected at the moment it's sent.
- **One connection per name.** Opening the same name in two tabs will have both register as the
  same "user" and the second `Announce` will win.

## Extending it

- **Persist messages**: back the hub with a database (EF Core) so history survives restarts and
  offline users receive missed messages on reconnect.
- **Real accounts**: replace the free-text display name with `[Authorize]` +
  `Context.User.Identity.Name`, and key the contact list by user ID instead of name.
- **Group chats**: add SignalR `Groups` alongside the existing 1:1 routing.
- **Typing indicator**: send a lightweight `Typing` hub message on `oninput`, debounced client-side.
- **Read receipts**: track per-message delivered/seen state and surface it in the bubble.
