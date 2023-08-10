# Quoridor

# Overview

The application provides a multiplayer implementation of the [Quoridor](https://en.wikipedia.org/wiki/Quoridor) game.
Developed in C#, it employs Windows Forms for the GUI and adopts a client-server architecture,
enabling players on the same LAN to compete against one another.

 - See [DEMO Gameplay video](https://youtu.be/B0zlw9f8q5g)
 - [User documentation](#user-documentation)
 - [Technical documentation](#technical-documentation)
 - Generate source documentation using `doxygen Doxyfile` command from the root of the project
    - open `index.html` inside the generated `./docs/html` directory
 

# User Documentation

## Launching the Application

There are currently two options to start the app:

1. Compile and run from source

2. Download [this folder](./game.zip) and run the QuoridorApplication.exe file

## First start

After launching the app you will be presented with Game Menu

### Menu

![](./docsimg/menu.JPG)

Choose to either Start a new game or Join an existing one.

### Start Game

![](./docsimg/start.JPG)

Click Start Server to initiate a server using a specified address and port.
Ensure a valid IP address and a port value between 1 and 65535.
Upon server initiation, you automatically join with administrative privileges.

For solo play on a single computer, use the localhost address 127.0.0.1.
For multi-device play, launch the server using your local IP address,
retrievable via the ipconfig command in Windows terminal. Look for the IPv4 Address value.

### Join Game

![](./docsimg/join.JPG)

Click Join to connect to a specified server if available.

### Lobby

![](./docsimg/lobby.JPG)

Once connected, you'll be in the game lobby, where you can:

 - choose a Game Position: Only one position per player. Chosen spots dictate participants once the game begins.
 - chat: Engage with other players and utilize chat commands.
 - game Initiation (Admin only): Click Start to begin.

The lobby showcases player positions, chat logs, connection updates, and victory announcements. 
Post-game, the lobby displays the final game state for players to review.

### GamePlay

On game commencement by the admin, players view the game board.

![](./docsimg/game.JPG)

The app offers a unique twist on traditional Quoridor rules. Here, the admin has the flexibility to start a game
involving anywhere from 2 to 4 players, irrespective of their
specific positions on the board. This flexibility allows players to explore unconventional
game setups, such as three-player games or varying player positions. If there are participants
connected to the server but not occupying a designated game position when the admin starts the match,
they assume the role of "kibitzers" or observers for that game.

Displayed are the current player's turn and each player's remaining wall count. Play continues until a winner
emerges, after which players can initiate another game in the lobby.

![](./docsimg/win.JPG)

### Making the moves


#### Pawn movement

Click your desired square. If valid according to Quoridor rules, your pawn moves. Otherwise, no change occurs.

#### Placing wall

Hover over a wall to highlight it. Click to place it, provided it adheres to game rules.
#### Move assistance

Click on your pawn to display possible moves and your victory path, highlighted in pink.

![](./docsimg/help.JPG)

Click the pawn again to hide this guidance.

### Resolving disconnections and leaving the game

The game handles various types of disconnections.

#### Regular player disconnects during the game

Clicking Exit disconnects the player, returning them to the main menu for server creation or rejoining options.
Clicking the 'X' button exits the application. Departed player spots are marked empty, but the game state remains intact.
If the same number of players rejoin, the admin can opt to resume or restart the game.

#### Admin disconnects during the game

Using Exit redirects all players to the lobby, preserving the game state for potential resumption. Clicking the 'X' button
shuts down the server and redirects remaining players to the main menu.

### Chat Features

Use the chat function to:

- zoom in/out
- click on links
- execute commands

#### Commands

Command is a chat message that starts with `!`
Currently supported commands include

- general
    - `!rules` - links to game rules
    - `!help` - lists commands
- admin exclusive
    - `!players` - displays player IDs and names
    - `!kick <playerID>` -  Removes specified player from the server.

# Technical documentation

## Client - Server communication

The application uses System.Net.Sockets for communication, utilizing the TcpListener (for the Server)
and TcpClient (for the Clients) classes over the TCP protocol. Serialization and deserialization are handled
by the [Newtonsoft.Json](https://www.newtonsoft.com/json/help/html/Introduction.htm) library, converting data to and from JSON format.
Communication between the server and connected clients is established via reading from and writing
to the NetworkStream.

Here's a brief rundown of some core methods:
### Exchange format

```cs
public class TransferMessage
{
    public TransferType Type { get; init; }
        
    public string? Data { get; init; }
}
```

Both Client and Server communicate using JSON serialized objects of the TransferMessage class,
which encapsulates the type of transfer and its associated data.

### Writing to stream

```cs
private byte[] CreateMessageBytes<T>(TransferType type, T? data = default)
{
    var message = new TransferMessage
    {
        Type = type,
        Data = data != null ? JsonConvert.SerializeObject(data, JsonSerialization.Settings) : null
    };
    var json = JsonConvert.SerializeObject(message);
    return Encoding.ASCII.GetBytes(json);

 }
```

This method serializes an object into a byte array ready for transmission.
First, it determines the length of the message to ensure that it's read in its entirety,
promoting safer communication.

```cs
private void BroadcastToAllClients(byte[] messageBytes)
{
    byte[] lengthBytes = BitConverter.GetBytes(messageBytes.Length);
    foreach (var client in connectedClients.Values)
    {
        NetworkStream clientStream = client.GetStream();
        clientStream.Write(lengthBytes, 0, lengthBytes.Length);
        clientStream.Write(messageBytes, 0, messageBytes.Length);
    }
}
```

This method takes the created bytes and writes them to the stream

```cs
private string ReadMessageFromStream(NetworkStream stream)
{
    byte[] bytesLength = new byte[4];
    int bytesRead = ReadFully(stream, bytesLength, 0, 4);
    int messageLength = BitConverter.ToInt32(bytesLength, 0);
    byte[] messageBytes = new byte[messageLength];
    ReadFully(stream, messageBytes, 0, messageLength);
    return Encoding.ASCII.GetString(messageBytes);
}
```

This method retrieves messages from the given stream, ensuring data completeness by first determining the message length.
Then the retrieved message is simply deserialized from JSON ond processed.

## Short classes description

The solution consists of 5 projects.

### QuoridorApplication

This console-based application serves as the project's [entry point](Quoridor/QuoridorApplication/Program.cs).
It initializes both the server and the client forms providing console logging and avoiding multiple separate projects runs

### Server

A dedicated library housing the [Server](Quoridor/Server/Server.cs) class, which:

- Initiates a server at a specific address and port.
- Manages player connections and data.
- Constantly listens for new client connections and messages.
- Implements inner classes for Chat command processing using the Command Design Pattern.
### Client

This is a Windows Forms project that consists of 2 forms:

- [MenuForm](Quoridor/Client/MenuForm.cs)
    - Showcases the Game Menu and initializes the Client Form.
    - Initializes the Client Form
- [Client](Quoridor/Client/Client.cs)
    - connects to the server
    - generates the [game UI panel](Quoridor/Client/GamePanel.cs)
    - processes server updates
    - presents the main game UI, facilitating user interactions.
  
You can often see this code fragment that allows to update the main UI thread from other threads
```cs
this.Invoke((MethodInvoker)delegate
{
     
});
```
### Common

Classes

- [TransferMessage](Quoridor/Common/TransferMessage.cs) - defines the data exchange format
- [TransferType](Quoridor/Common/TransferType.cs) - enumerated transfer types
- [JsonSerialization](Quoridor/Common/JsonSerialization.cs) - settings for JSON serialization
- [Move](Quoridor/Common/Move.cs) - format for board moves
- [MoveMapper](Quoridor/Common/MoveMapper.cs) - mapping from UI objects to Game objects and vice-versa

### Quoridor

This library holds all game logic and public methods to interact with the game:

#### Game

Maintains the [game](Quoridor/Quoridor/Game.cs) state, including the board and player data.

#### Board

Represents the game board, realized as a 2D array of [GameEntity](Quoridor/Quoridor/GameEntity.cs) subclass objects

```c#
  public abstract class GameEntity { }
  
  public class Player : GameEntity { }
  
  public class EmptySquare : GameEntity { }
  
  public class EmptyWall : GameEntity { }
  
  public class Wall : GameEntity { }
  
```

The board employs the FlyWeight design pattern, with EmptySquare and EmptyWall classes acting as singletons due to their immutable state.

The game provides several public methods to interact with the game state, here are the most important ones:

```cs
public bool Start()
```

Initiates the game, returning true if player count and positions allow the game to start.


```cs
public MoveType MovePlayer(Player player, int x, int y)
```

Relocates a player to a new square, provided the move is valid.

```cs
public bool PlaceWall(Player player, int x, int y, WallOrientation orientation)
```

Positions a wall on the board, given valid coordinates.

```cs
public bool SitNorth(Player player) // Variants exist for South, East, and West
```

Assigns a player to a specific cardinal direction in the game setup.

### Diagram
![](docsimg/diagram.svg)
## Possible extensions
- Login system --> Player and Games Database
- Limited time for Game --> Chess clock like mechanism
- AI for single-player
- More chat commands