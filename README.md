# Real-Time Chat Project

![WPF Chat Application Screenshot](images/screenshot.png)

This is a simple 1-on-1 real-time chat application built using WPF for the client side and ASP.NET Core Web API with SignalR for the backend. The data is persisted in a MySQL database.

## Architecture & Tech Stack
The project is structured using Clean Architecture and some Domain-Driven Design (DDD) principles:
* **Domain & Application (Core):** Pure C# logic, encapsulated entities (`User`, `Message`), and repository interfaces.
* **Infrastructure (Persistence & SignalR):** Implementation of EF Core DbContext, repositories, and the SignalR Hub.
* **Presentation (WPF & API):** WPF client using the **MVVM** pattern, communicating with the API via WebSockets (SignalR).

## Main Features
* **Real-time 1-on-1 messaging** via SignalR.
* **User status tracking:** Shows if the selected user is `(online)` or `(offline)` using a simple visual label.
* **Unread badges:** Red notification counter next to background chats if they send a message.
* **Chat history:** Loaded from MySQL for the specific selected conversation.
* **System notifications:** Inline chat messages when a user joins or leaves.
* **Auto-scrolling:** The chat automatically scrolls down when a new message arrives.

## Configuration

Before running, you might need to adjust the configuration endpoints depending on your environment.

### Backend (`RealTimeChat.Api`)
Open `appsettings.json` in the API project and set up your MySQL connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=RealTimeChatDb;Uid=root;Pwd=YourPassword;"
}
```

### Client (RealTimeChat.Client.WPF)
Open `appsettings.json` in the WPF project and check the SignalR Hub URL and port:

```json
"ConnectionStrings": {
  "SignalRHubUrl": "https://localhost:7123/chathub"
}
```
Make sure the port (7123 or similar) matches the actual port your API uses when launched.

## How to Run

1. **Database setup:** 
	* Create a new database in your MySQL instance (e.g., `RealTimeChatDb`).
   * Run the SQL script located at `Infrastructure/Persistence/Migration/SQL/InitDb.sql` to generate the tables and constraints.

2. **Launch the application:**
   * In Visual Studio, right-click the Solution -> Properties -> Startup Project.
   * Choose **Multiple startup projects** and set both `RealTimeChat.Api` and `RealTimeChat.Client.WPF` to **Start**.
   * Run the project.
   * *Login:* When the app opens, enter a username. This serves as a simplified login simulation to keep things easy for testing.
   * *Testing 1-on-1:* To actually test the chat, you need another client. Right-click the `RealTimeChat.Client.WPF` project in the Solution Explorer, go to **Debug -> Start new instance**. Enter a different name in this new window and you can chat between them.
   
3. **Testing:**
   * Enter your name on the login screen.
   * To test 1-on-1 messaging, you can launch a second instance of the WPF client from your `bin/` folder, log in with a different name, and select each other from the online users list.